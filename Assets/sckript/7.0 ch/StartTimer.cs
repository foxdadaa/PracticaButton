using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class StartTimer : MonoBehaviour
{
    public Button StartButton;
    public float MaxTime = 1;
    private float time;
    private bool cheack = false;
    public Image timerImage;
    public Food eda;
    public Human human;
    
    public void StartGame()
    {
        if (Human.pause == true) return;
        //Debug.Log("Test::Start(); -- timerImage:" + timerImage);
        if (timerImage == null) timerImage = GetComponent<UnityEngine.UI.Image>();
        //Debug.Log("Test::Start(); -- timerImage:" + timerImage);
        if(cheack == true)
        {
            return;
        }
        else if(Human.food >= 5)
        {
            Human.food -= 5;
            time = MaxTime;
            cheack = true;
            timerImage.fillAmount = 1f;
            human.cheakfood();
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
            eda.foood();
            //Debug.Log(2);
            time = MaxTime;
            timerImage.fillAmount = 1f;
            //Debug.Log("Test::Update(); -- timerImage:" + timerImage);
        }


        // Debug.Log("Test::Update(); -- timerImage:" + timerImage);
        timerImage.fillAmount = time / MaxTime;
        //timerImage.fillAmount = MaxTime / time;
    }
    public void restartGame()
    {
        if (timerImage != null) timerImage.fillAmount = 1f;
        MaxTime = 1f;
        cheack = false;
        human.cheakfood();
    }
}