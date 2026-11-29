using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BotonCerrar : MonoBehaviour
{
    // Método para cerrar el juego
    public void FuncionCerrarJuego()
    {
        // Cierra la aplicación
        Application.Quit();
        Debug.Log("El juego se ha cerrado.");
    }
}
