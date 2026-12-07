using UnityEngine;
using UnityEngine.SceneManagement;

// Buttons on the title screen call these.
public class TitleScreen : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Main"; // must match the game scene's file name exactly

    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        Application.Quit(); // closes the built game
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // stops Play mode in the editor
#endif
    }
}