using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NuevoCanvasMenu_N2_A4 : MonoBehaviour
{
    [Header("Botones")]
    public Button Ejemplo;
    public Button Actividad;
    public Button Reintentar;
    public Button MenuPrincipal;
    public Button Audio;

    public AudioSource fuenteAudio;
    public TextMeshProUGUI textoAudio;
    private Coroutine coroutineTexto;

    [Header("Otros Gameobject")]
    public GameObject detectorColision;
    public GameObject manager;

    [Space]
    public Canvas EsteCanvas;

    [HideInInspector] public int modo;

    [Header("Textos")]
    public TextMeshProUGUI texto2;
    public TextMeshProUGUI texto1;
    public TextMeshProUGUI texto3;


    public void sonido()
    {
        fuenteAudio.Play();

        //Corrutina. Si se vuelve a pulsar el boton el temporizador se reinicia
        if (coroutineTexto != null)
        {
            StopCoroutine(coroutineTexto);
        }

        coroutineTexto = StartCoroutine(MostrarTextoAudio());
    }

    private IEnumerator MostrarTextoAudio()
    {
        textoAudio.gameObject.SetActive(true);

        yield return new WaitForSeconds(24f);

        textoAudio.gameObject.SetActive(false);

        coroutineTexto = null;
    }

    void Update()
    {
        NuevoManager_N2_A4 man = manager.GetComponent<NuevoManager_N2_A4>();
        NuevoDetectorCollision dec = detectorColision.GetComponent<NuevoDetectorCollision>();

        texto3.text = "Lo has hecho bien, has tenido " + dec.puntosPositivos + " puntos. Puedes volver a intentarlo para mejorar o puedes volver al menú para continuar con la siguiente actividad";

        if (man.actTerminada)
        {
            if (dec.puntosPositivos == 5 && dec.puntosNegativos == 0)
            {
                //Has acertado al 100%
                MenuPrincipal.gameObject.SetActive(true);
                texto1.gameObject.SetActive(true);

            }
            else
            {
                if (dec.puntosNegativos == 3 || dec.puntosPositivos == 0 && dec.puntosNegativos == 0)
                {
                    //Hay que repetirlo
                    Reintentar.gameObject.SetActive(true);
                    texto2.gameObject.SetActive(true);
                }
                else
                {
                    if (dec.puntosPositivos <= 5 && dec.puntosNegativos <= 2)
                    {
                        //Esta bien pero con algunos fallos
                        MenuPrincipal.gameObject.SetActive(true);
                        Reintentar.gameObject.SetActive(true);
                        texto3.gameObject.SetActive(true);

                    }
                }
            }
        }
    }

    public void ejemplo()
    {
        modo = 1; //Pongo el modo 1 para iniciar el modo ejemplo
        Audio.gameObject.SetActive(false);
        EsteCanvas.enabled = false; //Desactivo el canvas

    }

    public void actividad()
    {
        modo = 2; //Pongo el modo 2 para inciar el modo actividad
        Audio.gameObject.SetActive(false);
        EsteCanvas.enabled = false; //Desactivo el canvas
    }

    public void reintentar()
    {
        SceneManager.LoadScene("Nivel2_Actividad 4"); //Vuelvo a cargar la escena
    }

    public void menuPrincipal()
    {
        NuevoDetectorCollision dec = detectorColision.GetComponent<NuevoDetectorCollision>();

        DatosEmotivamente.Instance.puntuacionPosN2_A3 = dec.puntosPositivos; //Envio los puntos positivos

        //Me aseguro que los puntos negativos no son 0 antes de enviarlos
        if (dec.puntosNegativos != 0)
            DatosEmotivamente.Instance.puntuacionNegN2_A3 = dec.puntosNegativos;
        else
            DatosEmotivamente.Instance.puntuacionNegN2_A3 = 0;

        Menu_Nivel2.n4 = true;
        SceneManager.LoadScene("MenuNivel2"); //Cargo el la escena del menu principal

    }
}
