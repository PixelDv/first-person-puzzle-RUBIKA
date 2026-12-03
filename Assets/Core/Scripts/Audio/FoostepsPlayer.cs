using System;
using System.Collections.Generic;
using UnityEngine;

public class FoostepsPlayer : MonoBehaviour
{
    [Serializable]
    public class SurfaceCategory
    {
        public string categoryName;
        public List<Material> materials = new List<Material>();
        public List<AudioClip> soundPool = new List<AudioClip>();

        public bool Matches(Material target)
        {
            return target != null && materials.Contains(target);
        }

        public AudioClip GetRandomSound()
        {
            if (soundPool == null || soundPool.Count == 0)
            {
                return null;
            }

            int index = UnityEngine.Random.Range(0, soundPool.Count);
            return soundPool[index];
        }
    }

    // VARIABLES
    [SerializeField] private List<SurfaceCategory> surfaceCategories = new List<SurfaceCategory>();

    [SerializeField] private float rayDistance = 0.2f;
    [SerializeField] private LayerMask groundLayers = ~0;
    [SerializeField] private AudioSource audioSource;

    private CapsuleCollider capsule;
    public Material GroundMaterial { get; private set; }
    public SurfaceCategory CurrentCategory { get; private set; }

    private void Awake()
    {
        capsule = GetComponent<CapsuleCollider>();
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void Update()
    {
        Vector3 origin = capsule.bounds.center;
        origin.y = capsule.bounds.min.y + 0.05f;

        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit,
                rayDistance, groundLayers, QueryTriggerInteraction.Ignore))
        {
            Renderer hitRenderer = hit.collider.GetComponent<Renderer>();
            GroundMaterial = hitRenderer != null ? hitRenderer.sharedMaterial : null;
            CurrentCategory = FindCategory(GroundMaterial);
            Debug.Log(CurrentCategory);
        }
        else
        {
            GroundMaterial = null;
            CurrentCategory = null;
        }
    }

    private SurfaceCategory FindCategory(Material material)
    {
        if (material == null)
        {
            return null;
        }

        for (int i = 0; i < surfaceCategories.Count; i++)
        {
            if (surfaceCategories[i] != null && surfaceCategories[i].Matches(material))
            {
                return surfaceCategories[i];
            }
        }

        return null;
    }

    public void PlayFootstepSound()
    {
        if (CurrentCategory == null || audioSource == null)
        {
            return;
        }

        AudioClip clip = CurrentCategory.GetRandomSound();
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}