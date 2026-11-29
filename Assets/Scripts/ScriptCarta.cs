using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScriptCarta : MonoBehaviour
{
    public int valor; // Valor de la carta (1-11)
    public string nombre; // Nombre de la carta (As, 2, 3, ..., K)
    public string palo; // Palo de la carta (Corazones, Diamantes, Tréboles, Picas)
    public Sprite sprite; // Sprite de la carta

    private SpriteRenderer spriteRenderer; // Referencia al componente SpriteRenderer

    // Método llamado al inicializar el objeto
    void Awake()
    {
        // Obtiene el componente SpriteRenderer al iniciar
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Método para obtener el valor de la carta
    public int CogerValorCarta()
    {
        return valor;
    }

    // Método para establecer el valor de la carta
    public void EstablecerValor(int nuevoValor)
    {
        valor = nuevoValor;
    }

    // Método para obtener el nombre de la carta
    public string CogerNombre()
    {
        return nombre;
    }

    // Método para establecer el nombre de la carta
    public void EstablecerNombre(string nuevoNombre)
    {
        nombre = nuevoNombre;
    }

    // Método para obtener el palo de la carta
    public string CogerPalo()
    {
        return palo;
    }

    // Método para establecer el palo de la carta
    public void EstablecerPalo(string nuevoPalo)
    {
        palo = nuevoPalo;
    }

    // Método para obtener el sprite de la carta
    public Sprite CogerSprite()
    {
        return sprite;
    }

    // Método para establecer el sprite de la carta
    public void EstablecerSprite(Sprite nuevoSprite)
    {
        sprite = nuevoSprite;
        spriteRenderer.sprite = nuevoSprite; // Actualiza el sprite en el SpriteRenderer
    }

    // Método para mostrar la carta (activar el SpriteRenderer)
    public void Mostrar()
    {
        spriteRenderer.enabled = true;
    }

    // Método para ocultar la carta (desactivar el SpriteRenderer)
    public void Ocultar()
    {
        spriteRenderer.enabled = false;
    }

    // Método para resetear la carta a su estado inicial
    public void ResetearCarta()
    {
        // Obtiene el sprite del reverso de la carta del mazo
        Sprite reverso = GameObject.Find("Mazo").GetComponent<Mazo>().ObtenerReversoDeCarta();
        spriteRenderer.sprite = reverso; // Establece el sprite al reverso
        valor = 0; // Resetea el valor de la carta
        nombre = ""; // Resetea el nombre de la carta
        palo = ""; // Resetea el palo de la carta
        sprite = reverso; // Establece el sprite al reverso
    }
}
