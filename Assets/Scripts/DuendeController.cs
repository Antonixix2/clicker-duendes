using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DuendeController : MonoBehaviour
{
    public Controller C; // Referencia al controlador principal
    public static DuendeController DC; // Instancia estática del controlador de duendes

    public DuendeUI duendePrefab; // Prefab de la UI para los duendes
    public Transform panelDuendes; // Panel en la UI donde se mostrarán los duendes

    public List<int> CantidadDuende = new List<int>(); // Lista de cantidades de cada tipo de duende
    public List<DuendeSO> listaduendesSO = new List<DuendeSO>(); // Lista de ScriptableObjects de duendes
    public List<DuendeUI> listaduendesUI = new List<DuendeUI>(); // Lista de componentes UI de duendes

    // Método llamado al iniciar la escena
    void Start()
    {
        DC = this; // Establece la instancia estática

        // Inicializa la lista de cantidades de duendes con ceros
        CantidadDuende = new List<int>(new int[listaduendesSO.Count]);

        // Crea la UI para cada duende y los añade a la lista de UI
        for (int i = 0; i < listaduendesSO.Count; i++)
        {
            DuendeUI duende = Instantiate(duendePrefab, panelDuendes);
            duende.duendeID = i;
            listaduendesUI.Add(duende);
        }

        CargarDatos(); // Cargar datos guardados
        updateDuendes(); // Actualizar la UI de los duendes
    }

    // Método llamado en cada frame
    void Update()
    {
        // Incrementa las monedas del controlador principal basado en el poder de los duendes contratados
        for (int i = 0; i < listaduendesSO.Count; i++)
        {
            if (C.monedas < C.maxMonedas)
            {
                C.monedas += listaduendesSO[i].DuendePoder * CantidadDuende[i] * Time.deltaTime;
            }
        }
    }

    // Método para contratar un duende
    public void ContratarDuende(int ID)
    {
        if (CalcularCoste(ID) <= C.monedas) // Verifica si hay suficientes monedas
        {
            C.monedas -= CalcularCoste(ID); // Resta el coste de las monedas
            CantidadDuende[ID] += 1; // Incrementa la cantidad del duende contratado
            C.ProblemasDisplay.text = "Uno más para la horda!!!";
            StartCoroutine(C.DesvanecerProblemas()); // Mostrar mensaje de confirmación
            updateDuendes(); // Actualizar la UI de los duendes
            GuardarDatos(); // Guardar los datos actualizados
        }
        else
        {
            C.ProblemasDisplay.text = "No hay monedas suficientes :c";
            StartCoroutine(C.DesvanecerProblemas()); // Mostrar mensaje de error
        }
    }

    // Método para actualizar la UI de los duendes
    public void updateDuendes()
    {
        C.MPS = 0; // Reiniciar monedas por segundo
        for (int i = 0; i < listaduendesUI.Count; i++)
        {
            listaduendesUI[i].CantidadDuendeDisplay.text = "" + CantidadDuende[i];
            listaduendesUI[i].DuendeNameDisplay.text = listaduendesSO[i].DuendeName;
            listaduendesUI[i].DuendeBasePrecioDisplay.text = "Coste: " + CalcularCoste(i).ToString("0.00");
            C.MPS += listaduendesSO[i].DuendePoder * CantidadDuende[i]; // Actualizar monedas por segundo
        }
    }

    // Método para calcular el coste de contratar un duende
    public float CalcularCoste(int ID)
    {
        return listaduendesSO[ID].DuendeBasePrecio * Mathf.Pow(listaduendesSO[ID].DuendeMultPrecio, CantidadDuende[ID]);
    }

    // Método para guardar los datos de los duendes
    public void GuardarDatos()
    {
        for (int i = 0; i < listaduendesSO.Count; i++)
        {
            PlayerPrefs.SetInt("Duende_" + i, CantidadDuende[i]); // Guardar la cantidad de cada duende
        }
        PlayerPrefs.Save(); // Guardar los datos en PlayerPrefs
    }

    // Método para cargar los datos de los duendes
    public void CargarDatos()
    {
        for (int i = 0; i < listaduendesSO.Count; i++)
        {
            CantidadDuende[i] = PlayerPrefs.GetInt("Duende_" + i, 0); // Cargar la cantidad de cada duende
        }
        updateDuendes(); // Actualizar la UI de los duendes
    }

    // Método para reiniciar los datos de los duendes
    public void ReiniciarDuendes()
    {
        for (int i = 0; i < CantidadDuende.Count; i++)
        {
            CantidadDuende[i] = 0; // Reiniciar la cantidad de cada duende
            PlayerPrefs.DeleteKey("Duende_" + i); // Eliminar las claves de PlayerPrefs
        }
        updateDuendes(); // Actualizar la UI de los duendes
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
}
