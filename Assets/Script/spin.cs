using UnityEngine;

public class spin : MonoBehaviour
{
    [SerializeField] private float tourque = 5;
    Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        rb.AddTorque(new Vector3(0, 0, -tourque));
    }
}
