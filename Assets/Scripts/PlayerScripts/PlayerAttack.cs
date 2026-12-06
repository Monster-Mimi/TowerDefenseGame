using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private SwordAttack swordAttackScript;
    [SerializeField] private BulletAttack bulletAttackScript;
    [SerializeField] private BombAttack bombAttackScript;
    public int playerLevel = 1;
    public int l2cost = 800;
    public int l3cost = 1600;
    public int l4cost = 3200;
    public int upgradeCost
    {
        get
        {
            switch (playerLevel)
            {
                case 1:
                    return l2cost;
                case 2:
                    return l3cost;
                case 3:
                    return l4cost;
                default:
                    return 0;
            }
        }
    }
    public void ChooseAttack(string weapon)
    {
        switch(weapon)
        {
            case "Sword":
                swordAttackScript.PreformSwordAttack();
                break;
            case "Gun":
                bulletAttackScript.PreformGunAttack();
                break;
            case "Bombs":
                bombAttackScript.PreformBombAttack();
                break;
        }
    }

    public void UpgradeAttack()
    {
        if (upgradeCost > CurrentGameData.instance.money) return;
        CurrentGameData.instance.money -= upgradeCost;
        playerLevel++;
        switch (playerLevel)
        {
            case 2:
                CurrentGameData.instance.playerDamageMultiplier = 1.2f;
                break;
            case 3:
                CurrentGameData.instance.playerDamageMultiplier = 1.4f;
                break;
            case 4:
                CurrentGameData.instance.playerDamageMultiplier = 1.6f;
                break;
        }
    }
}

