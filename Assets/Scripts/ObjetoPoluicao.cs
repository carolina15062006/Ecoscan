using UnityEngine;
using UnityEngine.EventSystems;

public class ObjetoPoluicao : MonoBehaviour, IPointerClickHandler, IDragHandler
{
    [Header("Configuração deste Lixo")]
    public string ferramentaNecessaria; // Escrever: Pinca, Esponja, Tesoura, Escova ou Aspirador
    public int passosParaLimpar = 10;   // Quantos toques/esfregadelas precisa para sair

    private int progressoAtual = 0;
    private ControladorLimpeza controlador;
    private Vector3 escalaOriginal;

    void Start()
    {
        controlador = FindFirstObjectByType<ControladorLimpeza>();
        escalaOriginal = transform.localScale;
    }

    // Funciona ao tocar no lixo (Pinça, Tesoura, Aspirador)
    public void OnPointerClick(PointerEventData eventData)
    {
        TentarLimpar();
    }

    // Funciona ao esfregar/arrastar o dedo por cima do lixo (Esponja, Escova, Tesoura)
    public void OnDrag(PointerEventData eventData)
    {
        TentarLimpar();
    }

    void TentarLimpar()
    {
        if (controlador == null)
        {
            controlador = FindFirstObjectByType<ControladorLimpeza>();
            if (controlador == null) return;
        }

        // Compara ignorando maiúsculas/minúsculas e espaços a mais
        string selecionada = controlador.ferramentaSelecionada.Trim().ToLower();
        string necessaria = ferramentaNecessaria.Trim().ToLower();

        // Verifica se a ferramenta selecionada na barra de baixo é a certa
        if (selecionada == necessaria && selecionada != "")
        {
            progressoAtual++;

            // Encolhe suavemente consoante o progresso até desaparecer
            float fator = Mathf.Clamp01(1f - ((float)progressoAtual / passosParaLimpar));
            transform.localScale = escalaOriginal * Mathf.Max(0.15f, fator);

            if (progressoAtual >= passosParaLimpar)
            {
                controlador.RegistarObjetoLimpo();
                gameObject.SetActive(false);
            }
        }
        else
        {
            // Se escolher a ferramenta errada, avisa o controlador
            controlador.FerramentaErrada();
        }
    }
}