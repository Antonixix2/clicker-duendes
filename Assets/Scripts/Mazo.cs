using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mazo : MonoBehaviour
{
    public Sprite[] cartasSprites; // Array de sprites para las cartas (sin incluir el reverso de la carta)
    public Sprite reversoCarta; // Sprite para el reverso de la carta
    private Stack<ScriptCarta> pilaCartas; // Pila para almacenar las cartas

    void Start()
    {
        CrearMazo(); // Crea el mazo de cartas
        Barajar(); // Baraja el mazo
    }

    // Método para crear el mazo de cartas
    void CrearMazo()
    {
        pilaCartas = new Stack<ScriptCarta>();

        // Arrays para los palos y los nombres de las cartas
        string[] palos = { "Clubs", "Diamantes", "Corazones", "Treboles" };
        string[] nombres = { "As", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };

        // Crea las cartas para cada palo y cada nombre
        for (int p = 0; p < palos.Length; p++)
        {
            for (int n = 0; n < nombres.Length; n++)
            {
                // El valor de la carta es su índice más 1, pero los valores mayores de 10 se establecen en 10
                int valor = (n == 0) ? 1 : (n >= 10) ? 10 : n + 1;

                // Crear GameObject para la carta
                GameObject cartaObj = new GameObject(nombres[n] + " de " + palos[p]);
                cartaObj.transform.SetParent(transform); // Configura el padre del GameObject para mantener la jerarquía
                cartaObj.AddComponent<SpriteRenderer>(); // Añade el componente SpriteRenderer para mostrar la carta

                // Añade el script ScriptCarta al GameObject y configura sus propiedades
                ScriptCarta nuevaCarta = cartaObj.AddComponent<ScriptCarta>();
                nuevaCarta.EstablecerValor(valor);
                nuevaCarta.EstablecerNombre(nombres[n]);
                nuevaCarta.EstablecerPalo(palos[p]);

                // Calcular el índice del sprite basado en el palo y el nombre
                int spriteIndex = p * 13 + n;
                nuevaCarta.EstablecerSprite(cartasSprites[spriteIndex]);

                // Añadir debug log para verificar la asignación de sprites
                Debug.Log($"Asignando sprite {cartasSprites[spriteIndex].name} a la carta {nombres[n]} de {palos[p]} con índice {spriteIndex}");

                nuevaCarta.Ocultar(); // Oculta las cartas inicialmente
                pilaCartas.Push(nuevaCarta); // Añade la carta a la pila
            }
        }
    }

    // Método para barajar el mazo de cartas
    public void Barajar()
    {
        ScriptCarta[] cartasArray = pilaCartas.ToArray();
        for (int i = cartasArray.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            ScriptCarta temp = cartasArray[i];
            cartasArray[i] = cartasArray[j];
            cartasArray[j] = temp;
        }
        pilaCartas = new Stack<ScriptCarta>(cartasArray);
    }

    // Método para repartir una carta del mazo
    public ScriptCarta RepartirCarta()
    {
        if (pilaCartas.Count > 0)
        {
            ScriptCarta carta = pilaCartas.Pop(); // Saca una carta de la pila
            carta.Mostrar(); // Muestra la carta al repartirla
            return carta;
        }
        else
        {
            Debug.LogError("El mazo está vacío");
            return null;
        }
    }

    // Método para obtener el reverso de una carta
    public Sprite ObtenerReversoDeCarta()
    {
        return reversoCarta;
    }
}
