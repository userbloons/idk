using UnityEngine;

public class PlayerChaos : MonoBehaviour
{
    public float chaosStrength = 2f;

    void Update()
    {
        Vector3 randomTilt = new Vector3(
            Random.Range(-chaosStrength, chaosStrength),
            0,
            Random.Range(-chaosStrength, chaosStrength)
        );

        transform.Rotate(randomTilt * Time.deltaTime);
    }
}