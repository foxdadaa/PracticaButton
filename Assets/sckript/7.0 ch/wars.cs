using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class wars : MonoBehaviour
{
    public Human human;
    int food;
    bool evilwarrior = false;
    int warriors;
    public GameObject[] warrvar = {};
    public int DaysToWar = 7;
    private int[] war = {2, 4 , 6 , 8 , 10};
    public static int DaysLeft;
    public TMP_Text Days;
    public TMP_Text EnemyCounter;
    public TMP_Text CounterWar;
    public static int b = 0;
    public GameObject ResMenu;
    public GameObject WinMenu;
    private void Start()
    {
        for (int i = 0; i < 14; i++)
        {
            warrvar[i].SetActive(false);
        }
    }
    private void Update()
    {

        warriors = Human.war;
        evilwarrior = Human.EnemyGo;
        if (evilwarrior == false)
        {
            return;
        }
          for (int i = 0; i < war[b]; i++)
        {
            warrvar[i].SetActive(true);
        }
        DaysLeft = Human.DaysLeft;
        EnemyCounter.text = war[b].ToString();
        Days.text = (DaysToWar - DaysLeft).ToString();
        //Debug.Log(Days.text.ToString());
        if(DaysToWar - DaysLeft == 0)
        {
            Human.DaysLeft = 0;
            if (warriors - war[b] < 0)
            {
                ResMenu.SetActive(true);
                Human.pause = true;
                Time.timeScale = 0;
            }
            else
            {
                Human.war = Human.war - war[b];
                CounterWar.text = Human.war.ToString();
                DaysToWar = 5 + b;
                // сверху сделать увеличение дней
                b = b + 1;
                if(b == 6)
                {
                    WinMenu.SetActive(true);
                    Human.pause = true;
                    Time.timeScale = 0;
                }
            }
        }
    }
    public void Restart()
    {
        Days.text = (DaysToWar - DaysLeft).ToString();
    }

}