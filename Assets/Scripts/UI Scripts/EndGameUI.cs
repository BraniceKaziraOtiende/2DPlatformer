using UnityEngine;
using UnityEngine.SceneManagement;

public class EndGameUI : MonoBehaviour
{
    // Replay the main gameplay scene
    public void ReplayGame()
    {
        SceneManager.LoadScene("GameScene-ALU"); // your gameplay scene name
    }

    // Go back to the main menu instead of quitting
    public void ExitToMainMenu()
    {
        SceneManager.LoadScene("MainMenu"); // your main menu scene name
    }
}
