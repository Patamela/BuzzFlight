using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    [SerializeField] private float reloadDelay = 1f; // Delay before reloading the scene

    private const string KEY_UNLOCKED_LEVEL = "UnlockedLevel";

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Invoke(nameof(NextLevel), reloadDelay); // Load the next level after the specified delay
        }
    }

    /// <summary>
    /// Loads the next level and updates the unlocked level in PlayerPrefs. 
    /// It also clears any checkpoint data for the current level.
    /// </summary>
    void NextLevel()
    {   
        ClearCheckpointData(); // Clear checkpoint data when finishing the level
        
        int unlockedLevel = PlayerPrefs.GetInt(KEY_UNLOCKED_LEVEL, 1);
        
        if(unlockedLevel > 2) unlockedLevel = 2;

        PlayerPrefs.SetInt(KEY_UNLOCKED_LEVEL, unlockedLevel + 1); 
    
        PlayerPrefs.Save(); // Save the updated unlocked level to PlayerPrefs


        Debug.Log("Unlocked level: "+PlayerPrefs.GetInt(KEY_UNLOCKED_LEVEL));
        
        SceneManager.LoadScene("SelectionLevel");
        
    }

    /// <summary>
    /// Clears the checkpoint data for the current level from PlayerPrefs. 
    /// This is called when the player finishes a level to ensure that 
    /// they start fresh in the next level.
    /// </summary>
    private void ClearCheckpointData()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        string key = "";

        switch (sceneName)
        {
            case "Level2":
                key = "Level2_UnlockedCheckpoint";
                break;

            case "Level3":
                key = "Level3_UnlockedCheckpoint";
                break;
        }

        if (key != "")
        {
            PlayerPrefs.DeleteKey(key); // Clear the checkpoint data for the current level
            PlayerPrefs.Save(); // Save the changes to PlayerPrefs
        }
    }

}
