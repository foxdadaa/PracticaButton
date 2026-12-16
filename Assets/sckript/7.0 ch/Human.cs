using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;
public class Human : MonoBehaviour
{
    public static int people = 0;
    public static int food = 10;
    public static int DaysLeft = 0;
    float time = 5f;
    public GameObject restart;
    int FoodCreat;
    public TMP_Text millet;
    public CreatWarrior warrior;
    public static int war;
    public TMP_Text DayTimer;
    public GameObject DayStart;
    public GameObject DayTime;
    public static bool cheak = false;
    public static bool pause = false;
    public static bool EnemyGo = false;
    private void Start()
    {
        DayTime.SetActive(false);
        millet.text = food.ToString();
    }
    public void cheakfood()
    {
        millet.text = food.ToString();
    }
    private void Update()
    {
        if(pause == false)
        {
            //Debug.Log(food);
            DayTimer.text = Mathf.CeilToInt(time).ToString();
            if (people == 0 && war == 0)
            {
                return;
            }
            else if (cheak == true)
            {
                DayTime.SetActive(true);
                DayStart.SetActive(false);
                cheak = false;
                EnemyGo = true;
            }
            FoodCreat = people * 2;
            time = time - Time.deltaTime;
            if (time <= 0) 
            {
                food = food + FoodCreat - war;
                if(food < 0)
                {
                    Time.timeScale = 0;
                    restart.SetActive(true);
                    pause = true;
                    //��������� ���� ���������
                    return;
                }
                millet.text = food.ToString();
                time = 5;
                DaysLeft = DaysLeft + 1;
            }
        }
    }
    public void ResetTimer()
    {
        time = 5f;
        millet.text = food.ToString();
        DayTimer.text = Mathf.CeilToInt(time).ToString();
    }
}
