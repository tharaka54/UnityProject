using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DefeatManager : MonoBehaviour
{
    public Button tryAgainButton;
    public Button mainMenuButton;

    void Start()
    {
        if (tryAgainButton != null)
            tryAgainButton.onClick.AddListener(TryAgain);

        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(GoToMainMenu);
    }

    void TryAgain()
    {
        SceneManager.LoadScene(1); 
    }

    void GoToMainMenu()
    {
        SceneManager.LoadScene(0);
    }
}