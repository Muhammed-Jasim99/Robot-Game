using Unity.VisualScripting;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    
    public float lifetime = 5f;
    public ParticleSystem particleExplosion;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb.linearVelocity = transform.forward * ScoreManager.Instance.GetBulletSpeed();

        Destroy(gameObject,lifetime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        
       
        ContactPoint contact = collision.contacts[0];
        Quaternion rotation = Quaternion.LookRotation(contact.normal);
        ParticleSystem instance = Instantiate(particleExplosion,contact.point,rotation);

        if(collision.gameObject.CompareTag("Enemy"))
        {
            ScoreManager.Instance.updateScore();
            Destroy(collision.gameObject);
            var main = instance.main;
            main.startColor = Color.red;
        }


        
        float totalDuration = instance.main.duration + instance.main.startLifetime.constantMax;
        Destroy(instance.gameObject, totalDuration);
        Destroy(gameObject); 
        
    }
    
  
}
