using UnityEngine;

public class BinaryChaosSpinner : MonoBehaviour
{
    public float torqueStrength = 5000f;   // one variable
    public float torqueInterval = 0.05f;

    Rigidbody rb;
    float timer;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody>();

        rb.angularDrag = 0f;
        rb.maxAngularVelocity = 10000f;
    }

    void FixedUpdate()
    {
        timer -= Time.fixedDeltaTime;

        if (timer <= 0f)
        {
            timer = torqueInterval;

            // pick +torqueStrength or -torqueStrength for each axis
            float x = Random.value < 0.5f ? torqueStrength : -torqueStrength;
            float y = Random.value < 0.5f ? torqueStrength : -torqueStrength;
            float z = Random.value < 0.5f ? torqueStrength : -torqueStrength;

            rb.AddTorque(new Vector3(x, y, z), ForceMode.VelocityChange);
        }
    }
}