using System;
using System.Collections.Generic;
using UnityEngine;

public class FoostepsPlayer : MonoBehaviour
{
    //VARIABLES
    [Serializable] //Materials & Audio Sources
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

    // VALUES
    [SerializeField] private List<SurfaceCategory> surfaceCategories = new List<SurfaceCategory>();

    [SerializeField] private float rayDistance = 0.2f;
    [SerializeField] private float footstepInterval = 0.5f;
    [SerializeField] private LayerMask groundLayers = ~0;
    [SerializeField] private AudioSource audioSource;

    private CapsuleCollider capsule;
    private Vector3 previousPosition;
    private float footstepTimer;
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

    private void Start()
    {
        previousPosition = transform.position;
    }

    private void Update()
    {
        Vector3 movement = transform.position - previousPosition;
        previousPosition = transform.position;

        if (new Vector2(movement.x, movement.z).sqrMagnitude <= 0.0001f)
        {
            footstepTimer = 0f;
            return;
        }

        footstepTimer += Time.deltaTime;
        if (footstepTimer >= footstepInterval)
        {
            footstepTimer = 0f;
            CheckGroundAndPlayFootstep();
        }
    }

    private void CheckGroundAndPlayFootstep()
    {
        Vector3 origin = capsule.bounds.center;
        origin.y = capsule.bounds.min.y + 0.05f;

        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit,
                rayDistance, groundLayers, QueryTriggerInteraction.Ignore))
        {
            GroundMaterial = GetHitMaterial(hit);
            CurrentCategory = FindCategory(GroundMaterial);
            PlayFootstepSound();
        }
        else
        {
            GroundMaterial = null;
            CurrentCategory = null;
        }
    }

    private Material GetHitMaterial(RaycastHit hit)
    {
        if (hit.collider == null)
        {
            return null;
        }

        Renderer hitRenderer = hit.collider.GetComponent<Renderer>();
        if (hitRenderer == null)
        {
            hitRenderer = hit.collider.GetComponentInParent<Renderer>();
        }

        if (hitRenderer == null)
        {
            return null;
        }

        Material[] sharedMats = hitRenderer.sharedMaterials;
        if (sharedMats == null || sharedMats.Length == 0)
        {
            return null;
        }

        MeshCollider meshCollider = hit.collider as MeshCollider;
        MeshFilter meshFilter = hitRenderer.GetComponent<MeshFilter>();

        if (meshCollider == null || meshCollider.sharedMesh == null ||
            meshFilter == null || meshFilter.sharedMesh == null)
        {
            return sharedMats[0];
        }

        Mesh mesh = meshFilter.sharedMesh;
        int triangleIndex = hit.triangleIndex;
        if (triangleIndex < 0 || !mesh.isReadable)
        {
            return sharedMats[0];
        }

        int submeshIndex = GetSubmeshIndex(mesh, triangleIndex);
        if (submeshIndex >= 0 && submeshIndex < sharedMats.Length)
        {
            return sharedMats[submeshIndex];
        }

        return sharedMats[0];
    }

    private int GetSubmeshIndex(Mesh mesh, int triangleIndex)
    {
        int vertexStart = triangleIndex * 3;
        int submeshCount = mesh.subMeshCount;

        for (int i = 0; i < submeshCount; i++)
        {
            var descriptor = mesh.GetSubMesh(i);
            int start = descriptor.indexStart;
            int end = start + descriptor.indexCount;

            if (vertexStart >= start && vertexStart < end)
            {
                return i;
            }
        }

        return 0;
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