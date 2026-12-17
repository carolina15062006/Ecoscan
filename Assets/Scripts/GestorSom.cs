using UnityEngine;

public class GestorSom : MonoBehaviour
{
    public static GestorSom instancia;
    private AudioSource fonteAudio;
    private bool somAtivo = true;

    void Awake()
    {
        // Mantém a música a tocar entre todas as cenas sem duplicar
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);
            fonteAudio = GetComponent<AudioSource>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AlternarSom()
    {
        somAtivo = !somAtivo;
        if (fonteAudio != null)
        {
            // Usa mute para silenciar/retomar sem perder o ritmo da música
            fonteAudio.mute = !somAtivo;
        }
    }
}