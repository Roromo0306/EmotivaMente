using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NuevoManagerN2_A5 : MonoBehaviour
{
    [Header("Listas")]
    public List<Sprite> ejemplos; //Lista con los sprites de ejemplo
    public List<Sprite> actividad; //Lista con los sprites de actividad

    [Header("Escalas actividad")]
    private List<Vector3> escalasActividad = new List<Vector3>
{
    new Vector3(1.24f, 2.019231f, 1.353703f), // Agua Vertical
    new Vector3(1.24f, 2.019231f, 1.353703f), // zanahoria
    new Vector3(1.94f, 1.37f, 1.353703f),   // Velas Horizontal
    new Vector3(1.94f, 1.37f, 1.353703f),   // Velas Horizontal
    new Vector3(1.94f, 1.37f, 1.353703f),   // Velas Horizontal
    new Vector3(1.94f, 1.37f, 1.353703f),   // Velas Horizontal
    new Vector3(1.24f, 2.019231f, 1.353703f), // Agua Vertical
    new Vector3(1.94f, 1.37f, 1.353703f),   // Velas Horizontal
    new Vector3(1.94f, 1.37f, 1.353703f),   // Velas Horizontal
    new Vector3(1.94f, 1.37f, 1.353703f),   // Velas Horizontal
    new Vector3(1.24f, 2.019231f, 1.353703f), // Agua Vertical
    new Vector3(1.24f, 2.019231f, 1.353703f), // Agua Vertical
    new Vector3(1.94f, 1.37f, 1.353703f),   // Velas Horizontal
    new Vector3(1.24f, 2.019231f, 1.353703f), // Agua Vertical
    new Vector3(1.24f, 2.019231f, 1.353703f), // Agua Vertical
    new Vector3(1.94f, 1.37f, 1.353703f),   // Velas Horizontal
    new Vector3(1.94f, 1.37f, 1.353703f),   // Velas Horizontal
    new Vector3(1.94f, 1.37f, 1.353703f),   // Velas Horizontal
    new Vector3(1.24f, 2.019231f, 1.353703f), // Agua Vertical
    new Vector3(1.94f, 1.37f, 1.353703f),   // Velas Horizontal
};

    [Header("Escalas ejemplo")]
    private List<Vector3> escalasEjemplo = new List<Vector3>
{
    new Vector3(1.24f, 2.019231f, 1.353703f), // Agua Vertical
    new Vector3(1.94f, 1.37f, 1.353703f),   // Velas Horizontal
    new Vector3(1.94f, 1.37f, 1.353703f),   // Velas Horizontal
    new Vector3(1.94f, 1.37f, 1.353703f),   // Velas Horizontal
};

    //Escalas ejemplo

    [Header("Canvas")]
    public Canvas CanvasMenu; //Lista con los sprites de canva

    [Header("Generador")]
    public GameObject generador; //Referencia al generador
    public Image imagenGenerador; //Referencia a la imagen del generador

    public int contador = 0; //Contador que nos ayudara a saber cuantos elementos se han sacado

    private Vector3 originalPosition; //Vector que guardara la posicion original

    private bool corrutina = true; //Bool que nos marcara si se puede activar una nueva corrutina
    [HideInInspector] public bool actTerminada = false; //Bool que nos marcara si la actividad ha terminado
    void Start()
    {
        imagenGenerador = generador.GetComponent<Image>();

        originalPosition = generador.transform.position;
    }

    void Update()
    {
        NuevoCanvasN2_A5 can = CanvasMenu.GetComponent<NuevoCanvasN2_A5>();

        if (can.modo == 1)
        {
            if (corrutina)
            {
                StopAllCoroutines();//Paro todas las corrutinas activas en ese momento
                Time.timeScale = 1; //Activo el tiempo en 1 por si estaba parado

                StartCoroutine(EjemploA4()); //Empiezo la corrutina
                corrutina = false;
            }

            if (contador >= 4)
            {
                //Reinicio de variables
                contador = 0;
                can.modo = 0;
                corrutina = true;
                can.Audio.gameObject.SetActive(true);
                CanvasMenu.enabled = true;
                Time.timeScale = 0;
            }
        }

        if (can.modo == 2)
        {
            if (corrutina)
            {
                StopAllCoroutines(); //Paro todas las corrutinas activas en ese momento
                Time.timeScale = 1; //Activo el tiempo en 1 por si estaba parado

                StartCoroutine(ActividadA4()); //Empiezo la corrutina
                corrutina = false;
            }

            if (contador >= 20)
            {
                //Reinicio de variables
                contador = 0;
                can.modo = 0;
                corrutina = true;

                actTerminada = true;
                CanvasMenu.enabled = true;
                Time.timeScale = 0;

            }
        }
    }

    //Corrutina del ejemplo
    public IEnumerator EjemploA4()
    {
        contador = 0;

        for (int i = 0; i < ejemplos.Count; i++)
        {
            // Cambiar sprite
            imagenGenerador.sprite = ejemplos[i];

            // Restaurar posición
            generador.transform.position = originalPosition;

            // Cambiar escala
            generador.transform.localScale = escalasEjemplo[i];

            yield return new WaitForSeconds(7f);

            contador++;
        }

        yield break;
    }

    //Corrutina de la actividad
    public IEnumerator ActividadA4()
    {
        contador = 0;

        for (int i = 0; i < actividad.Count; i++)
        {
            // Cambiar sprite
            imagenGenerador.sprite = actividad[i];

            // Restaurar posición
            generador.transform.position = originalPosition;

            // Cambiar escala
            generador.transform.localScale = escalasActividad[i];

            yield return new WaitForSeconds(4f);

            contador++;
        }

        yield break;
    }
}
