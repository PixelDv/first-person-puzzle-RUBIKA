using System.Collections.Generic;
using UnityEngine;

public class FoostepsPlayer : MonoBehaviour
{
    [Header("Footstep Audio")]
    [SerializeField] private List<AudioClip> footstepSounds = new List<AudioClip>();
    [SerializeField] private AudioSource footstepAudioSource;

    [Header("Breathing Audio (Dual-Source Crossfade)")]
    [SerializeField] private AudioClip breathingClip;
    [SerializeField] private AudioSource breathingSourceA;
    [SerializeField] private AudioSource breathingSourceB;
    [Range(0f, 1f)]
    [SerializeField] private float maxBreathingVolume = 1f;

    [Header("Breathing Timing & Fades")]
    [SerializeField] private float runSpeedThreshold = 5.5f;
    [Tooltip("How many seconds of continuous running before breathing starts fading in.")]
    [SerializeField] private float breathStartDelay = 1.5f;
    [Tooltip("How long it takes for breathing to gradually fade in to full volume.")]
    [SerializeField] private float breathFadeInDuration = 1.5f;
    [Tooltip("Where the active running loop begins (seconds).")]
    [SerializeField] private float breathLoopStart = 0.0f;
    [Tooltip("Where the running loop ends and the recovery wind-down begins (seconds).")]
    [SerializeField] private float breathLoopEnd = 5.2f;
    [Tooltip("Crossfade duration in seconds for loop wraps and wind-down transitions.")]
    [SerializeField] private float breathCrossfadeDuration = 0.35f;
    [SerializeField] private Vector2 breathingPitchRange = new Vector2(0.92f, 1.08f);

    [Header("Ground Check")]
    [SerializeField] private float rayDistance = 0.2f;
    [SerializeField] private LayerMask groundLayers = ~0;

    [Header("Footstep Settings")]
    [SerializeField] private float baseFootstepInterval = 0.5f;
    [SerializeField] private float referenceWalkSpeed = 4f;
    [SerializeField] private float minFootstepInterval = 0.2f;
    [SerializeField] private Vector2 footstepPitchRange = new Vector2(0.95f, 1.05f);

    private CapsuleCollider capsule;
    private Vector3 previousPosition;
    private float footstepTimer;
    private int lastFootstepIndex = -1;

    // Breathing state
    private float runDurationTimer;
    private bool isBreathingActive;
    private bool useSourceA = true;
    private float crossfadeTimer;
    private float currentTransitionDuration;
    private bool isCrossfading;
    private float targetVolumeA;
    private float targetVolumeB;

    public bool IsGrounded { get; private set; }
    public float CurrentHorizontalSpeed { get; private set; }

    private void Awake()
    {
        capsule = GetComponent<CapsuleCollider>();
        if (footstepAudioSource == null)
        {
            footstepAudioSource = GetComponent<AudioSource>();
        }
    }

    private void Start()
    {
        previousPosition = transform.position;
    }

    private void Update()
    {
        Vector3 movement = transform.position - previousPosition;
        previousPosition = transform.position;

        float horizontalDistance = new Vector2(movement.x, movement.z).magnitude;
        CurrentHorizontalSpeed = Time.deltaTime > 0f ? horizontalDistance / Time.deltaTime : 0f;

        IsGrounded = CheckGrounded();

        UpdateFootsteps();
        UpdateBreathing();
    }

    private void UpdateFootsteps()
    {
        if (CurrentHorizontalSpeed <= 0.05f || !IsGrounded)
        {
            footstepTimer = 0f;
            return;
        }

        float speedRatio = Mathf.Max(0.1f, CurrentHorizontalSpeed / referenceWalkSpeed);
        float dynamicInterval = Mathf.Max(minFootstepInterval, baseFootstepInterval / speedRatio);

        footstepTimer += Time.deltaTime;
        if (footstepTimer >= dynamicInterval)
        {
            footstepTimer = 0f;
            PlayRandomFootstep();
        }
    }

