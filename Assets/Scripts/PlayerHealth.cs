using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{   
    [Header("Health Settings")]
    [SerializeField] int lives = 3;

    [Header("Invulnerability Settings")]
    [SerializeField] private float invulnerableDuration = 1f;
    [SerializeField] private float blinkInterval = 0.1f;
    [SerializeField] private Color damageColor = new Color(1f, 0.25f, 0.25f);
    
    [Header("Death Settings")]
    [SerializeField] private ParticleSystem deadParticle;
    [SerializeField] private AudioClip deathAudioClip;

    Vector3 spawnPoint;
    PlayerShooting playerShooting;

    Renderer[] bodyRenderers;
    MaterialPropertyBlock tintBlock;

    AudioSource audioSource;

    int currentLives;
    bool isVulnerable = true;
    bool dead;
    float delay = 1f;
    
    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    static readonly int ColorId = Shader.PropertyToID("_Color");
    static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    public bool IsVulnerable{ 
        get  { return isVulnerable; } 
        set  { isVulnerable = value; } 
    }

    public int CurrentLives 
    {
        get { return currentLives; } 
        set { if(currentLives > lives) currentLives = lives; else currentLives = value; }
    }

    public int MaxLives 
    {
        get { return lives; } 
    }

    void Awake()
    {   
        audioSource = GetComponents<AudioSource>()[1];
        playerShooting = GetComponent<PlayerShooting>();

        dead = false;
        CurrentLives = MaxLives;
        tintBlock = new MaterialPropertyBlock();

        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
        List<Renderer> body = new List<Renderer>();
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] is MeshRenderer || renderers[i] is SkinnedMeshRenderer)
            {
                body.Add(renderers[i]);
            }
        }

        bodyRenderers = body.ToArray();
        spawnPoint = transform.position;
    }

    /// <summary>
    /// Initializes the player's spawn point.
    /// </summary>
    /// <param name="position"></param>
    public void InitializeSpawn(Vector3 position)
    {
        spawnPoint = position;
        transform.position = position;
    }

    /// <summary>
    /// Sets a new spawn point for the player, which will be used when the player respawns after death.
    /// </summary>
    /// <param name="newSpawnpoint"></param>
    public void SetSpawnPoint(Vector3 newSpawnpoint)
    {
        spawnPoint = newSpawnpoint;
    }

    /// <summary>
    ///  Reduces the player's health by the specified damage amount, 
    /// triggers invulnerability and visual feedback, 
    /// and handles player death if health reaches zero.
    /// </summary>
    /// <param name="damage"></param>
    public void LoseHealth(int damage = 1)
    {
        if(!isVulnerable || dead) return;

        CurrentLives -= damage;

        if(CurrentLives <= 0)
        {
            deadParticle.Play();
            if (deathAudioClip != null && audioSource != null)
            {
                audioSource.PlayOneShot(deathAudioClip);
            }
            else
            {
                Debug.LogError("Falta asignar DeathAudioClip o AudioSource");
            }
            Invoke(nameof(GameOver),delay);
            return;
        }
        if(isVulnerable) StartCoroutine(Invulnerable());
    }

    /// <summary>
    /// Handles the player's death sequence, resetting health and ammo, 
    /// and repositioning the player to the last spawn point.
    /// </summary>
    private void GameOver()
    {   
        playerShooting.CurrentAmmo = playerShooting.MaxAmmo;
        CurrentLives = MaxLives;
        transform.position = spawnPoint;
        dead = false;
        isVulnerable = true;

        ClearTint();
    }
    
    /// <summary>
    /// Restores the player's health to its maximum value.
    /// </summary>
    public void RecoverHealth()
    {
        CurrentLives = MaxLives;
    }

    /// <summary>
    /// Makes the player invulnerable for a specified duration.
    /// </summary>
    /// <returns></returns>
    IEnumerator Invulnerable()
    {
        float elapsed = 0f;
        bool showDamageColor = false;
        isVulnerable = false;
        while (elapsed < invulnerableDuration)
        {
            showDamageColor = !showDamageColor;
            if (showDamageColor)
            {
                SetTint(damageColor);
            }
            else
            {
                ClearTint();
            }

            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        ClearTint();

        isVulnerable = true;
    }

    void SetTint(Color color)
    {
        for (int i = 0; i < bodyRenderers.Length; i++)
        {
            bodyRenderers[i].GetPropertyBlock(tintBlock);
            tintBlock.SetColor(BaseColorId, color);
            tintBlock.SetColor(ColorId, color);
            tintBlock.SetColor(EmissionColorId, color);
            bodyRenderers[i].SetPropertyBlock(tintBlock);
        }
    }

    void ClearTint()
    {
        for (int i = 0; i < bodyRenderers.Length; i++)
        {
            bodyRenderers[i].SetPropertyBlock(null);
        }
    }

}
