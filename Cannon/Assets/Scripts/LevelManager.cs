using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public int enemyCount;
    int currentCount;

    public void EnemyDestroyed()
    {
        currentCount = currentCount + 1;
        if (currentCount >= enemyCount)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
    public void Continue()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public void Play()
    {
        SceneManager.LoadScene("Level 1");
    }
    public void Controls()
    {
        SceneManager.LoadScene("Settings");
    }
}
