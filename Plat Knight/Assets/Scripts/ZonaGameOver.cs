using System;
using UnityEngine;

public class ZonaGameOver : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            gameManager.AtivarGameOver();
        }  

      
    }


}
