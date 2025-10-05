using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public GameObject trash;

    public Material trashNormalMaterial;
    public Material trashGlowMaterial;
    
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    
    private int currentScore = 0;
    private float currentTime = 300;

    private void Awake()
    {
        instance = this;
        currentScore = PlayerPrefs.GetInt("trashPickedUp", 0);
        currentTime = PlayerPrefs.GetFloat("Time", 0);
        UpdateScore(0);
    }

    public void UpdateScore(int increment)
    {
        currentScore += increment;
        scoreText.text = "Points Scored: " + currentScore.ToString();
    }

    private void Update()
    {
        currentTime += Time.deltaTime;
        
        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);
        
        timerText.text = $"{minutes:00}:{seconds:00}";

    }

    public void NextMap()
    {
        PlayerPrefs.SetInt("trashPickedUp", currentScore);
        PlayerPrefs.SetFloat("Time", currentTime);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
