using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ShowTowerData : MonoBehaviour
{
    private GameObject selectedTower;
    public TextMeshProUGUI towerDamage;
    public TextMeshProUGUI towerHP;
    public TextMeshProUGUI towerFireRate;
    public TextMeshProUGUI towerSightRadius;
    public TextMeshProUGUI towerName;
    public Button closeUIButton;
    public Image backDrop;
    public Button upgradeButton;

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            FindTower();
        }
    }
    public void FindTower()
    {
        Vector2 mousePos2d = Mouse.current.position.ReadValue();
        Vector2 realMousePos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos2d.x,mousePos2d.y,-Camera.main.transform.position.z));
        Collider2D collider = Physics2D.OverlapPoint(realMousePos);
        if (collider != null && collider.CompareTag("Tower"))
        {
            selectedTower = collider.gameObject;
            DisplayTowerData();
        }
        else if(collider != null && collider.CompareTag("Enemy"))
        {
            selectedTower = collider.gameObject;
            DisplayEnemyData();
        }
        else if (collider != null && collider.CompareTag("Player"))
        {
            selectedTower = collider.gameObject;
            DisplayPlayerData();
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
        closeUIButton.gameObject.SetActive(true);
        towerName.gameObject.SetActive(true);
        backDrop.gameObject.SetActive(true);
        upgradeButton.gameObject.SetActive(true);
}
private void DisplayEnemyData()
    {
        EnemyValues enemyValues = selectedTower.GetComponent<EnemyValues>();
        towerDamage.text = "Damage: " + enemyValues.enemyDamage;
        towerFireRate.text = "Fire Rate: " + enemyValues.fireRate;
        towerSightRadius.text = "Sight Radius: " + enemyValues.stopDistince;
        towerName.text = enemyValues.enemyName;
        towerHP.text = "Health: " + enemyValues.finalHitPoints;
        towerDamage.gameObject.SetActive(true);
        towerFireRate.gameObject.SetActive(true);
        towerSightRadius.gameObject.SetActive(true);
        towerHP.gameObject.SetActive(true);
        closeUIButton.gameObject.SetActive(true);
        towerName.gameObject.SetActive(true);
        backDrop.gameObject.SetActive(true);
    }
private void DisplayPlayerData()
    {
        int damage = 0;
        float fireRate = 0;
        switch (PreGameStartData.instance.currentWeapon)
        {
            case "Sword":
                SwordAttack swordAttackScript = selectedTower.GetComponent<SwordAttack>();
                damage = swordAttackScript.damage;
                fireRate = swordAttackScript.attackSpeed;
                break;
            case "Gun":
                BulletAttack bulletAttackScript = selectedTower.GetComponent<BulletAttack>();
                damage = bulletAttackScript.damage;
                fireRate = bulletAttackScript.attackSpeed;
                break;
            case "Bombs":
                BombAttack bombAttackScript = selectedTower.GetComponent<BombAttack>();
                damage = bombAttackScript.damage * 3;
                fireRate = bombAttackScript.attackSpeed;
                break;
        }
        towerDamage.text = "Damage: " + damage * CurrentGameData.instance.playerDamageMultiplier;
        towerFireRate.text = "Fire Rate: " + fireRate;
        towerSightRadius.text = "Sight Radius: None";
        towerHP.text = "Health: " + CurrentGameData.instance.playerHealth;
        towerName.text = "Player";
        towerDamage.gameObject.SetActive(true);
        towerFireRate.gameObject.SetActive(true);
        towerSightRadius.gameObject.SetActive(true);
        towerHP.gameObject.SetActive(true);
        closeUIButton.gameObject.SetActive(true);
        towerName.gameObject.SetActive(true);
        backDrop.gameObject.SetActive(true);
        upgradeButton.gameObject.SetActive(true);
    }
    public void UpgradeTower()
    {
        if (selectedTower.CompareTag("Tower"))
        {
            IUpgradeable Upgrade = selectedTower.GetComponent<IUpgradeable>();
            if (Upgrade == null) return;
            Debug.Log("running");
            Upgrade.Upgrade();
            DisplayTowerData();
        }
        else if (selectedTower.CompareTag("Player"))
        {
            PlayerAttack playerAttackScript = selectedTower.GetComponent<PlayerAttack>();
            playerAttackScript.UpgradeAttack();
            DisplayPlayerData();
        }
    }
}
