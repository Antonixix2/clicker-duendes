using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para gestionar las escenas

public class CambiarScene : MonoBehaviour
{
    // Método para cambiar de escena
    public void CambiarEscena(string nombre)
    {
        // Cargar la escena con el nombre especificado
        SceneManager.LoadScene(nombre);
    }
}
