using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecurityGate : MonoBehaviour, IInteractable
{
    [SerializeField] private KeyCard gateCard;
    [SerializeField] private GameObject missionCompletePanel;
    private bool isOpened = false;

    private Animator anim;
    private Collider2D gateCollider;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        gateCollider = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        Debug.Log("Hit the door!");

        PlayerInventory inventory = collision.gameObject.GetComponent<PlayerInventory>();

        if (inventory == null)
        {
            Debug.Log("Null Inventory.");
            return;
        }

        if (inventory.hasKeyCard(gateCard))
        {
            OpenGate();
        }
        else
        {
            Debug.Log($"Access Denied.");
        }
    }

    private void OpenGate()
    {
        if (anim != null)
        {
            anim.SetTrigger("open");
        }

        isOpened = true;

        Debug.Log("Gate Unlocked.");
    }

    public void Interact()
    {
        if (isOpened)
        {
            Debug.Log("Mission Complete!");

            if (missionCompletePanel != null) missionCompletePanel.SetActive(true);

            Time.timeScale = 0f;
        }
        else
        {
            Debug.Log("The gate is still locked!");
        }
    }
}