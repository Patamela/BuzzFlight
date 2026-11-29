using UnityEngine;
using UnityEngine.SceneManagement;

public class Checkpoint : MonoBehaviour
{   
    [SerializeField] int id;
    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] PlayerShooting playerShooting;
    [SerializeField] ParticleSystem checkpointParticle;
    [SerializeField] AudioClip checkpointSound;

    private AudioSource audioSource;

    bool isActivated = false;

    public int IdCheckpoint {get { return id; }}

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnTriggerEnter(Collider other)
    {
        if(!other.CompareTag("Player")) return;

        // Check if the checkpoint has already been activated to prevent multiple activations
        if (!isActivated)
        {   
            // Play the checkpoint sound effect and save the checkpoint ID in PlayerPrefs
            audioSource.PlayOneShot(checkpointSound);
            PlayerPrefs.SetInt((SceneManager.GetActiveScene().name+"_UnlockedCheckpoint"), id);
            playerHealth.SetSpawnPoint(transform.position);

            // Reset the player's health and ammo to their maximum values, play the checkpoint particle effect, and mark the checkpoint as activated
            playerHealth.CurrentLives = playerHealth.MaxLives;
            playerShooting.CurrentAmmo = playerShooting.MaxAmmo;
            
            checkpointParticle.Play();
            isActivated = true;
        }
    }
}
