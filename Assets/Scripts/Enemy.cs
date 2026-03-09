using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 10f;
    [SerializeField] private int damage = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime * -1);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Destroy"))
        {
            
            Destroy(gameObject);
        }
        if (collision.gameObject.CompareTag("Player"))
        {
            ScoreManager.Instance.updatePlayerHealth(damage ,false);
            FindFirstObjectByType<CameraShake>().TriggerShake(0.3f, 0.2f);
            Destroy(gameObject);
        }

    }
}
