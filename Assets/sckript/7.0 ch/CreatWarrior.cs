using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEngine;

public class CreatWarrior : MonoBehaviour
{
    public TMP_Text Warrior;
    int warrior = 0;

    private void Start()
    {
        Warrior.text = warrior.ToString();
    }
    private void Update()
    {
        Human.war = warrior;
    }
    public void creatwar()
    {
        Warrior.text = (++warrior).ToString();
        Human.war = warrior;
    }
}
