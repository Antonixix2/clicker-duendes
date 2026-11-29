using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para gestionar las escenas

public class MenuController : MonoBehaviour
{
    // Método llamado al iniciar la escena
    void Start()
    {
        VerificarReferencias(); // Verificar que todas las referencias estén configuradas correctamente
    }

    // Método para verificar las referencias
    void VerificarReferencias()
    {
        Debug.Log("Verificando referencias...");

        if (Controller.instance == null)
        {
            Debug.LogError("Controller instance is null!"); // Error si no se encuentra la instancia del Controller
        }
        else
        {
            Debug.Log("Controller instance found");
        }

        if (DuendeController.DC == null)
        {
            Debug.LogError("DuendeController instance is null!"); // Error si no se encuentra la instancia del DuendeController
        }
        else
        {
            Debug.Log("DuendeController instance found");
        }

        if (EdificioController.instance == null)
        {
            Debug.LogError("EdificioController instance is null!"); // Error si no se encuentra la instancia del EdificioController
        }
        else
        {
            Debug.Log("EdificioController instance found");
        }
    }

    // Método para iniciar una nueva partida
    public void NuevaPartida()
    {
        VerificarReferencias(); // Verificar las referencias nuevamente

        if (Controller.instance == null || DuendeController.DC == null || EdificioController.instance == null)
        {
            Debug.LogError("One or more instances are null!"); // Error si alguna instancia es nula
            return;
        }

        // Restablecer todos los datos necesarios para una nueva partida
        Controller.instance.monedas = 0;
        Controller.instance.maxMonedas = 50;
        Controller.instance.gemas = 0;
        Controller.instance.MPS = 0;
        Controller.instance.cotizacion = 25;
        Controller.instance.diaSemana = "Lunes";

        // Reiniciar duendes y edificios
        DuendeController.DC.ReiniciarDuendes();
        EdificioController.instance.ReiniciarEdificios();

        // Guardar los cambios
        Controller.instance.GuardarDatos();

        // Cargar la escena principal del juego
        SceneManager.LoadScene("Clicker");
    }

    // Método para continuar una partida existente
    public void ContinuarPartida()
    {
        // Cargar la escena principal del juego
        SceneManager.LoadScene("Clicker");
    }

    // Método para salir del juego
    public void Salir()
    {
        Application.Quit(); // Cierra la aplicación
        Debug.Log("La aplicación se ha cerrado."); // Mensaje de depuración para indicar que la aplicación se ha cerrado (solo en el editor)
    }
}
