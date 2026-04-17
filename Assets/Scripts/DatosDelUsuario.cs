using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DatosDelUsuario : MonoBehaviour
{
    public string Nombre = "Lorenzo";
    public int Edad= 16;
    public float Altura= 1.70f;
    public bool esdonante= true;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log ("Mi nombre es " + Nombre + ", tengo " + Edad + ", mido " + 
        Altura + " metros y es " + esdonante + " que soy donante de organos.");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
