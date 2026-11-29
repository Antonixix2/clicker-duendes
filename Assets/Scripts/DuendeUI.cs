using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DuendeUI : MonoBehaviour
{
    public int duendeID; // Identificador único del duende

    // Componentes UI
    public Text CantidadDuendeDisplay; // Referencia al texto de la UI que muestra la cantidad de duendes
    public Text DuendeNameDisplay; // Referencia al texto de la UI que muestra el nombre del duende
    public Text DuendeBasePrecioDisplay; // Referencia al texto de la UI que muestra el precio base del duende

    // Método llamado cuando se contrata un duende
    public void Contratar()
    {
        // Llama al método ContratarDuende del DuendeController pasando el identificador del duende
        DuendeController.DC.ContratarDuende(duendeID);
    }
}
