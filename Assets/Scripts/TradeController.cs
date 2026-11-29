using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TradeController : MonoBehaviour
{
    public Controller C; // Referencia al controlador principal del juego

    public float cotizacion; // Cotización actual para el intercambio de monedas a gemas
    public float minCotizacion; // Cotización mínima permitida
    public float maxCotizacion; // Cotización máxima permitida

    public Text CotizacionDisplay; // Referencia al texto de la UI que muestra la cotización actual

    // Start is called before the first frame update
    void Start()
    {
        // Inicializa los valores mínimo y máximo de cotización
        minCotizacion = 20;
        maxCotizacion = 50;

        // Obtiene la cotización almacenada en PlayerPrefs, si no existe, se establece en 25
        cotizacion = PlayerPrefs.GetFloat("Cotizacion", 25);

        // Actualiza el texto de la UI con la cotización actual
        CotizacionDisplay.text = cotizacion.ToString("0.00");
    }

    // Método para vender monedas y obtener gemas
    public void VenderMonedas()
    {
        // Verifica si el jugador tiene suficientes monedas para vender
        if (cotizacion < C.monedas)
        {
            // Resta la cotización del total de monedas del jugador
            C.monedas -= cotizacion;

            // Añade una gema al total de gemas del jugador
            C.gemas += 1;
        }
        else
        {
            // Muestra un mensaje de error si no hay suficientes monedas
            C.ProblemasDisplay.text = "!!!Necesitas más oro!!!";

            // Inicia una coroutine para desvanecer el mensaje de error
            StartCoroutine(C.DesvanecerProblemas());
        }
    }

    // Método para decidir una nueva cotización dentro del rango permitido
    public float DecicirRate()
    {
        // Devuelve un valor aleatorio entre la cotización mínima y máxima
        return Random.Range(minCotizacion, maxCotizacion);
    }
}
