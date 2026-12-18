using UnityEngine;

public class EasterEgg : MonoBehaviour
{

    [Header("Pais Natal (Objetos na Scene)")]
    [SerializeField] private Transform paiNatal1;
    [SerializeField] private Transform paiNatal2;

    [Header("Altura Y do telhado onde ficam os pés")]
    [SerializeField] private float alturaPeTelhado = 0f;

    [Header("Música de Natal")]
    [SerializeField] private AudioSource audioSourceNatal;

    [Header("Comportamento quando a música acaba")]
    [SerializeField] private bool voltarADeitarNoFim = true;
    [SerializeField] private bool permitirRepetir = false;

    private bool estaADancar = false;
    private bool jaAtivou = false;

    // Guarda a posição e rotação iniciais (deitados) para poder restaurar no fim
    private Vector3 posInicial1, posInicial2;
    private Quaternion rotInicial1, rotInicial2;

    private void Start()
    {
        if (paiNatal1 != null)
        {
            posInicial1 = paiNatal1.position;
            
            rotInicial1 = paiNatal1.rotation;
            if (paiNatal1.GetComponent<Animator>() != null)
                paiNatal1.GetComponent<Animator>().enabled = false;
        }

        if (paiNatal2 != null)
        {
            posInicial2 = paiNatal2.position;
            rotInicial2 = paiNatal2.rotation;
            
            if (paiNatal2.GetComponent<Animator>() != null)
                paiNatal2.GetComponent<Animator>().enabled = false;
        }
    }

    private void Update()
    {
        // Quando estiverem a dançar e a música chegar ao fim, pára tudo
        if (estaADancar && audioSourceNatal != null && !audioSourceNatal.isPlaying)
        {
            estaADancar = false;
            PararDeDancar(paiNatal1, posInicial1, rotInicial1);
            PararDeDancar(paiNatal2, posInicial2, rotInicial2);
            

            if (permitirRepetir)
            {
                jaAtivou = false;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!jaAtivou && other.CompareTag("Player"))
        {
            jaAtivou = true;
            estaADancar = true;

            AcordarEDancar(paiNatal1);
            AcordarEDancar(paiNatal2);

            if (audioSourceNatal != null)
            {
                audioSourceNatal.Play();
            }
        }
    }

    private void AcordarEDancar(Transform paiNatal)
    {
        if (paiNatal == null) return;

        // 1. Põe o Pai Natal de pé (mantendo a direção Y para onde estava virado)
        Vector3 rotacaoAtual = paiNatal.eulerAngles;
        paiNatal.rotation = Quaternion.Euler(0f, rotacaoAtual.y, 0f);

        // 2. Ajusta a altura Y para os pés ficarem assentes no telhado

        Vector3 posAtual = paiNatal.position;
        paiNatal.position = new Vector3(posAtual.x, alturaPeTelhado, posAtual.z);


        // 3. Liga o Animator para começar a dançar
        Animator anim = paiNatal.GetComponent<Animator>();
        if (anim != null)
        {
            anim.enabled = true;
           
        }
    }

    private void PararDeDancar(Transform paiNatal, Vector3 posInicial, Quaternion rotInicial)
    {
        if (paiNatal == null) return;

        // 1. Desliga o Animator para congelar o movimento

        Animator anim = paiNatal.GetComponent<Animator>();
        if (anim != null)
        {

            anim.enabled = false;
        }

        // 2. Se a opção estiver marcada, volta a deitá-los exatamente onde estavam
        if (voltarADeitarNoFim)
        {
            paiNatal.position = posInicial;
            paiNatal.rotation = rotInicial;
        }
    }
}
