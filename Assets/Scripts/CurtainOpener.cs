using System.Collections;
using UnityEngine;

public class CurtainOpener : MonoBehaviour
{
    [SerializeField] private Transform leftCurtain;
    [SerializeField] private Transform rightCurtain;
    [SerializeField] private float openWidth = 2f;     // how wide each curtain is when fully gathered
    [SerializeField] private float openDuration = 4f;  // seconds to open (bigger = slower)
    [SerializeField] private string openMessage = "The curtains begin to part...";
    [SerializeField] private AudioSource openSound;    // optional

    private bool opened;

    public void Open()
    {
        if (opened) return; // only open once
        opened = true;

        if (!string.IsNullOrEmpty(openMessage)) MessageUI.Show(openMessage);
        if (openSound != null) openSound.Play();

        StartCoroutine(OpenRoutine());
    }

    IEnumerator OpenRoutine()
    {
        // Remember where each curtain's OUTER edge is, so it stays fixed while the curtain narrows
        float leftStartWidth = leftCurtain.localScale.x;
        float rightStartWidth = rightCurtain.localScale.x;
        float leftOuterEdge = leftCurtain.position.x - leftStartWidth / 2f;   // left curtain: outer edge is on the left
        float rightOuterEdge = rightCurtain.position.x + rightStartWidth / 2f; // right curtain: outer edge is on the right

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / openDuration;
            float eased = Mathf.SmoothStep(0f, 1f, t); // starts slow, speeds up, ends slow

            SetWidth(leftCurtain, Mathf.Lerp(leftStartWidth, openWidth, eased), leftOuterEdge, true);
            SetWidth(rightCurtain, Mathf.Lerp(rightStartWidth, openWidth, eased), rightOuterEdge, false);
            yield return null;
        }
    }

    // Changes a curtain's width while keeping its outer edge where it was
    void SetWidth(Transform curtain, float width, float outerEdge, bool isLeft)
    {
        Vector3 scale = curtain.localScale;
        scale.x = width;
        curtain.localScale = scale;

        Vector3 pos = curtain.position;
        pos.x = isLeft ? outerEdge + width / 2f : outerEdge - width / 2f;
        curtain.position = pos;
    }
}