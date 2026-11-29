using UnityEngine;

public class BulletController : MonoBehaviour
{
    [Header("Bullet Settings")]
    [SerializeField] private float bulletLifeTime = 1f;   

    [Header("Audio Settings")]
    [SerializeField] private AudioClip explosiveSound;

    EnemyHealth enemyHealth;
    ExplosiveObject explosiveObject;
    AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnEnable()
    {   
        // Start the bullet lifetime countdown
        Invoke(nameof(Deactivate), bulletLifeTime);
    }

    /// <summary>
    /// Desactivates the bullet
    /// </summary>
    private void Deactivate()
    {   
        gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        //Deactivate the bullet when it collides with another object
        Deactivate();
        switch (other.tag)
        {
            case "Enemy":
                enemyHealth = other.GetComponent<EnemyHealth>();
                if(enemyHealth != null) enemyHealth.LoseHealth();
                break;
            case "Explosive":
                explosiveObject = other.GetComponent<ExplosiveObject>();
                if(explosiveObject != null){
                    audioSource.PlayOneShot(explosiveSound);
                    explosiveObject.Detonate();
                }
                break;
            default:
                break;
        }
    }
}