    private void UpdateBreathing()
    {
        if (breathingSourceA == null || breathingSourceB == null || breathingClip == null)
        {
            return;
        }

        bool isRunning = CurrentHorizontalSpeed >= runSpeedThreshold;

        if (isRunning)
        {
            runDurationTimer += Time.deltaTime;
        }
        else
        {
            runDurationTimer = Mathf.Max(0f, runDurationTimer - Time.deltaTime * 1.5f);
        }

        AudioSource activeSource = useSourceA ? breathingSourceA : breathingSourceB;
        AudioSource inactiveSource = useSourceA ? breathingSourceB : breathingSourceA;

        // 1. Trigger gradual fade-in after running past the delay threshold
        if (isRunning && !isBreathingActive && runDurationTimer >= breathStartDelay)
        {
            isBreathingActive = true;
            StartVoice(activeSource, breathLoopStart, 0f, maxBreathingVolume);
            BeginTransition(breathFadeInDuration);
        }
        // 2. While actively running & breathing, crossfade before hitting breathLoopEnd
        else if (isRunning && isBreathingActive)
        {
            float triggerPoint = breathLoopEnd - breathCrossfadeDuration;
            if (!isCrossfading && activeSource.isPlaying && activeSource.time >= triggerPoint)
            {
                SwapVoices(out activeSource, out inactiveSource);
                StartVoice(activeSource, breathLoopStart, 0f, maxBreathingVolume);
                BeginTransition(breathCrossfadeDuration);
            }
        }
        // 3. Stopped running while breathing was active -> crossfade into wind-down section
        else if (!isRunning && isBreathingActive)
        {
            isBreathingActive = false;
            runDurationTimer = 0f;

            // Match wind-down volume to how loud the breathing had faded in so far
            float currentLevel = activeSource.volume;

            SwapVoices(out activeSource, out inactiveSource);
            StartVoice(activeSource, breathLoopEnd, 0f, currentLevel);
            BeginTransition(breathCrossfadeDuration);
        }

        // 4. Process active fade-in / crossfade
        if (isCrossfading)
        {
            crossfadeTimer += Time.deltaTime;
            float t = currentTransitionDuration > 0f ? Mathf.Clamp01(crossfadeTimer / currentTransitionDuration) : 1f;

            // Smooth S-curve fade so volume ramps gently from silence
            float smoothT = t * t * (3f - 2f * t);
            float activeTarget = useSourceA ? targetVolumeA : targetVolumeB;
            float inactiveTarget = useSourceA ? targetVolumeB : targetVolumeA;

            activeSource.volume = smoothT * activeTarget;

            if (inactiveSource.isPlaying)
            {
                inactiveSource.volume = (1f - smoothT) * inactiveTarget;
            }

            if (t >= 1f)
            {
                isCrossfading = false;
                activeSource.volume = activeTarget;
                if (inactiveSource.isPlaying)
                {
                    inactiveSource.Stop();
                    inactiveSource.volume = 0f;
                }
            }
        }
    }

    private void SwapVoices(out AudioSource activeSource, out AudioSource inactiveSource)
    {
        useSourceA = !useSourceA;
        activeSource = useSourceA ? breathingSourceA : breathingSourceB;
        inactiveSource = useSourceA ? breathingSourceB : breathingSourceA;
    }

    private void BeginTransition(float duration)
    {
        isCrossfading = true;
        crossfadeTimer = 0f;
        currentTransitionDuration = duration;
    }

    private void StartVoice(AudioSource source, float startTime, float initialVolume, float targetVolume)
    {
        source.clip = breathingClip;
        source.loop = false;
        source.time = Mathf.Clamp(startTime, 0f, breathingClip.length - 0.05f);
        source.pitch = Random.Range(breathingPitchRange.x, breathingPitchRange.y);
        source.volume = initialVolume;

        if (source == breathingSourceA)
        {
            targetVolumeA = targetVolume;
        }
        else
        {
            targetVolumeB = targetVolume;
        }

        source.Play();
    }

    private bool CheckGrounded()
    {
        if (capsule == null)
        {
            return false;
        }

        Vector3 origin = capsule.bounds.center;
        origin.y = capsule.bounds.min.y + 0.05f;

        return Physics.Raycast(origin, Vector3.down, rayDistance, groundLayers, QueryTriggerInteraction.Ignore);
    }

    public void PlayRandomFootstep()
    {
        if (footstepAudioSource == null || footstepSounds == null || footstepSounds.Count == 0)
        {
            return;
        }

        int index = GetNonRepeatingIndex(footstepSounds.Count, lastFootstepIndex);
        lastFootstepIndex = index;

        AudioClip clip = footstepSounds[index];
        if (clip != null)
        {
            footstepAudioSource.pitch = Random.Range(footstepPitchRange.x, footstepPitchRange.y);
            footstepAudioSource.PlayOneShot(clip);
        }
    }

    private int GetNonRepeatingIndex(int count, int lastIndex)
    {
        if (count <= 1)
        {
            return 0;
        }

        int index = Random.Range(0, count);
        if (index == lastIndex)
        {
            index = (index + Random.Range(1, count)) % count;
        }

        return index;
    }
}