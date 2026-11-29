using System.Collections;
using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
    [SerializeField] private PowerUpScriptableObject powerUpData;
    [SerializeField] private ParticleSystem powerUpEffect;
    [SerializeField] private AudioClip powerUpAudioClip;

    AudioSource audioSource;
    CollisionManager collisionManager;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        collisionManager = FindAnyObjectByType<CollisionManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        collisionManager.ApplyPowerUp(powerUpData);
        audioSource.PlayOneShot(powerUpAudioClip);
        StartCoroutine(PowerUpParticle());
    }

    IEnumerator PowerUpParticle()
    {
        powerUpEffect.Play();
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }
}
