//this script determines the camer'a position by following the player (on laptop)

using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public Transform player;
    public Vector3 offset = new Vector3(0f, 5f, -7f);
    public float smoothSpeed = 5f;
    public float downwardAngle = 20f;

    void LateUpdate()
    {
        if (player == null) return;

        Vector3 targetPosition = player.position + offset;
        transform.position = Vector3.Lerp(transform.position,
            targetPosition,smoothSpeed * Time.deltaTime);

        transform.rotation = Quaternion.Euler(downwardAngle, 0f, 0f);
    }
}