using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Calculos : MonoBehaviour
{
    public int num1 = 5;
    public int num2= 7;
    public int resultado = 0;
    // Start is called before the first frame update
    void Start()
    {
        resultado = num1 + num2;
        Debug.Log ("El resultado es " + resultado);
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
