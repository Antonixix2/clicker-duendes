using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TimeController : MonoBehaviour
{
    public Controller C; // Referencia al controlador principal del juego

    public string[] nombreDias; // Array con los nombres de los días de la semana

    public int horas; // Número de horas actuales
    public int numdia; // Número del día actual

    public Text nombreDiasDisplay; // Referencia al texto de la UI que muestra el nombre del día actual

    // Start is called before the first frame update
    void Start()
    {
        // Inicializa los nombres de los días de la semana
        nombreDias = new string[] { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" };

        // Obtiene el número del día almacenado en PlayerPrefs, si no existe, se establece en 0
        numdia = PlayerPrefs.GetInt("NumDia", 0);

        // Obtiene el número de horas almacenado en PlayerPrefs, si no existe, se establece en 0
        horas = PlayerPrefs.GetInt("Horas", 0);

        // Actualiza el texto de la UI con el nombre del día actual
        nombreDiasDisplay.text = nombreDias[numdia];

        // Inicia la coroutine para pasar el tiempo
        StartCoroutine(PasarTiempo());
    }

    // Update is called once per frame (actualmente no se usa)
    void Update()
    {
        // Este método está vacío porque no se necesita actualizar nada cada frame en este script
    }

    // Coroutine para pasar el tiempo
    public IEnumerator PasarTiempo()
    {
        while (true) // Bucle infinito para avanzar el tiempo
        {
            // Incrementa las horas
            horas += 1;

            // Si las horas llegan a 2, resetea a 0 y avanza al siguiente día
            if (horas == 2)
            {
                horas = 0;
                numdia += 1;

                // Si el número del día llega a 7, resetea a 0 y decide una nueva cotización
                if (numdia == 7)
                {
                    numdia = 0;
                    C.TradeC.cotizacion = C.TradeC.DecicirRate();
                    C.TradeC.CotizacionDisplay.text = C.TradeC.cotizacion.ToString("0.00");
                }
            }

            // Actualiza el texto de la UI con el nombre del día actual
            nombreDiasDisplay.text = nombreDias[numdia];

            // Guarda las horas y el número del día en PlayerPrefs
            PlayerPrefs.SetInt("Horas", horas);
            PlayerPrefs.SetInt("NumDia", numdia);
            PlayerPrefs.Save();

            // Espera 1 segundo antes de repetir el bucle
            yield return new WaitForSeconds(1);
        }
    }
}
