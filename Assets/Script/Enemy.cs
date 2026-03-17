using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private int health = 50;
    [SerializeField] private GameObject DieVfx;
    [SerializeField] private Transform EnemyPos;
    public void TakeDamage(int damage)
    {
      health -= damage;
        Debug.Log($"{name}: took {damage} damage!");

        if( health < 0 )
        {
            var Emeny = Instantiate(DieVfx, EnemyPos.position, Quaternion.identity);
            Destroy(gameObject, 0.5f);
            Destroy(DieVfx, 0.5f);
            
        }
    }  
}
