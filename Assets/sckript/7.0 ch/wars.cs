using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class wars : MonoBehaviour
{
    public Human human;
    int food;
    bool evilwarrior = false;
    int warriors;
    int DaysToWar = 7;
    private int[] war = {2, 4 , 6 , 10};
    int DaysLeft;
    public TMP_Text Days;
    public TMP_Text EnemyCounter;
    public TMP_Text CounterWar;
    int a = 0;
    private void Update()
    {
        warriors = Human.war;
        evilwarrior = Human.EnemyGo;
        if (evilwarrior == false)
        {
            return;
        }
        DaysLeft = Human.DaysLeft;
        EnemyCounter.text = war[a].ToString();
        Days.text = (DaysToWar - DaysLeft).ToString();
        //Debug.Log(Days.text.ToString());
        if(DaysToWar - DaysLeft == 0)
        {
            Human.DaysLeft = 0;
            if (warriors - war[a] < 0)
            {
                //окно проигрыша
                Time.timeScale = 0;
            }
            else
            {
                Human.war = Human.war - war[a];
                CounterWar.text = Human.war.ToString();
                DaysToWar = 5;
                // сверху сделать увеличение дней
                a = a + 1;
            }
        }
    }
}