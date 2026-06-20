using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private SwordAttack swordAttackScript;
    [SerializeField] private BulletAttack bulletAttackScript;
    [SerializeField] private BombAttack bombAttackScript;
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
}

