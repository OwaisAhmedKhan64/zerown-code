using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    private List<KeyCard> collectedKeyCards = new List<KeyCard>();


    public void addKeyCard(KeyCard key_card)
    {
        Debug.Log("Adding KeyCard (in function).");
        collectedKeyCards.Add(key_card);
    }

    public bool hasKeyCard(KeyCard key_card)
    {
        return collectedKeyCards.Contains(key_card);
    }

    public void removeKeyCard(KeyCard key_card)
    {
        collectedKeyCards.Remove(key_card);
    }
}
