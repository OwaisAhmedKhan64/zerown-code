using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallPit : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth health = other.GetComponentInParent<PlayerHealth>();

            if (health != null)
            {
                health.Die();
                Debug.Log("Player fell into a pit!");
            }
        }
    }
}
