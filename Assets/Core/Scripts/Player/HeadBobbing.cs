using UnityEngine;
using Unity.Cinemachine;

public class HeadBobbing : MonoBehaviour
{
    [HideInInspector] public PersistentCoreManager coreManager;
    public CinemachineBasicMultiChannelPerlin noise;

    private float idleAmplitude = 0.5f;
    private float idleFrequency = 0.3f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        coreManager = FindFirstObjectByType<PersistentCoreManager>();
    }

    // Update is called once per frame
    void Update()
    {
        ApplyBob(Time.deltaTime);
    }

    void ApplyBob(float time)
    {
        CharacterController rb = GetComponent<CharacterController>(); //Velocity of player

        Vector3 vel = rb.velocity;
        vel.y = 0; //0 out y (up) component for xz velocity only
        float velocity = vel.magnitude;

        float targetAmplitude = idleAmplitude;
        float targetFrequency = idleFrequency;

        if(Mathf.Abs(velocity) > 0.0001f)
        {
            targetAmplitude = idleAmplitude + (velocity * 0.1f); //Scale bob intensity from idle
            targetFrequency = idleFrequency + (velocity * 0.6f); //Scale bob frequency from idle
        }

        //Smoothly transition between moving and idle gains (increase 5f to snap faster, decrease to blend slower)
        noise.AmplitudeGain = Mathf.Lerp(noise.AmplitudeGain, targetAmplitude, time * 5f);
        noise.FrequencyGain = Mathf.Lerp(noise.FrequencyGain, targetFrequency, time * 5f);
    }
}