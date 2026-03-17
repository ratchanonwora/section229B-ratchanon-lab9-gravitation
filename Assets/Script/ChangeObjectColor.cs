using UnityEngine;

public class ChangeObjectColor : MonoBehaviour
{
    private void OnCollisionEnter(Collision other)
    {
        GetComponent<Renderer>().material.color = Color.antiqueWhite;

        other.gameObject.GetComponent<Renderer>().material.color = Color.black;
    }

    private void OnTriggerEnter(Collider other)
    {
        GetComponent<Renderer>().material.color = Color.purple;

        other.gameObject.GetComponent<Renderer>().material.color = Color.brown;
    }

}
