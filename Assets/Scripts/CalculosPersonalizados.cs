using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CalculosPersonalizados : MonoBehaviour
{
    public float num1 = 0;
    public float num2 = 0;
    float resultadosuma = 0;
    float resultadoresta = 0;
    float resultadomultiplicacion = 0;
    float resultadodivision = 0;
    // Start is called before the first frame update
    void Start()
    {
        resultadosuma = num1+num2;
        resultadoresta = num1 - num2;
        resultadomultiplicacion = num1 * num2;
        resultadodivision = num1 / num2;
    Debug.Log ("El resultado de la suma entre  " + num1 + " y " + num2 + " es: " + resultadosuma);
    Debug.Log ("El resultado de la resta entre  " + num1 + " y " + num2 + " es: " + resultadoresta);
    Debug.Log ("El resultado de la multiplicacion entre  " + num1 + " y " + num2 + " es: " + resultadomultiplicacion);
    Debug.Log ("El resultado de la division entre  " + num1 + " y " + num2 + " es: " + resultadodivision);

        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
