using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using TMPro;

[System.Serializable]
public struct PaginaAnimal
{
    public string nomeDaImagemNoLivro; // Ex: Golfinho_1 (igual ao LivroImagens)
    public string nomeBonito;          // Ex: Golfinho
    public GameObject prefabDoAnimal;  // O Prefab recortado do animal
}

public class GestorDePaginas : MonoBehaviour
{
    public ARTrackedImageManager imageManager;
    public List<PaginaAnimal> paginas;

    [Header("Interface do Ecrã (A tua colega vai dar-te isto)")]
    public TextMeshProUGUI textoInstrucao;
    public GameObject botaoAtivarEcoScan; // Arrastar aqui o painelanimencon

    [Header("Novos Elementos do Design da Colega")]
    public GameObject painelProcurar;     // Arrastar aqui o painelprocurar (para desaparecer ao encontrar)
    public GameObject bolhasFundoMar;     // Arrastar aqui o objeto das bolhas (se estiver fora do painelanimencon)
    public RectTransform ponto1;          // 1º pontinho dentro de grupopontos
    public RectTransform ponto2;          // 2º pontinho dentro de grupopontos
    public RectTransform ponto3;          // 3º pontinho dentro de grupopontos

    private string animalEscolhidoNoMenu;
    private Dictionary<string, GameObject> animaisCriados = new Dictionary<string, GameObject>();
    private bool animalEncontrado = false;
    private Vector2 posInicialP1, posInicialP2, posInicialP3;

    void Start()
    {
        // Guarda a posição original dos 3 pontinhos para os animar em onda
        if (ponto1 != null) posInicialP1 = ponto1.anchoredPosition;
        if (ponto2 != null) posInicialP2 = ponto2.anchoredPosition;
        if (ponto3 != null) posInicialP3 = ponto3.anchoredPosition;

        // Se vier do Menu, usa o animal escolhido; se testares direto esta cena, usa o 1º da lista
        animalEscolhidoNoMenu = PlayerPrefs.GetString("AnimalAtual", paginas[0].nomeDaImagemNoLivro);

        // Garante que o ecrã começa no estado inicial de procura
        if (painelProcurar != null) painelProcurar.SetActive(true);
        if (botaoAtivarEcoScan != null) botaoAtivarEcoScan.SetActive(false);
        if (bolhasFundoMar != null) bolhasFundoMar.SetActive(false);

        foreach (var item in paginas)
        {
            if (item.nomeDaImagemNoLivro == animalEscolhidoNoMenu && textoInstrucao != null)
            {
                string nome = item.nomeBonito;
                bool feminino = nome.StartsWith("Estrela") || nome.StartsWith("Gaivota") || nome.StartsWith("Tartaruga");
                textoInstrucao.text = (feminino ? "Aponta para a página da " : "Aponta para a página do ") + nome;
                break;
            }
        }
    }

    void Update()
    {
        // Anima os 3 pontinhos enquanto está à procura da página
        if (!animalEncontrado)
        {
            float tempo = Time.time * 5f;
            if (ponto1 != null) ponto1.anchoredPosition = posInicialP1 + new Vector2(0, Mathf.Sin(tempo) * 6f);
            if (ponto2 != null) ponto2.anchoredPosition = posInicialP2 + new Vector2(0, Mathf.Sin(tempo - 0.8f) * 6f);
            if (ponto3 != null) ponto3.anchoredPosition = posInicialP3 + new Vector2(0, Mathf.Sin(tempo - 1.6f) * 6f);
        }
    }

    void OnEnable()
    {
        if (imageManager != null)
            imageManager.trackablesChanged.AddListener(OnImagensAtualizadas);
    }

    void OnDisable()
    {
        if (imageManager != null)
            imageManager.trackablesChanged.RemoveListener(OnImagensAtualizadas);
    }

    void OnImagensAtualizadas(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {
        foreach (var imagem in eventArgs.added)
            AtualizarAnimal(imagem);

        foreach (var imagem in eventArgs.updated)
            AtualizarAnimal(imagem);
    }

    void AtualizarAnimal(ARTrackedImage imagem)
    {
        string nome = imagem.referenceImage.name;

        if (nome != animalEscolhidoNoMenu) return;

        if (!animaisCriados.ContainsKey(nome))
        {
            foreach (var item in paginas)
            {
                if (item.nomeDaImagemNoLivro == nome && item.prefabDoAnimal != null)
                {
                    GameObject novoAnimal = Instantiate(item.prefabDoAnimal, imagem.transform);
                    novoAnimal.transform.localPosition = Vector3.zero;
                    animaisCriados[nome] = novoAnimal;
                    break;
                }
            }
        }

        bool estaVisivel = (imagem.trackingState == TrackingState.Tracking);

        if (animaisCriados.ContainsKey(nome))
            animaisCriados[nome].SetActive(estaVisivel);

        if (estaVisivel && !animalEncontrado)
        {
            animalEncontrado = true;
            if (painelProcurar != null) painelProcurar.SetActive(false);
            if (botaoAtivarEcoScan != null) botaoAtivarEcoScan.SetActive(true);
            if (bolhasFundoMar != null) bolhasFundoMar.SetActive(true);
            if (textoInstrucao != null) textoInstrucao.text = "Animal encontrado!";
        }
    }

    public void IrParaLimpeza()
    {
        SceneManager.LoadScene("04_Limpeza");
    }

    public void VoltarAoMenu()
    {
        SceneManager.LoadScene("02_Menu");
    }
}