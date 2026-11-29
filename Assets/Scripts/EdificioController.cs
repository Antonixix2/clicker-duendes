using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EdificioController : MonoBehaviour
{
    public static EdificioController instance; // Instancia única del controlador de edificios

    public List<EdificioSO> listaEdificiosSO = new List<EdificioSO>(); // Lista de ScriptableObjects de edificios
    public List<int> cantidadEdificios = new List<int>(); // Lista de cantidades de cada tipo de edificio
    public Transform panelEdificios; // Panel en la UI donde se mostrarán los edificios
    public GameObject edificioUIPrefab; // Prefab de la UI para los edificios
    public Controller controlador; // Referencia al controlador principal

    // Método llamado al iniciar el objeto
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // No destruir este objeto al cargar una nueva escena
        }
        else
        {
            Destroy(gameObject); // Destruir este objeto si ya existe una instancia
        }
    }

    // Método llamado al iniciar la escena
    void Start()
    {
        // Buscar el controlador principal si no está asignado
        if (controlador == null)
        {
            controlador = FindObjectOfType<Controller>();
            if (controlador == null)
            {
                Debug.LogError("No se encontró el controlador en la escena.");
                return;
            }
        }

        // Inicializar la lista de cantidades de edificios con ceros
        cantidadEdificios = new List<int>(new int[listaEdificiosSO.Count]);
        CargarDatos(); // Cargar datos guardados
        CrearBotonesEdificios(); // Crear botones en la UI para los edificios
    }

    // Método para construir un edificio
    public void ConstruirEdificio(int ID)
    {
        float coste = CalcularCoste(ID); // Calcular el coste del edificio
        if (controlador.gemas >= coste) // Verificar si hay suficientes gemas
        {
            controlador.gemas -= coste; // Restar el coste de las gemas
            cantidadEdificios[ID]++; // Incrementar la cantidad del edificio construido
            controlador.maxMonedas += listaEdificiosSO[ID].EspacioEdificio; // Incrementar el espacio disponible para monedas
            GuardarDatos(); // Guardar los datos actualizados
            controlador.ActualizarUI(); // Actualizar la UI del controlador principal
            ActualizarUI(); // Actualizar la UI de los edificios
        }
        else
        {
            controlador.ProblemasDisplay.text = "No tienes suficientes gemas para comprar este edificio.";
            StartCoroutine(controlador.DesvanecerProblemas()); // Mostrar mensaje de error
        }
    }

    // Método para guardar los datos de los edificios
    public void GuardarDatos()
    {
        for (int i = 0; i < listaEdificiosSO.Count; i++)
        {
            PlayerPrefs.SetInt("Edificio_" + i, cantidadEdificios[i]); // Guardar la cantidad de cada edificio
        }
        PlayerPrefs.Save(); // Guardar los datos en PlayerPrefs
    }

    // Método para cargar los datos de los edificios
    public void CargarDatos()
    {
        for (int i = 0; i < listaEdificiosSO.Count; i++)
        {
            cantidadEdificios[i] = PlayerPrefs.GetInt("Edificio_" + i, 0); // Cargar la cantidad de cada edificio
        }
        ActualizarUI(); // Actualizar la UI de los edificios
    }

    // Método para reiniciar los datos de los edificios
    public void ReiniciarEdificios()
    {
        for (int i = 0; i < cantidadEdificios.Count; i++)
        {
            cantidadEdificios[i] = 0; // Reiniciar la cantidad de cada edificio
            PlayerPrefs.DeleteKey("Edificio_" + i); // Eliminar las claves de PlayerPrefs
        }
        ActualizarUI(); // Actualizar la UI de los edificios
    }

    // Método llamado al cerrar la aplicación
    private void OnApplicationQuit()
    {
        GuardarDatos(); // Guardar los datos al salir de la aplicación
    }

    // Método llamado al pausar la aplicación
    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            GuardarDatos(); // Guardar los datos al pausar la aplicación
        }
    }

    // Método llamado al destruir el objeto
    private void OnDestroy()
    {
        GuardarDatos(); // Guardar los datos al destruir el objeto
    }

    // Método para crear los botones de los edificios en la UI
    void CrearBotonesEdificios()
    {
        // Destruir los botones existentes
        foreach (Transform child in panelEdificios)
        {
            Destroy(child.gameObject);
        }

        // Crear nuevos botones para cada edificio
        for (int i = 0; i < listaEdificiosSO.Count; i++)
        {
            GameObject edificioUI = Instantiate(edificioUIPrefab, panelEdificios);
            EdificioUI ui = edificioUI.GetComponent<EdificioUI>();
            ui.EdificioID = i;
            ui.CantidadEdificioDisplay.text = cantidadEdificios[i].ToString();
            ui.EdificioNameDisplay.text = listaEdificiosSO[i].EdificioName;
            ui.EdificioBasePrecioDisplay.text = "Coste: " + CalcularCoste(i).ToString("0.00") + " Gemas";
            ui.GetComponent<Button>().onClick.AddListener(() => ConstruirEdificio(ui.EdificioID));
        }
    }

    // Método para actualizar la UI de los edificios
    public void ActualizarUI()
    {
        for (int i = 0; i < panelEdificios.childCount; i++)
        {
            Transform child = panelEdificios.GetChild(i);
            EdificioUI ui = child.GetComponent<EdificioUI>();
            ui.CantidadEdificioDisplay.text = cantidadEdificios[ui.EdificioID].ToString();
            ui.EdificioBasePrecioDisplay.text = "Coste: " + CalcularCoste(ui.EdificioID).ToString("0.00") + " Gemas";
        }
    }

    // Método para calcular el coste de construir un edificio
    public float CalcularCoste(int ID)
    {
        return listaEdificiosSO[ID].EdificioBasePrecio * Mathf.Pow(listaEdificiosSO[ID].EdificioMultPrecio, cantidadEdificios[ID]);
    }
}
