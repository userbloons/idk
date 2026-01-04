using UnityEngine;

public class FollowAbove : MonoBehaviour
{
    public Transform target;

    // This is the variable you can change in the Inspector
    public float cameraHeight = 5f;

    void LateUpdate()
    {
        // World-space offset using your variable
        transform.position = target.position + new Vector3(0, cameraHeight, 0);
    }
}