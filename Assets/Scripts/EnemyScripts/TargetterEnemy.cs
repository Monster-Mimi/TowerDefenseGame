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
        lineRenderer.positionCount = 2;
    }
    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if(currentTarget != null)
        {
            float distance = Vector2.Distance(transform.position, currentTarget.transform.position);
            if(distance < stoppingDistance)
            {
                lineRenderer.SetPosition(0, transform.position);
                lineRenderer.SetPosition(1, currentTarget.transform.position);
            }
           
        }
    }
    void OnDestroy()
    {
        Destroy(targetBeam);
    }
}
