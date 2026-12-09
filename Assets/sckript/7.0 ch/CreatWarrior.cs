using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEngine;

public class CreatWarrior : MonoBehaviour
{
    public TMP_Text Warrior;
    int warrior = 0;
    int war;

    private void Start()
    {
        Warrior.text = warrior.ToString();
    }
    private void Update()
    {
        war = warrior;
        Human.war = war;
    }
    public void creatwar()
    {
        Warrior.text = (++warrior).ToString();
        war = warrior;
        Human.war = war;
    }
}
