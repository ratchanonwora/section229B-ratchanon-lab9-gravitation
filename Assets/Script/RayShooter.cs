using UnityEngine;
using UnityEngine.InputSystem;

public class RayShooter : MonoBehaviour
{
    [SerializeField] private Transform shootPos;
    [SerializeField] private float raylength = 20f;
    [SerializeField] private GameObject shootVFX;
    [SerializeField] private GameObject hitVFX;
    [SerializeField] private int damage = 10;

    void Update()
    {
        ShootRay();
    }

   
    void ShootRay()
    {
        // เอาไว้เก็บ ray กระทบวัตถุ
        RaycastHit hit;

        //ยิง ray เป็น visual เท่านั้น
        Debug.DrawRay(shootPos.position, transform.forward * raylength, Color.aliceBlue);

        //ยิง ray (ล่องหน)
        if (Physics.Raycast(shootPos.position, transform.forward, out hit, raylength)) ;
        {
            Debug.DrawRay(shootPos.position, transform.forward * hit.distance, Color.crimson);

            Debug.Log($"Ray hit: {hit.collider.name}");

            if (Mouse.current.rightButton.wasPressedThisFrame)
            {

                var shootVfx = Instantiate(shootVFX, shootPos.position, Quaternion.identity);


                var hitVfx = Instantiate(hitVFX, hit.point, Quaternion.identity); 
                

                Destroy(shootVfx, 1.5f);
                Destroy(hitVfx, 1.5f);

                if (hit.collider.CompareTag("Enemy"))
                {
                    Enemy enemy = hit.collider.GetComponent<Enemy>();
                    if (enemy != null)
                    {
                        enemy.TakeDamage(damage);
                    }
                }

                if(hit.collider.CompareTag("Obstacle"))
                {
                    var rb = hit.collider.GetComponent<Rigidbody>();
                    if(rb != null)
                    {
                        rb.AddTorque(0, 500, 0);
                    }
                }
            }
        }
    }
}
    