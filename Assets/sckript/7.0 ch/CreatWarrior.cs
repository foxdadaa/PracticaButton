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
        Warrior.text = Human.war.ToString();
    }
    public void creatwar()
    {
        Human.war = Human.war +1;
        warrior = Human.war;
    }   
}
