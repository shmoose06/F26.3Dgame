using System.Collections.Generic;
using UnityEngine;

// The "pseudo inventory": remembers which keys the player has.
// Put this on the Player object.
public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory Instance { get; private set; }

    // A HashSet is a list with no duplicates and a fast "do I have this?" check
    private readonly HashSet<string> keys = new HashSet<string>();

    void Awake()
    {
        Instance = this;
    }

    public void AddKey(string keyId)
    {
        keys.Add(keyId);
        MessageUI.Show("Got the " + keyId + "!");
    }

    public bool HasKey(string keyId)
    {
        return keys.Contains(keyId);
    }
}