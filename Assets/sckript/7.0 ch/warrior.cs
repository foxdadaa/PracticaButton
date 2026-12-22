using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class warrior : MonoBehaviour
{
    public Button StartButton;
    public float MaxTime = 1;
    private float time;
    private bool cheack = false;
    public Image timerImage;
    public Food eda;
    public Human human;
    public warrior warr;
    public CreatWarrior cwarr;
    public void StartGame()
    {
        if (Human.pause == true) return;
        //Debug.Log("Test::Start(); -- timerImage:" + timerImage);
        if (timerImage == null) timerImage = GetComponent<UnityEngine.UI.Image>();
        //Debug.Log("Test::Start(); -- timerImage:" + timerImage);
        if (cheack == true)
        {
            return;
        }
        else if (Human.food >= 7)
        {
            Human.food -= 7;
            time = MaxTime;
            cheack = true;
            human.cheakfood();
            timerImage.fillAmount = 1f;
        }
        else
        {
            return;
        }
    }
    void Update()
    {
        if (Human.pause == true) return;
        if (cheack == false) return;
        time -= Time.deltaTime;

        if (time <= 0)
        {
            Human.cheak = true;
            cheack = false;
            time = MaxTime;
            cwarr.creatwar();
            timerImage.fillAmount = 1f;
        }
        timerImage.fillAmount = time / MaxTime;
    }
    public void RestartGame()
    {
        if (timerImage != null) timerImage.fillAmount = 0f;
        MaxTime = 1f;
        cheack = false;
        human.cheakfood();
    }
}
