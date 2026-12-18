using System.Globalization;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

// Lixo que se limpa com a ferramenta certa.
// Deteta o toque pela POSIÇÃO NO ECRÃ: o Unity calcula onde o lixo aparece no ecrã
// e verifica se o dedo está em cima dessa zona. Funciona em AR (com o animal deitado
// em cima do livro), não precisa de Collider2D nem de Physics 2D Raycaster, e funciona
// com o Input System novo e com o antigo.
public class ObjetoPoluicao : MonoBehaviour
{
    [Header("Configuração deste Lixo")]
    public string ferramentaNecessaria = "Esponja"; // Pinca, Esponja, Tesoura, Escova ou Aspirador
    public int passosParaLimpar = 3;                // quantos "toques/esfregadelas" até desaparecer

    [Header("Toque")]
    public float margemEmPixeis = 40f;   // zona extra à volta do lixo que também conta como toque
    public float intervaloEntrePassos = 0.15f; // com o dedo pousado/a esfregar, limpa um passo a cada 0.15 s

    private int progressoAtual = 0;
    private float tempoUltimoPasso = -10f;
    private ControladorLimpeza controlador;
    private Vector3 escalaOriginal;
    private Renderer rendererLixo;   // se o lixo for um sprite no mundo (AR)
    private Graphic imagemUI;        // se o lixo for uma imagem de UI (Canvas)
    private Color corOriginal;

    void Awake()
    {
        escalaOriginal = transform.localScale;
        rendererLixo = GetComponentInChildren<Renderer>();
        imagemUI = GetComponent<Graphic>();

        SpriteRenderer sr = rendererLixo as SpriteRenderer;
        if (sr != null) corOriginal = sr.color;
        else if (imagemUI != null) corOriginal = imagemUI.color;
        else corOriginal = Color.white;
    }

    void OnEnable()
    {
        progressoAtual = 0;
        transform.localScale = escalaOriginal;
        AplicarAspeto(0f);
    }

    void Update()
    {
        Vector2 posicaoDedo;
        bool acabouDeTocar;
        if (!LerToque(out posicaoDedo, out acabouDeTocar)) return;   // ninguém está a tocar no ecrã
        if (!DedoEstaEmCima(posicaoDedo)) return;                     // o dedo não está em cima deste lixo

        if (controlador == null) controlador = FindFirstObjectByType<ControladorLimpeza>();
        if (controlador == null) return;

        if (!FerramentaCerta())
        {
            // Avisa só uma vez por toque (e não em todos os frames)
            if (acabouDeTocar) controlador.FerramentaErrada();
            return;
        }

        // Ferramenta certa: um passo ao tocar e mais passos enquanto o dedo fica em cima / esfrega
        if (acabouDeTocar || Time.time - tempoUltimoPasso >= intervaloEntrePassos)
            AplicarPassoLimpeza();
    }

    // ---------- 1. Ler o dedo (ou o rato, para testar no computador) ----------
    bool LerToque(out Vector2 posicao, out bool acabouDeTocar)
    {
#if ENABLE_INPUT_SYSTEM
        var ecraTatil = UnityEngine.InputSystem.Touchscreen.current;
        if (ecraTatil != null && ecraTatil.primaryTouch.press.isPressed)
        {
            posicao = ecraTatil.primaryTouch.position.ReadValue();
            acabouDeTocar = ecraTatil.primaryTouch.press.wasPressedThisFrame;
            return true;
        }
        var rato = UnityEngine.InputSystem.Mouse.current;
        if (rato != null && rato.leftButton.isPressed)
        {
            posicao = rato.position.ReadValue();
            acabouDeTocar = rato.leftButton.wasPressedThisFrame;
            return true;
        }
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);
            posicao = t.position;
            acabouDeTocar = t.phase == TouchPhase.Began;
            return t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled;
        }
        if (Input.GetMouseButton(0))
        {
            posicao = Input.mousePosition;
            acabouDeTocar = Input.GetMouseButtonDown(0);
            return true;
        }
