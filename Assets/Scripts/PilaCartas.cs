using System.Collections.Generic;
using UnityEngine;

// Clase que representa una carta de la baraja
public class Carta
{
    public string Palo { get; private set; } // Palo de la carta (Corazones, Diamantes, Tréboles, Picas)
    public string Valor { get; private set; } // Valor de la carta (As, 2, 3, ..., Rey)

    // Constructor para inicializar la carta con un palo y un valor
    public Carta(string palo, string valor)
    {
        Palo = palo;
        Valor = valor;
    }

    // Sobrescribe el método ToString para devolver una representación en cadena de la carta
    public override string ToString()
    {
        return Valor + " de " + Palo;
    }
}

// Clase que maneja la pila de cartas
public class PilaCartas : MonoBehaviour
{
    private Stack<Carta> pila; // Pila de cartas

    // Método llamado al iniciar el objeto
    void Start()
    {
        pila = new Stack<Carta>(); // Inicializa la pila de cartas
        InicializarPila(); // Inicializa la pila con las 52 cartas
    }

    // Inicializa la pila con las 52 cartas
    void InicializarPila()
    {
        // Arrays para los palos y los valores de las cartas
        string[] palos = { "Corazones", "Diamantes", "Tréboles", "Picas" };
        string[] valores = { "As", "2", "3", "4", "5", "6", "7", "8", "9", "10", "Jota", "Reina", "Rey" };

        // Añade una carta de cada valor y palo a la pila
        foreach (string palo in palos)
        {
            foreach (string valor in valores)
            {
                pila.Push(new Carta(palo, valor));
            }
        }

        // Mezcla las cartas de la pila
        MezclarCartas();
    }

    // Añade una carta a la pila
    public void AñadirCarta(Carta carta)
    {
        pila.Push(carta);
    }

    // Elimina la carta superior de la pila y la devuelve
    public Carta EliminarCartaSuperior()
    {
        if (pila.Count > 0)
        {
            return pila.Pop();
        }
        else
        {
            Debug.Log("La pila está vacía.");
            return null;
        }
    }

    // Muestra la carta superior de la pila sin eliminarla
    public Carta MostrarCartaSuperior()
    {
        if (pila.Count > 0)
        {
            return pila.Peek();
        }
        else
        {
            Debug.Log("La pila está vacía.");
            return null;
        }
    }

    // Mezcla las cartas de la pila
    public void MezclarCartas()
    {
        List<Carta> cartas = new List<Carta>(pila); // Convierte la pila en una lista
        System.Random rng = new System.Random(); // Generador de números aleatorios

        // Algoritmo de Fisher-Yates para mezclar las cartas
        int n = cartas.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            Carta value = cartas[k];
            cartas[k] = cartas[n];
            cartas[n] = value;
        }

        // Convierte la lista mezclada de nuevo en una pila
        pila = new Stack<Carta>(cartas);
    }
}
