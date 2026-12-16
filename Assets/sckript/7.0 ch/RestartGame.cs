using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartGame : MonoBehaviour
{
    // public Button restart;
    public Human human;
    public wars Wars;
    public StartTimer st;
    public warrior war;
    public Food food;
    public GameObject Restart;

    public void restart()
    {
        Human.people = 0;
        Human.DaysLeft = 0; 
        Human.food = 10;
        Human.cheak = false;
        Human.EnemyGo = false;
        Human.war = 0;
        st.restartGame();
        war.RestartGame();
        Human.pause = false;
        Time.timeScale = 1;
        Food.a = 0;
        wars.b = 0;
        wars.DaysLeft = Human.DaysLeft; 
        Restart.SetActive(false);
        human.ResetTimer();
        Wars.Restart();
        Wars.DaysToWar = 7;
    }
}
