using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public TextMeshProUGUI resourcesText;
    public TextMeshProUGUI waveText;
    public TextMeshProUGUI healthText;

    public TextMeshProUGUI normalTowerCostText;
    public TextMeshProUGUI laserTowerCostText;

    public Button menuButton;
    public Button minimizeButton;
    public Button closeButton;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        if (menuButton != null) menuButton.onClick.AddListener(OpenMenu);
        if (minimizeButton != null) minimizeButton.onClick.AddListener(MinimizeGame);
        if (closeButton != null) closeButton.onClick.AddListener(CloseGame);
    }

    void Update()
    {
        UpdateGameUI();
    }

    void UpdateGameUI()
    {
        if (resourcesText != null && GameManager.instance != null)
        {
            resourcesText.text = "Resources: " + GameManager.instance.playerResources;
        }

        if (waveText != null)
        {
            ZombieSpawner spawner = FindObjectOfType<ZombieSpawner>();
            if (spawner != null)
            {
                int displayWave = spawner.currentWaveIndex;
                if (spawner.currentWaveIndex < spawner.waves.Count)
                {
                    displayWave = spawner.currentWaveIndex + 1;
                }
                waveText.text = "Wave: " + displayWave + "/" + spawner.waves.Count;
            }
        }

        if (healthText != null)
        {
            VillageHealth village = FindObjectOfType<VillageHealth>();
            if (village != null)
            {
                healthText.text = "Village Gate: " + village.currentHealth + "/" + village.maxHealth;
            }
        }

        UpdateTowerCostColors();
    }
    void UpdateTowerCostColors()
    {
        if (GameManager.instance != null)
        {
            if (normalTowerCostText != null)
            {
                if (GameManager.instance.CanAffordTower("Normal"))
                {
                    normalTowerCostText.color = Color.green; 
                }
                else
                {
                    normalTowerCostText.color = Color.red; 
                }
            }

            if (laserTowerCostText != null)
            {
                if (GameManager.instance.CanAffordTower("Laser"))
                {
                    laserTowerCostText.color = Color.green; 
                }
                else
                {
                    laserTowerCostText.color = Color.red; 
                }
            }
        }
    }

    void OpenMenu()
    {
        SceneManager.LoadScene(0);
    }

    void MinimizeGame()
    {
        Debug.Log("Game minimized");
        Time.timeScale = Time.timeScale == 0 ? 1 : 0;
    }

    void CloseGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}