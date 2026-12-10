using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

[System.Serializable]
public struct BotaoAnimalMenu
{
    public string idImagemLivro;      // Ex: Cavalo Marinho_1 (igual ao LivroImagens)
    public GameObject bordaLaranja;   // O objeto laranja de "em progresso" deste botão
    public GameObject bordaVerde;     // O objeto verde de "concluído" deste botão
}

public class ControladorMenu : MonoBehaviour
{
    [Header("Barra de Progresso")]
    public Slider barraProgresso;
    public TextMeshProUGUI textoBarra; // Ex: "0/9 salvos"

    [Header("Os 9 Animais do Mapa")]
    public BotaoAnimalMenu[] botoesAnimais;

    void Start()
    {
        int salvos = 0;
        string animalEmProgresso = PlayerPrefs.GetString("AnimalAtual", "");

        foreach (var item in botoesAnimais)
        {
            // Verifica se este animal já foi salvo na cena 04_Limpeza
            bool jaSalvo = PlayerPrefs.GetInt("Salvo_" + item.idImagemLivro, 0) == 1;

            // Ativa ou desativa a borda verde (concluído)
            if (item.bordaVerde != null)
                item.bordaVerde.SetActive(jaSalvo);

            // Ativa a borda laranja se for o animal atual em progresso e ainda não estiver salvo
            if (item.bordaLaranja != null)
                item.bordaLaranja.SetActive(!jaSalvo && item.idImagemLivro == animalEmProgresso);

            if (jaSalvo) salvos++;
        }

        // Atualiza o texto e faz a barra de progresso andar (de 0 a 9)
        if (textoBarra != null)
            textoBarra.text = salvos + "/9 salvos";

        if (barraProgresso != null)
        {
            barraProgresso.minValue = 0;
            barraProgresso.maxValue = 9;
            barraProgresso.value = salvos;
        }

        // Se os 9 já estiverem salvos, vai para o ecrã final
        if (salvos >= 9)
            SceneManager.LoadScene("05_Conclusao");
    }

    // Função chamada ao tocar num animal no telemóvel
    public void EscolherAnimal(string idImagemLivro)
    {
        // Marca este animal como "em progresso" e guarda
        PlayerPrefs.SetString("AnimalAtual", idImagemLivro);
        PlayerPrefs.Save();

        // Abre a cena da câmara AR
        SceneManager.LoadScene("03_ScanAR");
    }
}