using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Gameover : MonoBehaviour
{
    public void GameMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public void GameRetry()
    {
        SceneManager.LoadScene($"Maze {PlayerPrefs.GetInt("Maze")}");
    }
}
