using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Atributo para crear una opción en el menú de Unity para crear un nuevo ScriptableObject de tipo EdificioSO
[CreateAssetMenu(fileName = "Edificio", menuName = "SO/Edificio")]
public class EdificioSO : ScriptableObject
{
    public string EdificioName; // Nombre del edificio
    public float EdificioBasePrecio; // Precio base del edificio
    public float EdificioMultPrecio; // Multiplicador del precio del edificio para calcular incrementos en el costo
    public float EspacioEdificio; // Espacio que ocupa el edificio
}
