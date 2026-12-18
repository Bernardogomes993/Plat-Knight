using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int moedas = 0;
    [SerializeField] private int moedasNecessarias = 5;
    [SerializeField] private float distancia = 5f;

    [Header("Controlo do Jogador")]
    [SerializeField] private MonoBehaviour controladorJogador;
    [SerializeField] private Transform jogador;

    [Header("Interface do Diálogo e Ponte")]
    [SerializeField] private TextMeshProUGUI textoDialogo;
    [SerializeField] private GameObject avisoInteracao;
    [SerializeField] private GameObject botaoAbrirPonte;
    [SerializeField] private float tempoVisivel = 3f;

    [Header("Fade Out e Fim de Jogo")]
    [SerializeField] private float duracaoAnimacaoPonte = 6f;
    [SerializeField] private GameObject fadePanel;
    [SerializeField] private Animator fadeAnimator;       // Mesmo Animator do menu inicial
    [SerializeField] private float duracaoFadeOut = 1.0f; // Duração do escurecimento
    [SerializeField] private GameObject textoVitoria;
    [SerializeField] private GameObject textoGameOver;
    [SerializeField] private GameObject botaoRecomecar;
    [SerializeField] private GameObject botaoSair;

    [SerializeField] private GameObject scoreText;
    [SerializeField] private GameObject levelText;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip somMoeda;
    [SerializeField] private AudioClip falaNpc;

    private Coroutine coroutineAtual;
    private bool jogoTerminou = false;



    private void Start()
    {
        AtualizarMoedas();
        textoDialogo.gameObject.SetActive(false);
        if (avisoInteracao != null) avisoInteracao.SetActive(false);
        if (botaoAbrirPonte != null) botaoAbrirPonte.SetActive(false);

        if (textoVitoria != null) textoVitoria.SetActive(false);
        if (textoGameOver != null) textoGameOver.SetActive(false);
        if (botaoRecomecar != null) botaoRecomecar.SetActive(false);
        if (botaoSair != null) botaoSair.SetActive(false);


    }

    public void AdicionarMoedas()
    {
        moedas++;
        AtualizarMoedas();
        if (audioSource != null && somMoeda != null)
        {
            audioSource.PlayOneShot(somMoeda);
        }
    }

    public void AtualizarMoedas()
    {
        TextMeshProUGUI textoScore = scoreText.GetComponent<TextMeshProUGUI>();

        if (textoScore != null)
        {
            textoScore.text = "Score: " + moedas;
        }
    }

    private void Update()
    {

        if ((botaoAbrirPonte != null && botaoAbrirPonte.activeSelf) ||
            (botaoRecomecar != null && botaoRecomecar.activeSelf) ||
            jogoTerminou) return;

        Vector3 origem = jogador.position + Vector3.up * 1.0f;


        RaycastHit hit;
        bool aOlharParaNpc = Physics.Raycast(origem, jogador.forward, out hit, distancia)
                             && hit.collider.CompareTag("Npc");

        if (avisoInteracao != null)
        {
            avisoInteracao.SetActive(aOlharParaNpc);
        }

        if (aOlharParaNpc && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)


        {
            if (audioSource != null && falaNpc != null)
            {
                audioSource.PlayOneShot(falaNpc);
            }
            NpcMovement npc = hit.collider.GetComponentInParent<NpcMovement>();


            if (coroutineAtual != null)
                StopCoroutine(coroutineAtual);

            if (moedas >= moedasNecessarias)

            {
                if (npc != null)
                {
                    npc.PararPatrulha();
                }

                PararJogador();


                textoDialogo.gameObject.SetActive(true);
                textoDialogo.text = "Parabéns! Já tens as " + moedasNecessarias + " moedas!";
                botaoAbrirPonte.SetActive(true);

                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                int faltam = moedasNecessarias - moedas;
                string mensagem = "Tens " + moedas + "/" + moedasNecessarias + " moedas. Faltam " + faltam + "!";
                textoDialogo.gameObject.SetActive(true);
                textoDialogo.text = mensagem;
                CancelInvoke(nameof(EsconderTexto));
                Invoke(nameof(EsconderTexto), 3f);


            }
        }
    }

    public void AoClicarAbrirPonte()
    {
        jogoTerminou = true;
        botaoAbrirPonte.SetActive(false);
        textoDialogo.gameObject.SetActive(false);
        avisoInteracao.SetActive(false);
        PararJogador();
        StartCoroutine(SequenciaFimDeJogo(true));
    }

    public void AtivarGameOver()
    {
        if (jogoTerminou)
        {
            return;
        }

        jogoTerminou = true;
        if (avisoInteracao != null) avisoInteracao.SetActive(false);
        if (textoDialogo != null) textoDialogo.gameObject.SetActive(false);
        if (botaoAbrirPonte != null) botaoAbrirPonte.SetActive(false);

        PararJogador();
        StartCoroutine(SequenciaFimDeJogo(false));

    }

    private void PararJogador()
    {
        // 1. Zera a animação de corrida (para o Knight voltar à pose Idle)
        Animator animJogador = jogador.GetComponentInChildren<Animator>();
        if (animJogador != null)
        {
            animJogador.SetFloat("Speed", 0f);
            animJogador.SetFloat("MotionSpeed", 0f);
        }


        // 3. Desliga o script de movimento e o CharacterController

        if (controladorJogador != null) controladorJogador.enabled = false;

    }

    private IEnumerator SequenciaFimDeJogo(bool vitoria)
    {
        if (vitoria)
        {
            yield return new WaitForSeconds(duracaoAnimacaoPonte);
        }


        // 2. Reativa o painel preto e dispara o Fade Out (transparente -> preto)
        if (fadePanel != null) fadePanel.SetActive(true);
        if (fadeAnimator != null) fadeAnimator.SetTrigger("FazerFadeOut");



        // 3. Espera o ecrã ficar totalmente preto
        yield return new WaitForSeconds(duracaoFadeOut);

        // 4. Pausa o jogo, liberta o rato e mostra os botões finais por cima do fundo preto
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (vitoria && textoVitoria != null) textoVitoria.SetActive(true);
        if (!vitoria && textoGameOver != null) textoGameOver.SetActive(true);

        if (scoreText != null) scoreText.SetActive(false);
        if (levelText != null) levelText.SetActive(false);

        if (botaoRecomecar != null) botaoRecomecar.SetActive(true);
        if (botaoSair != null) botaoSair.SetActive(true);

    }

    public void RecomecarJogo()
    {
        MenuInicial.saltarMenu = true;
        StopAllCoroutines();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void SairDoJogo()
    {
        Debug.Log("A sair do jogo...");
        Application.Quit();
    }


    private void EsconderTexto()
    {
        textoDialogo.gameObject.SetActive(false);
    }
}
