using UnityEngine;

public class Dragon : AnimalMitologico
{
    // Método para inicializar el Dragón con el controlador del tablero
    public void Inicializar(ControladorTablero controlador)
    {
        base.Inicializar("Dragon", controlador); // Llama al método base Inicializar con el nombre "Dragon" y el controlador
    }

    // Método para realizar el movimiento del Dragón
    public void Correr()
    {
        // Verifica que el controlador del tablero no sea nulo y que el juego no haya terminado
        if (controladorTablero == null || AdministradorJuego.juegoTerminado)
            return;

        int movimiento = Random.Range(1, 7); // Movimiento aleatorio entre 1 y 6
        posicionActual += movimiento; // Actualiza la posición actual del Dragón
        turnos++; // Incrementa el número de turnos
        Debug.Log($"{nombre} corrió {movimiento} casillas y ahora está en la posición {posicionActual}"); // Mensaje de depuración

        ActualizarPosicion(); // Actualiza la posición del Dragón en el tablero
    }

    // Método para actualizar la posición del Dragón en el tablero
    private void ActualizarPosicion()
    {
        // Verifica que la posición esté dentro de los límites del tablero
        if (posicionActual < controladorTablero.posicionesCasillas.Count)
        {
            // Actualiza la posición del Dragón en el tablero
            transform.position = controladorTablero.posicionesCasillas[posicionActual];
        }
        else
        {
            Debug.LogWarning($"{nombre} ha excedido el límite del tablero."); // Mensaje de advertencia
            posicionActual = controladorTablero.posicionesCasillas.Count - 1; // Ajusta la posición al límite del tablero
            transform.position = controladorTablero.posicionesCasillas[posicionActual]; // Actualiza la posición del Dragón en el tablero
        }
    }
}
