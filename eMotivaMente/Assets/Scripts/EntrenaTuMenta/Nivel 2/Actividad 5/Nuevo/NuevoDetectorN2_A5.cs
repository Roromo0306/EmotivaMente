using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NuevoDetectorN2_A5 : MonoBehaviour
{
    [Header("Manager")]
    public GameObject manager; //Referencia al manager

    [Header("Puntos")]
    public int puntosPositivos = 0; //Variable de puntos positivos
    public int puntosNegativos = 0; //Variable de puntos negativos

    [Header("Canvas Menu")]
    public Canvas canvas;


    private Image sp; //Referencia a la imagen que lleva el generador
    void Start()
    {
        sp = GetComponent<Image>(); //Adquiero el componente imagen
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        NuevoManagerN2_A5 man = manager.GetComponent<NuevoManagerN2_A5>();
        NuevoCanvasN2_A5 can = canvas.GetComponent<NuevoCanvasN2_A5>();

        if (collision.gameObject.name == "Maleta")
        {
            if (can.modo == 2)
            {
                if (sp.sprite.name == "agua" || sp.sprite.name == "albaricoques" || sp.sprite.name == "aliment 4" || sp.sprite.name == "aliment 12" || sp.sprite.name == "aliment2" || sp.sprite.name == "aliment7" || sp.sprite.name == "aliment15" || sp.sprite.name == "aliment18" || sp.sprite.name == "aliment22" || sp.sprite.name == "manzanas" || sp.sprite.name == "sardina" || sp.sprite.name == "zumo")
                {
                    puntosPositivos++;
                }
                else
                {
                    puntosNegativos++;
                }
            }
        }
    }
}
