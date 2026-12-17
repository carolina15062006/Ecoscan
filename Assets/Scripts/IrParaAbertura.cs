using UnityEngine;
using UnityEngine.SceneManagement;

public class IrParaAbertura : MonoBehaviour
{
    public void VoltarParaAbertura()
    {
        SceneManager.LoadScene("01_Abertura");
    }
}