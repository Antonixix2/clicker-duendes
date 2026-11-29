using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControladorTablero : MonoBehaviour
{
    public GameObject casillaPrefab; // Prefab de la casilla
    public int columnas = 6; // Número de columnas en el tablero
    public int filas = 5; // Número de filas en el tablero
    public float tamañoCasilla = 1.0f; // Tamaño de cada casilla
    public float espaciadoCasilla = 0.1f; // Espaciado entre casillas
    public Vector3 posicionInicialTablero = new Vector3(-3.0f, -2.5f, 0.0f); // Posición inicial del tablero

    public List<Vector3> posicionesCasillas = new List<Vector3>(); // Lista de posiciones de las casillas

    // Método llamado al iniciar la escena
    void Start()
    {
        ConfigurarTablero(); // Configurar el tablero al iniciar la escena
    }

    // Método para configurar el tablero
    void ConfigurarTablero()
    {
        // Crear un contenedor para las casillas del tablero
        Transform contenedorTablero = new GameObject("Tablero").transform;

        // Iterar sobre cada fila
        for (int y = 0; y < filas; y++)
        {
            // Iterar sobre cada columna
            for (int x = 0; x < columnas; x++)
            {
                // Calcular la posición de cada casilla
                float posX = posicionInicialTablero.x + x * (tamañoCasilla + espaciadoCasilla);
                float posY = posicionInicialTablero.y + y * (tamañoCasilla + espaciadoCasilla);
                Vector3 posicion = new Vector3(posX, posY, 0f);

                // Instanciar una nueva casilla en la posición calculada
                GameObject casilla = Instantiate(casillaPrefab, posicion, Quaternion.identity);
                casilla.transform.SetParent(contenedorTablero); // Establecer el contenedor como el padre de la casilla

                // Agregar la posición de la casilla a la lista
                posicionesCasillas.Add(posicion);

                // Ajustar el tamaño de la casilla
                casilla.transform.localScale = new Vector3(tamañoCasilla, tamañoCasilla, 1);

                // Imprimir un mensaje de depuración con la posición y el tamaño de la casilla
                Debug.Log($"Casilla creada en posición: {posicion} con tamaño: {tamañoCasilla}");
            }
        }
    }
}
