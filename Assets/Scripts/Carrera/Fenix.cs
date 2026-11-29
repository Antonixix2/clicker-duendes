using UnityEngine;

public class Fenix : AnimalMitologico
{
    // Método para inicializar el Fénix con el controlador del tablero
    public void Inicializar(ControladorTablero controlador)
    {
        base.Inicializar("Fenix", controlador); // Llama al método base Inicializar con el nombre "Fenix" y el controlador
    }

    // Método para realizar el movimiento del Fénix
    public void Volar()
    {
        // Verifica que el controlador del tablero no sea nulo y que el juego no haya terminado
        if (controladorTablero == null || AdministradorJuego.juegoTerminado)
            return;

        int movimiento = Random.Range(1, 7); // Movimiento aleatorio entre 1 y 6
        posicionActual += movimiento; // Actualiza la posición actual del Fénix
        turnos++; // Incrementa el número de turnos
        Debug.Log($"{nombre} voló {movimiento} casillas y ahora está en la posición {posicionActual}"); // Mensaje de depuración

        ActualizarPosicion(); // Actualiza la posición del Fénix en el tablero
    }

    // Método para actualizar la posición del Fénix en el tablero
    private void ActualizarPosicion()
    {
        // Verifica que la posición esté dentro de los límites del tablero
        if (posicionActual < controladorTablero.posicionesCasillas.Count)
        {
            // Actualiza la posición del Fénix en el tablero
            transform.position = controladorTablero.posicionesCasillas[posicionActual];
        }
        else
        {
            Debug.LogWarning($"{nombre} ha excedido el límite del tablero."); // Mensaje de advertencia
            posicionActual = controladorTablero.posicionesCasillas.Count - 1; // Ajusta la posición al límite del tablero
            transform.position = controladorTablero.posicionesCasillas[posicionActual]; // Actualiza la posición del Fénix en el tablero
        }
    }
}
