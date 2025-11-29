using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int playerResources = 100;

    public int normalTowerCost = 50;
    public int laserTowerCost = 100;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddResources(int amount)
    {
        playerResources += amount;
    }

    public bool BuildTower(string towerType)
    {
        int cost = towerType == "Normal" ? normalTowerCost : laserTowerCost;

        if (playerResources >= cost)
        {
            playerResources -= cost;
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool CanAffordTower(string towerType)
    {
        int cost = towerType == "Normal" ? normalTowerCost : laserTowerCost;
        return playerResources >= cost;
    }
}