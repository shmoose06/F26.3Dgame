using TMPro;
using UnityEngine;

// Shows short messages on screen ("Locked", "Got the key", "Press E").
// Put this on a Canvas object and drag a TextMeshPro text into the Text slot.
// Any script can call: MessageUI.Show("your message");
public class MessageUI : MonoBehaviour
{
    private static MessageUI instance;

    [SerializeField] private TMP_Text text;
    [SerializeField] private float showTime = 2f; // seconds a message stays up

    private float hideAt;

    void Awake()
    {
        instance = this;
        if (text != null) text.text = "";
    }

    void Update()
    {
        if (text != null && text.text != "" && Time.time >= hideAt)
            text.text = "";
    }

    public static void Show(string message)
    {
        // If there's no message UI in the scene, fall back to the Console
        if (instance == null || instance.text == null)
        {
            Debug.Log(message);
            return;
        }
        instance.text.text = message;
        instance.hideAt = Time.time + instance.showTime;
    }
}