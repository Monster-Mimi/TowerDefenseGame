using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShowTowerData : MonoBehaviour
{
    private GameObject selectedTower;
    public TextMeshProUGUI towerDamage;
    public TextMeshProUGUI towerHP;
    public TextMeshProUGUI towerFireRate;
    public TextMeshProUGUI towerSightRadius;
    public TextMeshProUGUI towerName;

    public void FindTower()
    {
        Vector2 mousePos2d = Mouse.current.position.ReadValue();
        Vector2 realMousePos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos2d.x,mousePos2d.y,-Camera.main.transform.position.z));
        Collider2D collider = Physics2D.OverlapPoint(realMousePos);
        Debug.Log(collider);
        if (collider != null && collider.CompareTag("Tower"))
        {
            Debug.Log("Running");
            selectedTower = collider.gameObject;
            DisplayTowerData();
        }
    }
    private void DisplayTowerData()
    {
        BaseTower towerValues = selectedTower.GetComponent<BaseTower>();
        towerDamage.text = "Damage: " + towerValues.damage;
        towerFireRate.text = "Fire Rate: " + towerValues.baseFireRate;
        towerSightRadius.text = "Sight Radius: " + towerValues.sightRadius;
        towerName.text = towerValues.towerName;
        TowerValues towerHPScript = selectedTower.GetComponent<TowerValues>();
        towerHP.text = "Health: " + towerHPScript.finalHitPoints;
        towerDamage.gameObject.SetActive(true);
        towerFireRate.gameObject.SetActive(true);
        towerSightRadius.gameObject.SetActive(true);
        towerHP.gameObject.SetActive(true);
    }
}
