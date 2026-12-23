using UnityEngine;
using UnityEngine.SceneManagement; // This is required to load or restart scenes!

public class GameManager : MonoBehaviour
{
    // This method needs to be 'public' so the UI button can click it
    public void RestartGame()
    {
        // This looks up the name of the scene you are currently in and reloads it fresh
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}