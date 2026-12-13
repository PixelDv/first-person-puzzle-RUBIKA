using UnityEngine;

public class DrawerAudio : MonoBehaviour
{
    public AudioSource drawerSound;
    public Rigidbody rb;
    public float MinimumSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (rb.linearVelocity.magnitude > MinimumSpeed)
        {
            drawerSound.Play();
        }
    }
}
