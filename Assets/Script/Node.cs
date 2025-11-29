using UnityEngine;

public class Node : MonoBehaviour
{
    public bool isOccupied = false;
    public GameObject currentTower;
    public GameObject towerPrefab; // normal tower
    public GameObject laserTowerPrefab; // laser tower

    void OnMouseDown()
    {
        if (Input.GetMouseButtonDown(0) && !isOccupied && GameManager.instance.CanAffordTower("Normal"))// left click build normal tower
        {
            if (GameManager.instance.BuildTower("Normal"))
            {
                BuildTower();
            }
        }
    }

    void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(1) && !isOccupied && GameManager.instance.CanAffordTower("Laser"))// right click - build laser tower
        {
            if (GameManager.instance.BuildTower("Laser"))
            {
                BuildLaserTower();
            }
        }
    }

    void BuildTower()
    {
        Vector3 towerPosition = new Vector3(transform.position.x, 0f, transform.position.z);
        currentTower = Instantiate(towerPrefab, towerPosition, Quaternion.identity);
        isOccupied = true;
    }

    void BuildLaserTower()
    {
        Vector3 towerPosition = new Vector3(transform.position.x, 0f, transform.position.z);
        currentTower = Instantiate(laserTowerPrefab, towerPosition, Quaternion.identity);
        isOccupied = true;
    }
}