#endif
        posicao = Vector2.zero;
        acabouDeTocar = false;
        return false;
    }

    // ---------- 2. Ver se o dedo está em cima do lixo, no ecrã ----------
    bool DedoEstaEmCima(Vector2 posicaoDedo)
    {
        Camera cam = Camera.main != null ? Camera.main : FindFirstObjectByType<Camera>();

        // Lixo feito com imagem de UI (dentro de um Canvas)
        if (imagemUI != null)
        {
            Canvas canvas = imagemUI.canvas;
            Camera camUI = (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay) ? canvas.worldCamera : null;
            RectTransform rt = (RectTransform)transform;
            if (RectTransformUtility.RectangleContainsScreenPoint(rt, posicaoDedo, camUI)) return true;
            // margem: testa também pontos à volta do dedo
            Vector2[] desvios = { new Vector2(margemEmPixeis, 0), new Vector2(-margemEmPixeis, 0), new Vector2(0, margemEmPixeis), new Vector2(0, -margemEmPixeis) };
            foreach (var d in desvios)
                if (RectTransformUtility.RectangleContainsScreenPoint(rt, posicaoDedo + d, camUI)) return true;
            return false;
        }

        // Lixo feito com sprite no mundo (AR): projeta a caixa do lixo para o ecrã
        if (rendererLixo == null || cam == null) return false;

        Bounds b = rendererLixo.bounds;
        Vector3 c = b.center, e = b.extents;
        float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
        bool algumVisivel = false;

        for (int i = 0; i < 8; i++)
        {
            Vector3 canto = c + new Vector3((i & 1) == 0 ? -e.x : e.x, (i & 2) == 0 ? -e.y : e.y, (i & 4) == 0 ? -e.z : e.z);
            Vector3 noEcra = cam.WorldToScreenPoint(canto);
            if (noEcra.z <= 0f) continue; // atrás da câmara
            algumVisivel = true;
            minX = Mathf.Min(minX, noEcra.x); maxX = Mathf.Max(maxX, noEcra.x);
            minY = Mathf.Min(minY, noEcra.y); maxY = Mathf.Max(maxY, noEcra.y);
        }
        if (!algumVisivel) return false;

        return posicaoDedo.x >= minX - margemEmPixeis && posicaoDedo.x <= maxX + margemEmPixeis
            && posicaoDedo.y >= minY - margemEmPixeis && posicaoDedo.y <= maxY + margemEmPixeis;
    }

    // ---------- 3. Comparar a ferramenta escolhida com a que este lixo precisa ----------
    bool FerramentaCerta()
    {
        string selecionada = Normalizar(controlador.ferramentaSelecionada);
        string necessaria = Normalizar(ferramentaNecessaria);
        return necessaria.Length > 0 && selecionada == necessaria;
    }

    // Tira espaços, maiúsculas e acentos ("Pinça" == "pinca")
    string Normalizar(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return "";
        string s = texto.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        StringBuilder sb = new StringBuilder();
        foreach (char ch in s)
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark) sb.Append(ch);
        return sb.ToString();
    }

    // ---------- 4. Um passo de limpeza ----------
    void AplicarPassoLimpeza()
    {
        tempoUltimoPasso = Time.time;
        progressoAtual++;
        int total = Mathf.Max(1, passosParaLimpar);
        float feito = Mathf.Clamp01((float)progressoAtual / total);

        Debug.Log("LIMPOU UM PASSO: " + name + " (" + progressoAtual + "/" + total + ")");

        // Feedback: o lixo fica mais pequeno e mais transparente (sem ficar impossível de acertar)
        transform.localScale = escalaOriginal * Mathf.Lerp(1f, 0.6f, feito);
        AplicarAspeto(feito);

        controlador.AtualizarProgressoParcial(1f / total);

        if (progressoAtual >= total)
        {
            controlador.RegistarObjetoLimpo();
            gameObject.SetActive(false);
        }
    }

    void AplicarAspeto(float feito)
    {
        Color cor = corOriginal;
        cor.a = corOriginal.a * Mathf.Lerp(1f, 0.35f, feito);
        SpriteRenderer sr = rendererLixo as SpriteRenderer;
        if (sr != null) sr.color = cor;
        else if (imagemUI != null) imagemUI.color = cor;
    }
}