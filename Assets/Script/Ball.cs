using Unity.VisualScripting;
using UnityEngine;

public class Ball : MonoBehaviour
{
    [SerializeField] private float force = 5;
    Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        rb.AddForce(new Vector3(0,0,-force));

    }

    private void OnCollisionEnter(Collision other)
    {
       other.gameObject.GetComponent<Rigidbody>().AddTorque(100,0,0);
    }
}
