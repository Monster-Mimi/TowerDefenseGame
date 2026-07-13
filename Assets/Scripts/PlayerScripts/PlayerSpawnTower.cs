using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSpawnTower : MonoBehaviour
{
    private List<GameObject> currentTowers;
    private GameObject Tower;
    private float[] placementCooldown = new float[5];
    private GameObject towerPreview;
    private bool isInPreview;
    private bool canPlace;
    private GameObject currentlySelectedTower;
    private int distanceToSpawn = 6;
    void Start()
    {
    currentTowers = PreGameStartData.instance.currentSelectedTowers;
    }
    void Update()
    {
        if(towerPreview != null)
        {
            Vector2 mouseScreenPoint = Mouse.current.position.ReadValue();
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(mouseScreenPoint.x, mouseScreenPoint.y, -Camera.main.transform.position.z));
            towerPreview.transform.position = mouseWorldPos;
            CheckIfValidPlacement();
            SpriteRenderer sr = towerPreview.GetComponent<SpriteRenderer>();
            sr.color = canPlace ? Color.green : Color.red;
        }
    }
    public void CreateTowerPreview(int towerToPreview)
    {
        if (isInPreview) return;
        if (towerToPreview >= 0 && towerToPreview < currentTowers.Count)
        {
            GameObject prefab = currentTowers[towerToPreview];
            towerPreview = Instantiate(prefab);
            TowerValues towerValuesScript = towerPreview.GetComponent<TowerValues>();
            towerValuesScript.isPreview = true;
            Rigidbody2D towerPreviewRb = towerPreview.GetComponent<Rigidbody2D>();
            towerPreviewRb.simulated = false;
            isInPreview = true;
            MonoBehaviour[] scripts = towerPreview.GetComponents<MonoBehaviour>();
            foreach (MonoBehaviour script in scripts)
            {
                script.enabled = false;
            }
            currentlySelectedTower = prefab;
        }
    }
    public void CheckIfValidPlacement()
    {
        Collider2D previewCollider = towerPreview.GetComponent<Collider2D>();
        Vector2 size = (Vector2)previewCollider.bounds.size + new Vector2(0.5f,0.5f);
        Collider2D[] hits = Physics2D.OverlapBoxAll(towerPreview.transform.position, size, 0f);
        foreach(Collider2D collider2D in hits)
        {
            if(collider2D == previewCollider) continue;
            if(collider2D.gameObject.CompareTag("EnemyAttack") || collider2D.gameObject.CompareTag("Attack")) {  continue; }
            canPlace = false;
            return;
        }

        float distance = Vector2.Distance(transform.position, towerPreview.transform.position);
        if(distance > distanceToSpawn)
        {
            canPlace = false;
            return;
        }
        canPlace = true;
    }
    public void PlayerCallTower()
    {
        if(currentlySelectedTower == null) { return; }
        TowerValues towerValuesScript = currentlySelectedTower.GetComponent<TowerValues>();
        if(towerValuesScript != null)
        {
            int moneyNeeded = towerValuesScript.placementCost;
            if (isInPreview && canPlace && CurrentGameData.instance.money >= moneyNeeded)
            {
                Instantiate(currentlySelectedTower, towerPreview.transform.position, currentlySelectedTower.transform.rotation);
                Destroy(towerPreview);
                towerPreview = null;
                isInPreview = false;
                canPlace = false;
                CurrentGameData.instance.money -= moneyNeeded;
            }
        }
    }
    public void CancelPlacement()
    {
        if (!isInPreview) return;
        Destroy(towerPreview);
        towerPreview = null;
        isInPreview = false;
        canPlace = false;
    }
}
