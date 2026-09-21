using UnityEngine;
using UnityEngine.SceneManagement;
public class CameraFollowPlayer : MonoBehaviour
{
    public Transform playerTramsform;
    private float smoothSpeed = 5f;
    private Vector3 cameraOffset = new Vector3(0, 0, -10);
    void LateUpdate()
    {
        if(playerTramsform != null)
        {
            Vector3 targetPos = playerTramsform.transform.position + cameraOffset;
            Vector3 smoothedPos = Vector3.Lerp(transform.position, targetPos, smoothSpeed * Time.deltaTime);
            transform.position = smoothedPos;
        }
    }
}
