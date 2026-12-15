using UnityEngine;

public class NeedleHitbox : MonoBehaviour
{
    [SerializeField] private float graceTime = 0.1f; // counts as striking for a moment after moving

    public bool IsStriking => Time.time - lastMoveTime <= graceTime;

    private Vector3 lastLocalPosition;
    private float lastMoveTime = -10f;

    void Start()
    {
        lastLocalPosition = transform.localPosition;
    }

    void LateUpdate()
    {
        // Walking and turning move the whole player, not the needle's LOCAL position.
        // Only the attack thrust changes it.
        if ((transform.localPosition - lastLocalPosition).sqrMagnitude > 0.000001f)
            lastMoveTime = Time.time;

        lastLocalPosition = transform.localPosition;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Needle touched: " + other.name);
        Debug.Log("IsStriking = " + IsStriking);

        if (!IsStriking)
            return;

        balloonManager balloon = other.GetComponentInParent<balloonManager>();

        if (balloon != null)
        {
            Debug.Log("POPPING BALLOON");
            balloon.PopBalloon();
        }
    }

}