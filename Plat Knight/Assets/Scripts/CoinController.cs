using System;
using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] int rotateSpeed = 3;
    [SerializeField] private GameManager gameManager;

    void Update()
    {
        transform.Rotate(0, rotateSpeed, 0, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) {
        
                gameManager.AdicionarMoedas();
                Destroy(gameObject);    
        }
       
    }
}
