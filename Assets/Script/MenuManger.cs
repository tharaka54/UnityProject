using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public Button startButton;
    public Button instructionsButton;
    public Button quitButton;
    public GameObject instructionsPanel;
    public Button backButton;

    void Start()
    {
        // Hide instructions panel initially
        instructionsPanel.SetActive(false);

        // Set up button click events
        startButton.onClick.AddListener(StartGame);
        instructionsButton.onClick.AddListener(ShowInstructions);
        quitButton.onClick.AddListener(QuitGame);
        backButton.onClick.AddListener(HideInstructions);
    }

    void StartGame()
    {
        SceneManager.LoadScene(1); // Loads the game scene
    }

    void ShowInstructions()
    {
        instructionsPanel.SetActive(true);
    }

    void HideInstructions()
    {
        instructionsPanel.SetActive(false);
    }

    void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}