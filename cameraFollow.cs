using UnityEngine;

public class cameraFollow : MonoBehaviour
{
    public Transform Player;
    public Vector3 offset;
    public float cameraSpeed = 10f;


    void LateUpdate()
    {
        Vector3 desiredPosition = Player.position + offset;
        Vector3 smoothPostion = Vector3.Lerp(transform.position, desiredPosition, cameraSpeed = Time.deltaTime);

        transform.position = smoothPostion;

        transform.LookAt(Player);

    }
}
