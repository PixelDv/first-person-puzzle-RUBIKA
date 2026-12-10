using UnityEngine;
using UnityEngine.Rendering; // Indispensable pour accéder au composant Volume

public class VolumeTrigger : MonoBehaviour
{
    [Header("Références")]
    [Tooltip("Glissez ici votre Global Volume")]
    public Volume targetVolume;

    [Header("Paramètres de transition")]
    [Tooltip("Vitesse d'apparition et de disparition de l'effet")]
    public float transitionSpeed = 3f;

    private float targetWeight = 0f;

    void Start()
    {
        // Sécurité : s'assurer que le volume commence bien à 0
        if (targetVolume != null)
        {
            targetVolume.weight = 0f;
        }
    }

    void Update()
    {
        // Transition fluide (Lerp) vers le poids cible
        if (targetVolume != null)
        {
            targetVolume.weight = Mathf.Lerp(targetVolume.weight, targetWeight, Time.deltaTime * transitionSpeed);
        }
    }

    // Quand le joueur entre dans le Box Collider
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            targetWeight = 1f; // Active le volume à 100%
        }
    }

    // Quand le joueur sort du Box Collider
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            targetWeight = 0f; // Désactive le volume
        }
    }
}