using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public GameObject player;
    public float speed = 3.0f;
    public float bounceForce = 15.0f;
    public float detectionRange = 10.0f;
    
    private Rigidbody enemyRb;
    private Rigidbody playerRb;

    // Start is called before the first frame update
    void Start()
    {
        enemyRb = GetComponent<Rigidbody>();
        
        // Find the player if not assigned
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }
        
        if (player != null)
        {
            playerRb = player.GetComponent<Rigidbody>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (player != null)
        {
            // Calculate distance to player
            float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
            
            // Only chase if player is within detection range
            if (distanceToPlayer <= detectionRange)
            {
                ChasePlayer();
            }
        }
    }

    void ChasePlayer()
    {
        // Calculate direction to player
        Vector3 lookDirection = (player.transform.position - transform.position).normalized;
        
        // Move towards the player
        enemyRb.AddForce(lookDirection * speed * Time.deltaTime, ForceMode.VelocityChange);
        
        // Make enemy look at player
        if (lookDirection != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(lookDirection);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Check if the enemy collided with the player
        if (collision.gameObject.CompareTag("Player"))
        {
            // Get the direction to bounce the player away
            Vector3 bounceDirection = (collision.transform.position - transform.position).normalized;
            
            // Apply bounce force to the player
            Rigidbody playerRigidbody = collision.gameObject.GetComponent<Rigidbody>();
            if (playerRigidbody != null)
            {
                playerRigidbody.AddForce(bounceDirection * bounceForce, ForceMode.Impulse);
            }
        }
    }
}
