using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Settings : MonoBehaviour
{

    public bool isEndScreen;
    
    public TextMeshProUGUI description;

    private void Start()
    {
        if (!isEndScreen) return;
        float time = PlayerPrefs.GetFloat("Time", 0);
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        description.text = $"You cleaned up {PlayerPrefs.GetInt("trashPickedUp", 0)} pieces of trash in {minutes:00}:{seconds:00}!";
    }

    public void UpdateSens(float v)
    {
        PlayerPrefs.SetFloat("Sensitivity", v);
    }

    public void UpdateVolume(float v)
    {
        PlayerPrefs.SetFloat("Volume", v);
    }

    public void StartGame()
    {
        PlayerPrefs.SetInt("trashPickedUp", 0);
        PlayerPrefs.SetFloat("Time", 0);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
