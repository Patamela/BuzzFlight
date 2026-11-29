using System;
using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    
    [SerializeField] private ParticleSystem enemyParticles;
    [SerializeField] private AudioClip deathSound;

    private AudioSource audioSource;

    int maxHealth;
    int currentHealth;
    bool isDied = false;

    public bool IsDied { get { return isDied; } }

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    /// <summary>
    /// Initializes the enemy's health with the specified value. 
    /// This method sets both the maximum and current health to the provided value.
    /// </summary>
    /// <param name="health"></param>
    public void InitializeHealth(int health)
    {
        maxHealth = health;
        currentHealth = maxHealth;
    }

    /// <summary>
    /// Reduces the enemy's health by the specified damage amount.
    /// </summary>
    /// <param name="damage"></param>
    public void LoseHealth(int damage = 1)
    {   
        if(isDied) return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {   
            StartCoroutine(Die());
        }
    }

    /// <summary>
    /// Resets the enemy's health to its maximum value and re-enables the collider.
    /// </summary>
    public void ResetHealth()
    {  
        currentHealth = maxHealth;
        isDied = false;

        GetComponent<Collider>().enabled = true;
    }

    /// <summary>
    /// Handles the enemy's death sequence, 
    /// including playing death particles and sound, 
    /// disabling the collider, and deactivating the enemy GameObject after a delay.
    /// </summary>
    /// <returns></returns>
    private IEnumerator Die()
    {
        
        isDied = true;

        GetComponent<Enemy>().StopEnemy();

        GetComponent<Collider>().enabled = false;

        enemyParticles.transform.SetParent(null);

        enemyParticles.Play();

        audioSource.PlayOneShot(deathSound);

        yield return new WaitForSeconds(
            Mathf.Max(enemyParticles.main.duration, deathSound.length)
        );

        gameObject.SetActive(false);
    }   
}
