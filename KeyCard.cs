using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyCard : MonoBehaviour
{
    [SerializeField] private string keyID;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
        {
            return;
        }

        Debug.Log("Collided with KeyCard.");

        PlayerInventory inventory = collision.GetComponent<PlayerInventory>();

        Debug.Log("Accessing inventory.");

        if (inventory == null)
        {
            Debug.Log("Null inventory.");
            return;
        }

        Debug.Log("Adding KeyCard");

        inventory.addKeyCard(this);

        gameObject.SetActive(false);
    }
}
