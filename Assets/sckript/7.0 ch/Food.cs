using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Food : MonoBehaviour
{
    public TMP_Text Vaule;
    int a = 0; 
   
    private void Start()
    {
        Vaule.text = a.ToString();
    }
    public void foood()
    {
        Vaule.text = (++a).ToString();
        Human.people += 1;
    }
}