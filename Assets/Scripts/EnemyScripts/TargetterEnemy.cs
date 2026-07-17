using Unity.VisualScripting;
using UnityEngine;

public class TargetterEnemy : ShooterEnemy
{
    [SerializeField] private GameObject targetBeamPrefab;
    LineRenderer lineRenderer;
    private GameObject targetBeam;
    protected override void Start()
    {
        base.Start();
        targetBeam = Instantiate(targetBeamPrefab);
        lineRenderer = targetBeam.GetComponent<LineRenderer>();
    }
    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if(currentTarget != null)
        {
            lineRenderer.positionCount = 0;
            float distance = Vector2.Distance(transform.position, currentTarget.transform.position);
            if(distance < stoppingDistance)
            {
                lineRenderer.positionCount = 2;
                lineRenderer.SetPosition(0, transform.position);
                lineRenderer.SetPosition(1, currentTarget.transform.position);
            }
        }
        else
        {
            lineRenderer.positionCount = 0;
        }
    }
    void OnDestroy()
    {
        if (!gameObject.scene.isLoaded) return;
        Destroy(targetBeam);
    }
}
