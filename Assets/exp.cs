using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript1 : MonoBehaviour
{
    public float exp = 0;
    public int LV = 0;
    public NewBehaviourScript Timer;
    void Start()
    {
        
    }

    void Update()
    {
        if (Timer.Timer < 0)
        {
            exp += 250;

        }
        if (exp >= 1000)
        {
            LV += 1;
            exp = 0;
            Debug.Log(exp);
            Debug.Log(LV);
        }
    }
}
