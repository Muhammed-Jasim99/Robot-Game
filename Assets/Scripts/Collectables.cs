using UnityEngine;

public class Collectables : MonoBehaviour
{
    [SerializeField]float speed = 10f;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (gameObject.CompareTag("Health"))
            {
                ScoreManager.Instance.updatePlayerHealth(0, true);
            }
            if (gameObject.CompareTag("Speed"))
            {
                ScoreManager.Instance.updateSpeed();
            }
            if (gameObject.CompareTag("Reload"))
            {
                ScoreManager.Instance.updateBulletSpeed();
            }
            Destroy(gameObject);
        }
    }
    public void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime * -1);
    }

}
