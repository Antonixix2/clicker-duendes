using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Atributo para crear una opción en el menú de Unity para crear un nuevo ScriptableObject de tipo DuendeSO
[CreateAssetMenu(fileName = "Duende", menuName = "SO/Duende")]
public class DuendeSO : ScriptableObject
{
    public string DuendeName; // Nombre del duende
    public float DuendeBasePrecio; // Precio base del duende
    public float DuendeMultPrecio; // Multiplicador del precio del duende para calcular incrementos en el costo
    public float DuendePoder; // Poder del duende
}
