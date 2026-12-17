
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Collider2D))]
public class ObjetoPoluicao : MonoBehaviour, IPointerClickHandler, IDragHandler
{
    [Header("Configuração deste Lixo")]
    public string ferramentaNecessaria; // Ex: Pinca, Esponja, Tesoura, Escova ou Aspirador
    public int passosParaLimpar = 6;    // Quantos toques ou passagens precisa para limpar

    private int progressoAtual = 0;
    private ControladorLimpeza controlador;
    private Vector3 escalaOriginal;
    private Collider2D col2D;
    private float cooldownToque = 0f;

    void Start()
    {
        controlador = FindFirstObjectByType<ControladorLimpeza>();
        escalaOriginal = transform.localScale;
        col2D = GetComponent<Collider2D>();
    }

    void Update()
    {
        if (cooldownToque > 0f)
            cooldownToque -= Time.deltaTime;

        if (FerramentaEstaSelecionada() && cooldownToque <= 0f)
        {
            if (Input.GetMouseButton(0))
            {
                VerificarRaycast2D(Input.mousePosition);
            }
            else if (Input.touchCount > 0)
            {
                Touch t = Input.GetTouch(0);
                if (t.phase == TouchPhase.Began || t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
                {
                    VerificarRaycast2D(t.position);
                }
            }
        }
    }

    void VerificarRaycast2D(Vector2 screenPos)
    {
        Camera cam = Camera.main;
        if (cam == null)
            cam = FindFirstObjectByType<Camera>();
        if (cam == null || col2D == null) return;

        Ray ray = cam.ScreenPointToRay(screenPos);
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray, 100f);
        if (hit.collider == col2D)
        {
            cooldownToque = 0.12f;
            TentarLimpar();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (cooldownToque <= 0f)
        {
            cooldownToque = 0.12f;
            TentarLimpar();
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (cooldownToque <= 0f)
        {
            cooldownToque = 0.12f;
            TentarLimpar();
        }
    }

    bool FerramentaEstaSelecionada()
    {
        if (controlador == null)
            controlador = FindFirstObjectByType<ControladorLimpeza>();

        if (controlador == null) return false;

        string selecionada = controlador.ferramentaSelecionada.Trim().ToLower();
        string necessaria = ferramentaNecessaria.Trim().ToLower();
        return !string.IsNullOrEmpty(selecionada) && selecionada == necessaria;
    }

    void TentarLimpar()
    {
        if (!FerramentaEstaSelecionada())
        {
            if (controlador != null)
                controlador.FerramentaErrada();
            return;
        }

        progressoAtual++;

        float fator = Mathf.Clamp01(1f - ((float)progressoAtual / Mathf.Max(1, passosParaLimpar)));
        transform.localScale = escalaOriginal * Mathf.Max(0.05f, fator);

        if (progressoAtual >= passosParaLimpar)
        {
            if (controlador != null)
                controlador.RegistarObjetoLimpo();

            gameObject.SetActive(false);
        }
    }
}