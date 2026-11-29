using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerSpawn : MonoBehaviour
{
    PlayerHealth playerHealth;

    void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
    }

    void Start()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        string key = "";

        // Determine the PlayerPrefs key for the current level's checkpoint based on the scene name
        switch (sceneName)
        {
            case "Level2":
                key = "Level2_UnlockedCheckpoint";
                break;

            case "Level3":
                key = "Level3_UnlockedCheckpoint";
                break;
        }

        if (key == "") return;

        if (PlayerPrefs.HasKey(key))
        {
            int checkpointID = PlayerPrefs.GetInt(key);

            // Find all checkpoints in the scene, including inactive ones, 
            // and set the player's spawn point to the position of the checkpoint with the matching ID
            Checkpoint[] checkpoints = FindObjectsByType<Checkpoint>(FindObjectsInactive.Exclude);

            foreach (Checkpoint checkpoint in checkpoints)
            {
                if (checkpoint.IdCheckpoint == checkpointID)
                {
                    playerHealth.InitializeSpawn(checkpoint.transform.position);
                    break;
                }
            }
        }
    }
}
