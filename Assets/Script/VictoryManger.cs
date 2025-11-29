using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class VictoryManager : MonoBehaviour
{
    public Button playAgainButton;
    public Button mainMenuButton;

    void Start()
    {
        if (playAgainButton != null)
            playAgainButton.onClick.AddListener(PlayAgain);

        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(GoToMainMenu);
    }

    void PlayAgain()
    {
        SceneManager.LoadScene(1); 
    }

    void GoToMainMenu()
    {
        SceneManager.LoadScene(0); 
    }
}