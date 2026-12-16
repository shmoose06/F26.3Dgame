using UnityEngine;

// Test-scene helper for previewing Croak's animations (not used in the real level).
// Hold W/Up to walk in place, A/D to turn, Space to stab.
[RequireComponent(typeof(Animator))]
public class CroakAnimPreview : MonoBehaviour
{
    [SerializeField] private float turnSpeed = 120f;
    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        bool walking = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
        animator.SetFloat("Speed", walking ? 1f : 0f, 0.1f, Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Space))
            animator.SetTrigger("Stab");

        transform.Rotate(0f, Input.GetAxisRaw("Horizontal") * turnSpeed * Time.deltaTime, 0f);
    }
}
