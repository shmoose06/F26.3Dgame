using UnityEngine;

// Puzzle 1: set the switches to match the pattern on the old show poster.
// When every switch matches the solution, the hidden reward (a key) appears.
public class LightBoardPuzzle : MonoBehaviour
{
    [SerializeField] private LightSwitch[] switches;
    [SerializeField] private bool[] solution;          // same length as switches: ticked = must be ON
    [SerializeField] private GameObject reward;         // a KeyPickup object, hidden until solved
    [SerializeField] private string solvedMessage = "The stage lights hum to life... something clicked.";

    private bool solved;

    void Start()
    {
        if (switches.Length != solution.Length)
            Debug.LogWarning("LightBoardPuzzle: Switches and Solution need the same number of entries.");

        if (reward != null) reward.SetActive(false);

        foreach (LightSwitch s in switches)
            s.OnToggled += CheckSolution; // run CheckSolution every time any switch is flipped
    }

    void CheckSolution()
    {
        if (solved) return;

        for (int i = 0; i < switches.Length && i < solution.Length; i++)
        {
            if (switches[i].IsOn != solution[i]) return; // one is wrong, not solved yet
        }

        solved = true;
        foreach (LightSwitch s in switches) s.Locked = true;
        if (reward != null) reward.SetActive(true);
        MessageUI.Show(solvedMessage);
    }
}