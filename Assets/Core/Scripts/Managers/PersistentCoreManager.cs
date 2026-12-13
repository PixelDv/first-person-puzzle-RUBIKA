using UnityEngine;
using UnityEngine.SceneManagement;
using StarterAssets;

public class PersistentCoreManager : MonoBehaviour
{
    private const string CORE_PREFAB_PATH = "[CORE]";

    // Noms exacts des scènes où le [CORE] ne doit PAS être chargé
    private static readonly string[] EXCLUDED_SCENES = { "Menu", "MainMenu" };

    public static PersistentCoreManager Instance { get; private set; }

    [Header("Références Joueur & Caméra")]
    [SerializeField] private GameObject playerGameObject;
    public Camera mainCamera;
    [SerializeField] private FirstPersonController playerController;
    [SerializeField] private PlayerInteractor playerInteractor;

    [Header("Systèmes Core")]
    [SerializeField] private CountdownTimer countdownTimer;

    public GameObject PlayerGameObject => playerGameObject;
    public Transform PlayerTransform => playerGameObject != null ? playerGameObject.transform : null;
    public Camera MainCamera => mainCamera;
    public FirstPersonController PlayerController => playerController;
    public PlayerInteractor PlayerInteractor => playerInteractor;
    
    public CountdownTimer CountdownTimer
    {
        get
        {
            if (countdownTimer == null)
            {
                countdownTimer = GetComponentInChildren<CountdownTimer>();
            }
            return countdownTimer;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void RegisterSceneHook()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (IsSceneExcluded(scene.name))
        {
            if (Instance != null)
            {
                Destroy(Instance.gameObject);
                Instance = null;
            }
            return;
        }

        AutoInitializeCore();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoInitializeCore()
    {
        if (IsSceneExcluded(SceneManager.GetActiveScene().name)) return;

        if (Instance != null) return;

        PersistentCoreManager existingInScene = FindFirstObjectByType<PersistentCoreManager>();
        if (existingInScene != null) return;

        GameObject corePrefab = Resources.Load<GameObject>(CORE_PREFAB_PATH);

        if (corePrefab != null)
        {
            GameObject coreInstance = Instantiate(corePrefab);
            coreInstance.name = "[CORE]";
            DontDestroyOnLoad(coreInstance);
        }
        else
        {
            Debug.LogError($"[CORE] ERREUR : Aucun Prefab trouvé dans 'Resources/{CORE_PREFAB_PATH}.prefab'");
        }
    }

    private static bool IsSceneExcluded(string sceneName)
    {
        foreach (string excluded in EXCLUDED_SCENES)
        {
            if (sceneName == excluded) return true;
        }
        return false;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}