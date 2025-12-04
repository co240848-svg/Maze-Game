using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Menu : MonoBehaviour
{
    private void Start()
    {
        PlayerPrefs.DeleteAll();
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Maze 1");
        PlayerPrefs.SetInt("Maze", 1);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
