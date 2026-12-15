using UnityEngine;

public class balloonManager : MonoBehaviour
{
    [Header("Growth")]
    public float growthSpeed = 0.2f;
    public float maxSize = 3f;
    private bool isFull = false;

    private Vector3 startingScale;

    void Start()
    {
        startingScale = transform.localScale;
    }

    void Update()
    {
        GrowBalloon();
    }

    void GrowBalloon()
    {
        if (!isFull)
        {
            transform.localScale += Vector3.one * growthSpeed * Time.deltaTime;
        }
        
        if (transform.localScale.x >= maxSize)
        {
            isFull = true;
        }
    }

    public void PopBalloon()
    {
        Destroy(gameObject);
    }
//    private void OnTriggerEnter(Collider other)
//    {
//        if (other.CompareTag("PlayerWeapon"))
//        {
//            PopBalloon();
//        }
//    }
}
