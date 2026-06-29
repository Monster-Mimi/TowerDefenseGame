using UnityEngine;

public class ChooseCoreType : MonoBehaviour
{
    void Start()
    {
        SupportCore supportCoreScript = GetComponent<SupportCore>();
        AttackCore attackCoreScript = GetComponent<AttackCore>();
        SummonCore summonCoreScript = GetComponent<SummonCore>();
        switch (PreGameStartData.instance.coreType)
        {
            case PreGameStartData.CoreType.Attack:
                attackCoreScript.enabled = true;
                break;
            case PreGameStartData.CoreType.Support:
                supportCoreScript.enabled = true;
                break;
            case PreGameStartData.CoreType.Summon:
                summonCoreScript.enabled = true;
                break;
        }
    }
}
