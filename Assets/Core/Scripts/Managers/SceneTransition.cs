using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            int nextScene = SceneManager.GetActiveScene().buildIndex + 1;

            if (nextScene < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextScene);
            }
        }
    }

    public void NextScene()
    {
        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextScene < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextScene);
        }
    }
    
    public void LoadScene(int sceneIndex)
    {
        if (0 <= sceneIndex && sceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            Debug.Log("Chargement de la scène: " + SceneManager.GetSceneByBuildIndex(sceneIndex));
            SceneManager.LoadScene(sceneIndex);
        }
    }
    
    public void QuitGame() {
        Debug.Log("Quitte le jeu");
        Application.Quit();
    }
}