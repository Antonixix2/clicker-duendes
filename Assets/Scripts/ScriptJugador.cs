using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScriptJugador : MonoBehaviour
{
    public Mazo mazo; // Referencia al mazo de cartas
    public int monedas = 1000; // Monedas del jugador, comienza con 1000
    public int valorMano = 0; // Valor total de la mano del jugador
    public GameObject[] mano; // Array de GameObjects que representan las cartas en la mano del jugador

    public int cartaIndex = 0; // Índice de la siguiente carta a ser tomada
    List<ScriptCarta> listaDeA = new List<ScriptCarta>(); // Lista para manejar ases en la mano

    // Método para iniciar la mano, tomando dos cartas
    public void EmpezarMano()
    {
        CogerCarta(); // Toma la primera carta
        CogerCarta(); // Toma la segunda carta
    }

    // Método para coger una carta del mazo
    public int CogerCarta()
    {
        // Coge una carta del mazo
        ScriptCarta carta = mazo.RepartirCarta();
        if (carta != null)
        {
            // Obtiene el componente ScriptCarta del GameObject en la mano
            ScriptCarta cartaObj = mano[cartaIndex].GetComponent<ScriptCarta>();

            // Establece las propiedades de la carta
            cartaObj.EstablecerSprite(carta.CogerSprite());
            cartaObj.EstablecerValor(carta.CogerValorCarta());
            cartaObj.EstablecerNombre(carta.CogerNombre());
            cartaObj.EstablecerPalo(carta.CogerPalo());
            cartaObj.Mostrar(); // Muestra la carta

            // Añade el valor de la carta al valor total de la mano
            valorMano += carta.CogerValorCarta();

            // Añade la carta a la lista de ases si su valor es 1
            if (carta.CogerValorCarta() == 1)
            {
                listaDeA.Add(cartaObj);
            }

            comprobarA(); // Comprueba si algún as debe cambiar su valor
            cartaIndex++; // Incrementa el índice de la carta
        }
        return valorMano; // Devuelve el valor total de la mano
    }

    // Método para comprobar si los ases deben cambiar su valor de 1 a 11 o viceversa
    public void comprobarA()
    {
        foreach (ScriptCarta A in listaDeA)
        {
            // Cambia el valor del as a 11 si no se pasa de 21
            if (valorMano + 10 < 22 && A.CogerValorCarta() == 1)
            {
                A.EstablecerValor(11);
                valorMano += 10;
            }
            // Cambia el valor del as a 1 si el valor de la mano se pasa de 21
            else if (valorMano > 21 && A.CogerValorCarta() == 11)
            {
                A.EstablecerValor(1);
                valorMano -= 10;
            }
        }
    }

    // Método para ajustar el número de monedas del jugador
    public void AjustarMonedas(int cantidad)
    {
        monedas += cantidad;
    }

    // Método para obtener el número de monedas del jugador
    public int cogerMonedas()
    {
        return monedas;
    }

    // Método para resetear la mano del jugador
    public void ResetearMano()
    {
        for (int i = 0; i < mano.Length; i++)
        {
            // Obtiene el componente ScriptCarta de cada carta en la mano
            ScriptCarta carta = mano[i].GetComponent<ScriptCarta>();
            carta.ResetearCarta(); // Resetea la carta a su estado inicial
            carta.Ocultar(); // Oculta la carta
        }
        cartaIndex = 0; // Resetea el índice de la carta
        valorMano = 0; // Resetea el valor total de la mano
        listaDeA = new List<ScriptCarta>(); // Resetea la lista de ases
    }
}
