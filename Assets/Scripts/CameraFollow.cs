using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;         public Transform leftWall;   
    void LateUpdate()
    {
        Camera cam = GetComponent<Camera>();
        float halfWidth = cam.orthographicSize * cam.aspect;  // نصف عرض تصویر
        float minX = leftWall.position.x + halfWidth;


        float x = Mathf.Max(target.position.x, minX);
        transform.position = new Vector3(x, target.position.y, -10);
    }
}