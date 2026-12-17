using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private FollowPlayer playerCamera;

    private bool wasPaused = false;

    private void Start()
    {
        pausePanel.SetActive(false);
    }

    private void Update()
    {
        bool isPaused = playerCamera.IsPaused();

        // Only update UI when pause state changes
        if (isPaused != wasPaused)
        {
            pausePanel.SetActive(isPaused);
            wasPaused = isPaused;
        }
    }

    public void ResumeGame()
    {
        playerCamera.SetPaused(false);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
        //Else in normal gameplay
        Application.Quit();
    }
}