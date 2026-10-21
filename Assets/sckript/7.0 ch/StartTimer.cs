using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class StartTimer : MonoBehaviour
{
    public Button StartButton;
    public float MaxTime = 1;
    private float time;
    private bool cheack = false;
    public Image timerImage;
    public void StartGame()
    {
        Debug.Log("Test::Start(); -- timerImage:" + timerImage);
        if (timerImage == null) timerImage = GetComponent<UnityEngine.UI.Image>();
        Debug.Log("Test::Start(); -- timerImage:" + timerImage);
        if(cheack == true)
        {
            return;
        }
        else
        {
            time = MaxTime;
            cheack = true;
        }
    }

    void Update()
    {
        if(cheack == false) return;
        time -= Time.deltaTime;

        if (time <= 0) {
            cheack = false;
            time = MaxTime;
            Debug.Log("Test::Update(); -- timerImage:" + timerImage);
        }

        // Debug.Log("Test::Update(); -- timerImage:" + timerImage);
        timerImage.fillAmount = time / MaxTime;
        //timerImage.fillAmount = MaxTime / time;
    }
}