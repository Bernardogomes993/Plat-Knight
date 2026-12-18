using System.Collections;
using UnityEngine;

public class NpcMovement : MonoBehaviour
{
    [SerializeField] private float distanciaX = 4f;
    [SerializeField] private float velocidade = 2f;
    [SerializeField] private float tempoPausa = 1f;

    private Vector3 pontoA;
    private Vector3 pontoB;

    private Animator animNpc;

    private void Start()
    {
        animNpc = GetComponentInChildren<Animator>();
        pontoA = transform.position;
        pontoB = pontoA + Vector3.right * distanciaX;

        StartCoroutine(PatrulharX());
    }

    private IEnumerator PatrulharX()
    {
        while (true)
        {
            if (animNpc != null)
            {
                animNpc.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
                animNpc.SetBool("AAndar", true);
            }
            yield return StartCoroutine(MovePara(pontoB));

            if (animNpc != null)
            {
                animNpc.SetBool("AAndar", false);
            }
            yield return new WaitForSeconds(tempoPausa);

            if (animNpc != null)
            {
                animNpc.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
                animNpc.SetBool("AAndar", true);
            }

            yield return StartCoroutine(MovePara(pontoA));

            if (animNpc != null) animNpc.SetBool("AAndar", false);
            yield return new WaitForSeconds(tempoPausa);
        }
    }

    private IEnumerator MovePara(Vector3 destino)
    {
        while(Vector3.Distance(transform.position , destino) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, destino, velocidade * Time.deltaTime);
            yield return null;
        }

        transform.position = destino;
    }

    public void PararPatrulha()
    {
        if(animNpc != null)
        {
            animNpc.SetBool("AAndar", false);
        }
        StopAllCoroutines(); 
    }
}
