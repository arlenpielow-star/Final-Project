using UnityEngine;
using UnityEngine.UIElements;

public class BulletDamage : MonoBehaviour
{

    public int damage = 10;

    private void OnCollisionEnter(Collision collision)
    {
        
        if (collision.gameObject.TryGetComponent(out EnemyHealth target))
        {

            target.TakeDamage(damage);

        }

        Destroy(gameObject);

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        Destroy(gameObject, 3f);

    }



    // Update is called once per frame
    void Update()
    {
        


    }

}
