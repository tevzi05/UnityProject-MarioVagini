using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int health;
    public float speed;

    public void TakeDamage(int damage)
    {
        health -= damage;
    }


    void Update()
    {
        if(health <= 0)
        {
            Destroy(gameObject);
        }
        transform.Translate(Vector2.left * speed * Time.deltaTime);
    }
}
