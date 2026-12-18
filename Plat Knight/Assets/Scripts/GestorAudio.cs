using UnityEngine;

public class GestorAudio : MonoBehaviour
{
    [Header("Fontes de Áudio")]
    [SerializeField] private AudioSource musicaFundo;
    [SerializeField] private AudioSource fala;
    [SerializeField] private AudioSource musicaEasterEgg1;
    [SerializeField] private AudioSource musicaEasterEgg2; 

    [Header("Volumes da Música de Fundo")]
    [Range(0f, 1f)][SerializeField] private float volumeNormalFundo = 0.35f;
    [Range(0f, 1f)][SerializeField] private float volumeBaixoFundo = 0.05f;
    [SerializeField] private float velocidadeTransicao = 3f;

    private bool haPrioridadeATocar;

    private void Update()
    {
        haPrioridadeATocar = false;

        if (musicaFundo == null) 
            return;

        // Verifica se alguma fala ou algum Easter Egg está a tocar neste momento

        if( (musicaEasterEgg1 != null && musicaEasterEgg1.isPlaying)  || (musicaEasterEgg2 != null && musicaEasterEgg2.isPlaying) )
        {
            haPrioridadeATocar = true;
        }
       

        // Escolhe o volume alvo e faz a transição suave (fade)

        if (haPrioridadeATocar)
        {
            musicaFundo.volume = Mathf.Lerp(musicaFundo.volume, volumeBaixoFundo, Time.deltaTime * velocidadeTransicao);
        }

        musicaFundo.volume = Mathf.Lerp(musicaFundo.volume, volumeNormalFundo, Time.deltaTime * velocidadeTransicao);



    }

    
    
}
