using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeclaracionDeVariables : MonoBehaviour
{
    public int numero= -15;
    public float concoma= 1.5f;
    public string texto= "texto";
    public bool buleano= true;

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log (numero);
        Debug.Log (concoma);
        Debug.Log (texto);
        Debug.Log (buleano);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
