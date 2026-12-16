using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Food : MonoBehaviour
{
    public TMP_Text Vaule;
    public static int a = 0;
   
    private void Start()
    {
        Vaule.text = a.ToString();
    }
    private void Update()
    {
        Vaule.text = Human.people.ToString();
    }
    public void foood()
    {
        Vaule.text = (++a).ToString();
        Human.people += 1;
    }
}