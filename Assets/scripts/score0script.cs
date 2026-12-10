using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class score0script : MonoBehaviour
{
    public int  score = 0;
    public Text scoretext;
    public GameObject gameovermenu;
    public bool isbirdalive = true;
    public birdscript stopscore;
    public AudioSource scoreaudio;
    public Text highscoretext;
    int highscore;
    public int s = 0;
    public float pipespeed; // Ajoutez ce champ public à la classe score0script pour corriger l'erreur CS1061

    private void Start()
    {
        highscore = PlayerPrefs.GetInt("HighScore", 0);
        if (highscoretext != null) { highscoretext.text = highscore.ToString(); }
      

    }


    public void addscore()
    {
        if (stopscore.isbirdalive)
        {

            score++;
            s++;
            scoretext.text = score.ToString();
            pipespeed += 0.1f; // Augmente la vitesse des tuyaux à chaque point

            scoreaudio.Play();

        }
    }


    public void restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void quit()
    {
        Application.Quit();
    }
    public void gameover()
    {
        gameovermenu.SetActive(true);
        if (score > highscore)
        {
            if (highscoretext != null)
            {
                highscore = score;
                PlayerPrefs.SetInt("HighScore", highscore);
               
            }
        }
    }
}