using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] private EnemyData enemyData;

    EnemyHealth enemyHealth;

    void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
    }

    /// <summary>
    /// Initializes the enemy's health based on the data provided in the EnemyData scriptable object.
    /// </summary>
    public void Initialize()
    {
        Debug.Log($"Enemy: {enemyData.enemyName} | Health from Data: {enemyData.Health}");
        enemyHealth.InitializeHealth(enemyData.Health);
    }

    /// <summary>
    /// Reduces the enemy's health by the specified damage amount.
    /// </summary>
    /// <param name="damage"></param>
    public void TakeDamage(int damage = 1)
    {
        enemyHealth.LoseHealth(damage);
    }

    /// <summary>
    /// Returns the damage value of the enemy as defined in the EnemyData scriptable object.
    /// </summary>
    /// <returns></returns>
    public int GetDamage()
    {
        return enemyData.Damage;
    }

}
