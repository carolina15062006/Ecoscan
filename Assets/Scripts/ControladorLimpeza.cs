using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ControladorLimpeza : MonoBehaviour
{
    [Header("Todas as 9 Fichas de Animais")]
    public List<FichaAnimal> todasAsFichas;

    [Header("Interface do Topo e Animal")]
    public Image imagemAnimalNoEcra;
    public Slider barraProgressoLimpeza;
    public TextMeshProUGUI textoPercentagem;
    public TextMeshProUGUI textoFactoSabiasQue;

    [Header("Botões das 5 Ferramentas (Barra Inferior)")]
    public Button botaoPinca;
    public Button botaoEsponja;
    public Button botaoTesoura;
    public Button botaoEscova;
    public Button botaoAspirador;

    [Header("Painel Final (Animal Salvo!)")]
    public GameObject painelAnimalSalvo;
    public TextMeshProUGUI textoDicaAjudar;

    [HideInInspector]
    public string ferramentaSelecionada = "";

    private FichaAnimal fichaAtual;
    private int totalObjetosPoluicao = 0;
    private int objetosLimpos = 0;
    private bool poluicaoAtivada = false;

    void Start()
    {
        if (painelAnimalSalvo != null)
            painelAnimalSalvo.SetActive(false);

        string idAnimal = PlayerPrefs.GetString("AnimalAtual", todasAsFichas[0].idImagemLivro);

        foreach (var ficha in todasAsFichas)
        {
            if (ficha.idImagemLivro == idAnimal)
            {
                fichaAtual = ficha;
                break;
            }
        }

        if (fichaAtual != null)
        {
            ConfigurarEcraAnimal();
        }
    }

    void Update()
    {
        if (!poluicaoAtivada)
        {
            ProcurarEAtivarPoluicao();
        }
    }

    void ConfigurarEcraAnimal()
    {
        if (imagemAnimalNoEcra != null && fichaAtual.spriteAnimalLimpo != null)
            imagemAnimalNoEcra.sprite = fichaAtual.spriteAnimalLimpo;

        if (textoFactoSabiasQue != null && fichaAtual.factosSabiasQue.Length > 0)
            textoFactoSabiasQue.text = fichaAtual.factosSabiasQue[0];

        if (botaoPinca != null) botaoPinca.interactable = fichaAtual.usaPinca;
        if (botaoEsponja != null) botaoEsponja.interactable = fichaAtual.usaEsponja;
        if (botaoTesoura != null) botaoTesoura.interactable = fichaAtual.usaTesoura;
        if (botaoEscova != null) botaoEscova.interactable = fichaAtual.usaEscova;
        if (botaoAspirador != null) botaoAspirador.interactable = fichaAtual.usaAspirador;

        AtualizarVisualBotoes();
        ProcurarEAtivarPoluicao();
    }

    public void ProcurarEAtivarPoluicao()
    {
        ObjetoPoluicao[] lixos = FindObjectsByType<ObjetoPoluicao>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        if (lixos.Length > 0)
        {
            foreach (var lixo in lixos)
            {
                if (lixo.transform.parent != null)
                {
                    lixo.transform.parent.gameObject.SetActive(true);
                }
                lixo.gameObject.SetActive(true);
            }

            totalObjetosPoluicao = lixos.Length;
            objetosLimpos = 0;
            poluicaoAtivada = true;
            AtualizarBarra();
        }
        else
        {
            if (barraProgressoLimpeza != null) barraProgressoLimpeza.value = 0f;
            if (textoPercentagem != null) textoPercentagem.text = "0%";
        }
    }

    // Ligar a cada um dos 5 botões de ferramentas: Pinca, Esponja, Tesoura, Escova ou Aspirador
    public void SelecionarFerramenta(string nomeFerramenta)
    {
        ferramentaSelecionada = nomeFerramenta;
        AtualizarVisualBotoes();
    }

    void AtualizarVisualBotoes()
    {
        string sel = ferramentaSelecionada.Trim().ToLower();
        DestacarBotao(botaoPinca, sel == "pinca");
        DestacarBotao(botaoEsponja, sel == "esponja");
        DestacarBotao(botaoTesoura, sel == "tesoura");
        DestacarBotao(botaoEscova, sel == "escova");
        DestacarBotao(botaoAspirador, sel == "aspirador");
    }

    void DestacarBotao(Button btn, bool selecionado)
    {
        if (btn == null) return;

        // Mantém a cor original da imagem da ferramenta limpa e aplica contorno azul à volta do botão
        if (btn.image != null && btn.interactable)
        {
            btn.image.color = Color.white;
        }

        Outline contorno = btn.GetComponent<Outline>();
        if (selecionado && btn.interactable)
        {
            if (contorno == null)
                contorno = btn.gameObject.AddComponent<Outline>();

            contorno.enabled = true;
            contorno.effectColor = new Color(0.10f, 0.35f, 0.75f, 1f);
            contorno.effectDistance = new Vector2(5f, -5f);
        }
        else if (contorno != null)
        {
            contorno.enabled = false;
        }
    }

    public void RegistarObjetoLimpo()
    {
        objetosLimpos++;
        AtualizarBarra();

        if (textoFactoSabiasQue != null && fichaAtual.factosSabiasQue.Length > 0)
        {
            int indice = Mathf.Clamp(objetosLimpos, 0, fichaAtual.factosSabiasQue.Length - 1);
            textoFactoSabiasQue.text = fichaAtual.factosSabiasQue[indice];
        }

        if (totalObjetosPoluicao > 0 && objetosLimpos >= totalObjetosPoluicao)
        {
            ConcluirSalvamento();
        }
    }

    void AtualizarBarra()
    {
        float percentagem = (totalObjetosPoluicao > 0) ? (float)objetosLimpos / totalObjetosPoluicao : 0f;
        if (barraProgressoLimpeza != null) barraProgressoLimpeza.value = percentagem;
        if (textoPercentagem != null) textoPercentagem.text = Mathf.RoundToInt(percentagem * 100f) + "%";
    }

    public void FerramentaErrada()
    {
        Debug.Log("Ferramenta errada! Selecionada: " + ferramentaSelecionada);
    }

    void ConcluirSalvamento()
    {
        PlayerPrefs.SetInt("Salvo_" + fichaAtual.idImagemLivro, 1);
        PlayerPrefs.Save();

        if (textoDicaAjudar != null)
            textoDicaAjudar.text = fichaAtual.dicaAjudar;

        if (painelAnimalSalvo != null)
            painelAnimalSalvo.SetActive(true);
    }

    public void VoltarAoMapa()
    {
        SceneManager.LoadScene("02_Menu");
    }
}