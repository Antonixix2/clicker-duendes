using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Controller : MonoBehaviour
{
    public static Controller instance; // Instancia única del controlador

    // Controllers
    public DuendeController DC; // Referencia al controlador de duendes
    public TimeController TimeC; // Referencia al controlador de tiempo
    public TradeController TradeC; // Referencia al controlador de comercio
    public EdificioController EC; // Referencia al controlador de edificios

    // Variables numéricas
    public float monedas; // Monedas actuales del jugador
    public float maxMonedas; // Máximo de monedas que puede tener el jugador
    public float MPS; // Monedas por segundo
    public float gemas; // Gemas actuales del jugador
    public int duendes; // Número de duendes contratados
    public float cotizacion; // Cotización actual del comercio
    public string diaSemana; // Día de la semana actual

    // Variable alfanumérica
    public string leyenda; // Leyenda que se muestra en la UI

    // Componentes UI
    public Text MonedasDisplay; // Componente de texto que muestra las monedas
    public Text EspacioMonedasDisplay; // Componente de texto que muestra el espacio de monedas
    public Text GemasDisplay; // Componente de texto que muestra las gemas
    public Text ProblemasDisplay; // Componente de texto que muestra los problemas
    public Text MPSDisplay; // Componente de texto que muestra las monedas por segundo

    private void Awake()
    {
        // Configura la instancia única del controlador
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("Controller instance created and set to not destroy on load");
        }
        else if (instance != this)
        {
            Destroy(gameObject);
            Debug.Log("Duplicate Controller instance destroyed");
        }
    }

    void Start()
    {
        // Buscar los controladores si no están asignados
        if (DC == null) DC = FindObjectOfType<DuendeController>();
        if (EC == null) EC = FindObjectOfType<EdificioController>();

        Debug.Log("Controller Start called, loading data");
        CargarDatos(); // Cargar datos guardados
        ActualizarUI(); // Actualizar la UI
    }

    public void AjustarMonedas(int cantidad)
    {
        monedas += cantidad; // Ajustar la cantidad de monedas
    }

    public void AjustarGemas(int cantidad)
    {
        gemas += cantidad; // Ajustar la cantidad de gemas
    }

    public int cogerMonedas()
    {
        return (int)monedas; // Obtener la cantidad de monedas como entero
    }

    public void ActualizarUI()
    {
        // Actualizar los componentes de texto de la UI
        leyenda = "Monedas: " + monedas.ToString("0.0");
        MonedasDisplay.text = leyenda;
        EspacioMonedasDisplay.text = "Espacio: " + maxMonedas.ToString("0.0");

        // Cambiar el color del texto de monedas según la cantidad actual
        if (monedas <= maxMonedas)
        {
            MonedasDisplay.color = Color.white;
        }
        else
        {
            MonedasDisplay.color = Color.red;
        }
        GemasDisplay.text = "Gemas: " + gemas.ToString("0.0");
        MPSDisplay.text = MPS + " MPS";
    }

    void Update()
    {
        ActualizarUI(); // Actualizar la UI en cada frame
    }

    public void GenerarMonedas()
    {
        if (monedas < maxMonedas)
        {
            monedas += 1; // Generar una moneda si no se ha alcanzado el máximo
        }
        else
        {
            ProblemasDisplay.text = "Compra más espacio";
            StartCoroutine(DesvanecerProblemas()); // Mostrar mensaje de problema
        }
    }

    public IEnumerator DesvanecerProblemas()
    {
        // Desvanecer el mensaje de problemas
        CanvasGroup C = ProblemasDisplay.gameObject.GetComponent<CanvasGroup>();
        C.alpha = 1;

        while (C.alpha > 0)
        {
            C.alpha -= 0.05f;
            yield return new WaitForSeconds(0.1f);
        }
    }

    public void CambiarAEscenaCarrera()
    {
        Debug.Log("Intentando cambiar a la escena Carrera");
        if (monedas >= 100)
        {
            monedas -= 100;
            GuardarDatos(); // Guardar datos antes de cambiar de escena
            SceneManager.LoadScene("Carrera");
        }
        else
        {
            Debug.Log("No tienes suficientes monedas para ir a la carrera.");
            ProblemasDisplay.text = "No tienes suficientes monedas para ir a la carrera.";
            StartCoroutine(DesvanecerProblemas());
        }
    }

    public void CambiarAEscenaBlackjack()
    {
        Debug.Log("Intentando cambiar a la escena Blackjack");
        if (monedas >= 1000)
        {
            monedas -= 1000;
            GuardarDatos(); // Guardar datos antes de cambiar de escena
            SceneManager.LoadScene("BlackJack");
        }
        else
        {
            Debug.Log("No tienes suficientes monedas para jugar Blackjack.");
            ProblemasDisplay.text = "No tienes suficientes monedas para jugar Blackjack.";
            StartCoroutine(DesvanecerProblemas());
        }
    }

    public void GuardarDatos()
    {
        // Guardar las variables en PlayerPrefs
        PlayerPrefs.SetFloat("Monedas", monedas);
        PlayerPrefs.SetFloat("MaxMonedas", maxMonedas);
        PlayerPrefs.SetFloat("Gemas", gemas);
        PlayerPrefs.SetFloat("MPS", MPS);
        PlayerPrefs.SetFloat("Cotizacion", cotizacion);
        PlayerPrefs.SetString("DiaSemana", diaSemana);

        // Guardar la cantidad de duendes si el controlador de duendes está disponible
        if (DuendeController.DC != null && DuendeController.DC.listaduendesSO != null)
        {
            for (int i = 0; i < DuendeController.DC.listaduendesSO.Count; i++)
            {
                PlayerPrefs.SetInt("Duende_" + i, DuendeController.DC.CantidadDuende[i]);
            }
        }

        // Guardar los datos de edificios si el controlador de edificios está disponible
        if (EdificioController.instance != null)
        {
            EdificioController.instance.GuardarDatos();
        }

        PlayerPrefs.Save(); // Guardar todos los datos en PlayerPrefs
        Debug.Log("Datos guardados");
    }

    private void CargarDatos()
    {
        // Cargar las variables desde PlayerPrefs
        monedas = PlayerPrefs.GetFloat("Monedas", 0);
        maxMonedas = PlayerPrefs.GetFloat("MaxMonedas", 50);
        gemas = PlayerPrefs.GetFloat("Gemas", 0);
        MPS = PlayerPrefs.GetFloat("MPS", 0);
        cotizacion = PlayerPrefs.GetFloat("Cotizacion", 100000);
        diaSemana = PlayerPrefs.GetString("DiaSemana", "Lunes");

        // Cargar la cantidad de duendes si el controlador de duendes está disponible
        if (DuendeController.DC != null && DuendeController.DC.listaduendesSO != null)
        {
            for (int i = 0; i < DuendeController.DC.listaduendesSO.Count; i++)
            {
                DuendeController.DC.CantidadDuende[i] = PlayerPrefs.GetInt("Duende_" + i, 0);
            }
        }

        // Cargar los datos de edificios si el controlador de edificios está disponible
        if (EdificioController.instance != null)
        {
            EdificioController.instance.CargarDatos();
        }
        Debug.Log("Datos cargados");
    }

    private void OnApplicationQuit()
    {
        GuardarDatos(); // Guardar datos al cerrar la aplicación
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            GuardarDatos(); // Guardar datos al pausar la aplicación
        }
    }

    private void OnDestroy()
    {
        GuardarDatos(); // Guardar datos al destruir el objeto
    }
}
