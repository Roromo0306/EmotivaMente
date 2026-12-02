using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NuevoDetectorCollision : MonoBehaviour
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
        NuevoManager_N2_A4 man = manager.GetComponent<NuevoManager_N2_A4>();
        NuevoCanvasMenu_N2_A4 can = canvas.GetComponent<NuevoCanvasMenu_N2_A4>();

        if (collision.gameObject.name == "Maleta")
        {
            if (can.modo == 2)
            {
                if (sp.sprite.name == "5f413b47caf3550004797ddb" || sp.sprite.name == "580b585b2edbce24c47b23e1" || sp.sprite.name == "580b585b2edbce24c47b275e" || sp.sprite.name == "580b585b2edbce24c47b2418" || sp.sprite.name == "pngwing.com")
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
