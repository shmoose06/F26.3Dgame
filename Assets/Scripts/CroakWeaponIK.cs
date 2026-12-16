using UnityEngine;

// Keeps Croak's right hand on the seam-ripper (the "Needle" object next to his model under Player).
// PlayerHandler still moves and aims the needle; this just bends his arm so his hand holds it.
// Goes on the object with Croak's Animator. The Animator layer needs "IK Pass" turned on.
[RequireComponent(typeof(Animator))]
public class CroakWeaponIK : MonoBehaviour
{
    [SerializeField] private Transform weapon;                                // found automatically if left empty
    [SerializeField] private Vector3 gripOffset = new Vector3(0f, -0.35f, 0f); // grip point, in the weapon's local space
    [SerializeField, Range(0f, 1f)] private float handWeight = 1f;
    [SerializeField, Range(0f, 1f)] private float elbowHintWeight = 0.5f;

    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
        if (weapon == null && transform.parent != null)
            weapon = transform.parent.Find("Needle");
    }

    void OnAnimatorIK(int layerIndex)
    {
        if (weapon == null || !weapon.gameObject.activeInHierarchy) return;

        // Hand goes to the grip point on the shaft
        animator.SetIKPositionWeight(AvatarIKGoal.RightHand, handWeight);
        animator.SetIKPosition(AvatarIKGoal.RightHand, weapon.TransformPoint(gripOffset));

        // Keep the elbow out to the side and a little back so the arm bends naturally
        Vector3 elbow = transform.position + transform.right * 0.6f + transform.up * 0.9f - transform.forward * 0.3f;
        animator.SetIKHintPositionWeight(AvatarIKHint.RightElbow, elbowHintWeight);
        animator.SetIKHintPosition(AvatarIKHint.RightElbow, elbow);
    }

    // Shows the grip point in the Scene view when this object is selected
    void OnDrawGizmosSelected()
    {
        if (weapon == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(weapon.TransformPoint(gripOffset), 0.06f);
    }
}
