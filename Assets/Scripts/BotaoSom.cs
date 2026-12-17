using UnityEngine;
using UnityEngine.UI;

public class BotaoSom : MonoBehaviour
{
    void Start()
    {
        GetComponent<Button>().onClick.AddListener(AlternarSom);
    }

    public void AlternarSom()
    {
        if (GestorSom.instancia != null)
        {
            GestorSom.instancia.AlternarSom();
        }
    }
}