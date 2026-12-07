using System.Collections;
using UnityEngine;

// Puzzle 2: the old show's theme song. Walk into the area, watch the pads light up in order,
// then step on them in the same order. Solving it reveals the reward (a key).
// This object needs a big Box Collider with "Is Trigger" ticked covering the puzzle area.
public class SongPuzzle : MonoBehaviour
{
    [SerializeField] private SongPad[] pads;
    [SerializeField] private int[] sequence = { 0, 2, 1, 3 }; // pad numbers in order (0 = first pad in the list)
    [SerializeField] private float flashTime = 0.5f;
    [SerializeField] private float gapTime = 0.25f;
    [SerializeField] private GameObject reward;
    [SerializeField] private Vector3 rewardPosition = new Vector3(5f, 0f, -6f); // where the key appears when solved
    [SerializeField] private string solvedMessage = "The tune echoes through the store... a drawer pops open.";

    private int progress;    // how many correct steps so far
    private bool[] padDone;  // pads already stepped on correctly this try
    private bool started;
    private bool playing;    // true while the tune is being shown (input ignored)
    private bool solved;

    void Start()
    {
        if (reward != null) reward.SetActive(false);
        padDone = new bool[pads.Length];
        foreach (SongPad pad in pads)
            pad.OnStepped += HandleStep;
    }

    void OnTriggerEnter(Collider other)
    {
        if (started || solved) return;
        if (other.GetComponentInParent<PlayerInventory>() == null) return;
        started = true;
        StartCoroutine(PlaySequence());
    }

    IEnumerator PlaySequence()
    {
        playing = true;
        SetAllLit(false); // clear any pads left on from the last try
        padDone = new bool[pads.Length];
        MessageUI.Show("A tune starts playing... watch the floor.");
        yield return new WaitForSeconds(1f);

        foreach (int index in sequence)
        {
            yield return pads[index].Flash(flashTime);
            yield return new WaitForSeconds(gapTime);
        }

        progress = 0;
        playing = false;
        MessageUI.Show("Your turn: step on the pads in the same order.");
    }

    void SetAllLit(bool on)
    {
        foreach (SongPad p in pads) p.SetLit(on);
    }

    void HandleStep(SongPad pad)
    {
        if (!started || playing || solved) return;

        int index = System.Array.IndexOf(pads, pad);

        if (index == sequence[progress])
        {
            pad.PlaySound();
            pad.SetLit(true); // correct: stays lit until a mistake or the end
            padDone[index] = true;
            progress++;
            if (progress >= sequence.Length)
            {
                solved = true;
                SetAllLit(true); // every pad glows when the tune is complete
                if (reward != null)
                {
                    reward.transform.position = rewardPosition;
                    reward.SetActive(true);
                }
                MessageUI.Show(solvedMessage);
            }
        }
        else if (padDone[index])
        {
            // Stepping back onto a pad that's already lit does nothing
            return;
        }
        else
        {
            pad.PlaySound();
            MessageUI.Show("Wrong note! Listen again...");
            StartCoroutine(PlaySequence());
        }
    }
}