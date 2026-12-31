using UnityEngine;

public class DuckFloat : MonoBehaviour
{
    public float floatForce = 15f; // Upward push strength
    public float waterDrag = 3f;   // Slows down bouncing in water

    private Rigidbody rb;
    private float defaultDrag;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        defaultDrag = rb.linearDamping; // Use rb.drag if on Unity 2022 or older
    }

    void OnTriggerStay(Collider other)
    {
        // Push the duck upward while inside the Water trigger
        if (other.gameObject.name == "Water")
        {
            rb.AddForce(Vector3.up * floatForce, ForceMode.Acceleration);
            rb.linearDamping = waterDrag;
        }
    }

    void OnTriggerExit(Collider other)
    {
        // Reset drag when the duck leaves the water
        if (other.gameObject.name == "Water")
        {
            rb.linearDamping = defaultDrag;
        }
    }
}
