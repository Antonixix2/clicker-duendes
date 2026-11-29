using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EdificioUI : MonoBehaviour
{
    public int EdificioID; // Identificador único del edificio

    // Componentes UI
    public Text CantidadEdificioDisplay; // Referencia al texto de la UI que muestra la cantidad de edificios
    public Text EdificioNameDisplay; // Referencia al texto de la UI que muestra el nombre del edificio
    public Text EdificioBasePrecioDisplay; // Referencia al texto de la UI que muestra el precio base del edificio

    // Método llamado cuando se construye un edificio
    public void Construir()
    {
        // Llama al método ConstruirEdificio del EdificioController pasando el identificador del edificio
        EdificioController.instance.ConstruirEdificio(EdificioID);
    }
}
