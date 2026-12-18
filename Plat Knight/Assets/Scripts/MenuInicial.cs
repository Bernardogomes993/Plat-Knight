using System.Collections;
using UnityEngine;

public class MenuInicial : MonoBehaviour
{

    public static bool saltarMenu = false;
    [SerializeField] private GameObject startButton;
    [SerializeField] private GameObject quitButton;
    [SerializeField] private GameObject quitRestart;
    [SerializeField] private GameObject fadePanel;

    [SerializeField] private GameObject tituloText;

    [SerializeField] private GameObject scoreText;

    [SerializeField] private GameObject levelText;


    [SerializeField] private Animator fadeAnimator;

 
    [SerializeField] private float duracaoFade = 1.0f;
    private bool aIniciar = false;

    private void Start()
    {

        if (saltarMenu)
        {
            saltarMenu = false; 
            if (tituloText != null) tituloText.SetActive(false);
            if (startButton != null) startButton.SetActive(false);
            if (quitButton != null) quitButton.SetActive(false);
            if (fadePanel != null) fadePanel.SetActive(false);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Time.timeScale = 1f;

            return;
        }
    


        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        tituloText.SetActive(true);
        startButton.SetActive(true);
        fadePanel.SetActive(true);
        quitButton.SetActive(true);
        scoreText.SetActive(false);
        levelText.SetActive(false);

        Time.timeScale = 0f;
    }

    public void clicarStart()
    {
        if (aIniciar)
        {
            return;
        }

        StartCoroutine(SequenciaIniciarJogo());
    }

    public void ClicarQuit()
    {
        Debug.Log("A sair...");
        Application.Quit();
    }

    private IEnumerator SequenciaIniciarJogo()
    {
        aIniciar = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        startButton.SetActive(false);
        quitButton.SetActive(false);
        tituloText.SetActive(false);
        scoreText.SetActive(true);
        levelText.SetActive(true);
        fadeAnimator.SetTrigger("FazerFadeIn");

        Time.timeScale = 1f;
        yield return new WaitForSeconds(duracaoFade);
        fadePanel.SetActive(false);
       

    }
    private void OnDisable()
    {
        StopAllCoroutines();
    }
}
