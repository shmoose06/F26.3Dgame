using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// The exit door behind the curtains. When Croak walks into it:
// his controls freeze, the win screen shows, and after a few seconds
// the title screen loads.
public class WinDoor : MonoBehaviour
{
    [SerializeField] private GameObject winPanel;          // a hidden UI panel with "YOU WIN" on it
    [SerializeField] private string winMessage = "You win!"; // used only if there's no win panel
    [SerializeField] private float delayBeforeTitle = 4f;   // seconds to show the win screen
    [SerializeField] private string titleSceneName = "Title"; // must match the title scene's name exactly

    private bool won;

    void Start()
    {
        if (winPanel != null) winPanel.SetActive(false); // hidden until the player wins
    }

    void OnTriggerEnter(Collider other)
    {
        if (won) return;
        PlayerInventory player = other.GetComponentInParent<PlayerInventory>();
        if (player == null) return;

        won = true;
        StartCoroutine(Win(player.gameObject));
    }

    IEnumerator Win(GameObject player)
    {
        // Freeze Croak by switching off his movement script (PlayerHandler stays untouched)
        Behaviour controls = player.GetComponent("PlayerHandler") as Behaviour;
        if (controls != null) controls.enabled = false;

        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb != null) rb.linearVelocity = Vector3.zero;

        if (winPanel != null) winPanel.SetActive(true);
        else MessageUI.Show(winMessage);

        // Realtime, so it still counts down even if the game is paused
        yield return new WaitForSecondsRealtime(delayBeforeTitle);

        Time.timeScale = 1f; // in case the pause menu changed it
        SceneManager.LoadScene(titleSceneName);
    }
}