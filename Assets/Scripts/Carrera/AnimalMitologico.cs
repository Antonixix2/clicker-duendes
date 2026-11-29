using UnityEngine;

// Clase abstracta que representa un animal mitológico en el juego
public abstract class AnimalMitologico : MonoBehaviour
{
    public string nombre; // Nombre del animal mitológico
    public int posicionActual; // Posición actual del animal en el tablero
    public int turnos; // Número de turnos que ha tomado el animal
    protected ControladorTablero controladorTablero; // Referencia al controlador del tablero

    // Método para inicializar el animal mitológico
    public void Inicializar(string nombre, ControladorTablero controlador)
    {
        this.nombre = nombre; // Establece el nombre del animal
        this.posicionActual = 0; // Inicializa la posición actual a 0
        this.turnos = 0; // Inicializa el número de turnos a 0
        this.controladorTablero = controlador; // Establece la referencia al controlador del tablero
    }
}
