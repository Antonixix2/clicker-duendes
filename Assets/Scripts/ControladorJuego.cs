using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // Agrega esta línea para gestionar las escenas

public class ControladorJuego : MonoBehaviour
{
    public ScriptJugador Jugador; // Referencia al script del jugador
    public ScriptJugador Dealer; // Referencia al script del dealer

    // Botones de la UI
    public Button repartirBoton;
    public Button pedirCartaBoton;
    public Button plantarseBoton;
    public Button apostarBoton;
    public Button volverBoton; // Botón para volver al Clicker

    // Textos de la UI
    public Text monedasTexto;
    public Text manoTexto;
    public Text apuestaTexto;
    public Text manoDealerTexto;
    public Text plantarseBotonTexto;
    public Text ganarperderTexto;
    private int plantarseClicks = 0; // Contador de clicks en el botón de plantarse

    public GameObject escondeCartas; // Objeto que oculta las cartas del dealer
    int apuesta = 0; // Valor de la apuesta actual

    // Método llamado al iniciar la escena
    void Start()
    {
        // Verificar referencias
        if (Jugador == null) Debug.LogError("Falta la referencia a Jugador en el script ControladorJuego.");
        if (Dealer == null) Debug.LogError("Falta la referencia a Dealer en el script ControladorJuego.");
        if (repartirBoton == null) Debug.LogError("Falta la referencia a repartirBoton en el script ControladorJuego.");
        if (pedirCartaBoton == null) Debug.LogError("Falta la referencia a pedirCartaBoton en el script ControladorJuego.");
        if (plantarseBoton == null) Debug.LogError("Falta la referencia a plantarseBoton en el script ControladorJuego.");
        if (apostarBoton == null) Debug.LogError("Falta la referencia a apostarBoton en el script ControladorJuego.");
        if (volverBoton == null) Debug.LogError("Falta la referencia a volverBoton en el script ControladorJuego.");
        if (monedasTexto == null) Debug.LogError("Falta la referencia a monedasTexto en el script ControladorJuego.");
        if (manoTexto == null) Debug.LogError("Falta la referencia a manoTexto en el script ControladorJuego.");
        if (apuestaTexto == null) Debug.LogError("Falta la referencia a apuestaTexto en el script ControladorJuego.");
        if (manoDealerTexto == null) Debug.LogError("Falta la referencia a manoDealerTexto en el script ControladorJuego.");
        if (plantarseBotonTexto == null) Debug.LogError("Falta la referencia a plantarseBotonTexto en el script ControladorJuego.");
        if (ganarperderTexto == null) Debug.LogError("Falta la referencia a ganarperderTexto en el script ControladorJuego.");
        if (escondeCartas == null) Debug.LogError("Falta la referencia a escondeCartas en el script ControladorJuego.");

        // Verificar si alguna referencia es nula y detener el método Start si es así
        if (Jugador == null || Dealer == null || repartirBoton == null || pedirCartaBoton == null ||
            plantarseBoton == null || apostarBoton == null || volverBoton == null || monedasTexto == null ||
            manoTexto == null || apuestaTexto == null || manoDealerTexto == null || plantarseBotonTexto == null ||
            ganarperderTexto == null || escondeCartas == null)
        {
            return;
        }

        // Asignar los métodos a los eventos de los botones
        repartirBoton.onClick.AddListener(repartirPulsado);
        pedirCartaBoton.onClick.AddListener(pedirCartaPulsado);
        plantarseBoton.onClick.AddListener(plantarsePulsado);
        apostarBoton.onClick.AddListener(ApuestaClick);
        volverBoton.onClick.AddListener(VolverAClicker); // Asigna el método al botón de volver
    }

    // Método para manejar el evento de pulsar el botón de repartir
    private void repartirPulsado()
    {
        // Reinicia las manos del jugador y del dealer
        Jugador.ResetearMano();
        Dealer.ResetearMano();
        ganarperderTexto.gameObject.SetActive(false); // Oculta el texto de resultado
        manoDealerTexto.gameObject.SetActive(false); // Oculta el texto de la mano del dealer

        // Baraja el mazo y reparte las cartas
        GameObject.Find("Mazo").GetComponent<Mazo>().Barajar();
        Jugador.EmpezarMano();
        Dealer.EmpezarMano();

        // Actualiza los textos de la mano del jugador y del dealer
        manoTexto.text = "Mano: " + Jugador.valorMano.ToString();
        manoDealerTexto.text = "Mano: " + Dealer.valorMano.ToString();

        // Muestra la carta oculta del dealer y actualiza los botones
        escondeCartas.GetComponent<Renderer>().enabled = true;
        repartirBoton.gameObject.SetActive(false);
        pedirCartaBoton.gameObject.SetActive(true);
        plantarseBoton.gameObject.SetActive(true);
        plantarseBotonTexto.text = "Plantarse";

        // Ajusta la apuesta inicial
        apuesta = 40;
        apuestaTexto.text = apuesta.ToString();
        Jugador.AjustarMonedas(-20);
        monedasTexto.text = Jugador.cogerMonedas().ToString();
    }

    // Método para manejar el evento de pulsar el botón de pedir carta
    private void pedirCartaPulsado()
    {
        // Si el jugador puede coger más cartas
        if (Jugador.cartaIndex <= 10)
        {
            Jugador.CogerCarta();
            manoTexto.text = "Mano: " + Jugador.valorMano.ToString();

            // Si el valor de la mano del jugador es mayor a 20, termina la ronda
            if (Jugador.valorMano > 20) FinRonda();
        }
    }

    // Método para manejar el evento de pulsar el botón de plantarse
    private void plantarsePulsado()
    {
        plantarseClicks++;
        if (plantarseClicks > 1) FinRonda(); // Si el jugador ha clicado plantarse dos veces, termina la ronda
        PedirCartaDealer(); // El dealer coge cartas
        plantarseBotonTexto.text = "Call"; // Cambia el texto del botón de plantarse a "Call"
    }

    // Método para manejar las acciones del dealer
    private void PedirCartaDealer()
    {
        // El dealer coge cartas hasta que el valor de su mano sea al menos 16
        while (Dealer.valorMano < 16 && Dealer.cartaIndex < 10)
        {
            Dealer.CogerCarta();
            manoDealerTexto.text = "Mano: " + Dealer.valorMano.ToString();

            // Si el valor de la mano del dealer es mayor a 20, termina la ronda
            if (Dealer.valorMano > 20) FinRonda();
        }
    }

    // Método para finalizar la ronda y determinar el ganador
    public void FinRonda()
    {
        // Verifica si el jugador o el dealer se pasan de 21 o si tienen exactamente 21
        bool jugadorPasa21 = Jugador.valorMano > 21;
        bool dealerPasa21 = Dealer.valorMano > 21;
        bool jugador21 = Jugador.valorMano == 21;
        bool dealer21 = Dealer.valorMano == 21;

        // Si ninguno se ha plantado o no ha llegado a 21, no termina la ronda
        if (plantarseClicks < 2 && !jugadorPasa21 && !dealerPasa21 && !jugador21 && !dealer21) return;

        bool finRonda = true;

        // Determina el resultado de la ronda
        if (jugadorPasa21 && dealerPasa21)
        {
            ganarperderTexto.text = "Se devuelven las apuestas";
            Jugador.AjustarMonedas(apuesta / 2);
        }
        else if (jugadorPasa21 || (!dealerPasa21 && Dealer.valorMano > Jugador.valorMano))
        {
            ganarperderTexto.text = "La casa gana";
        }
        else if (dealerPasa21 || Jugador.valorMano > Dealer.valorMano)
        {
            ganarperderTexto.text = "Ganaste!!!";
            Jugador.AjustarMonedas(apuesta);
        }
        else if (Jugador.valorMano == Dealer.valorMano)
        {
            ganarperderTexto.text = "Empate, se te devolvera el dinero";
            Jugador.AjustarMonedas(apuesta / 2);
        }
        else
        {
            finRonda = false;
        }

        // Si la ronda ha terminado, actualiza los botones y muestra el resultado
        if (finRonda)
        {
            pedirCartaBoton.gameObject.SetActive(false);
            plantarseBoton.gameObject.SetActive(false);
            repartirBoton.gameObject.SetActive(true);
            ganarperderTexto.gameObject.SetActive(true);
            manoDealerTexto.gameObject.SetActive(true);
            escondeCartas.GetComponent<Renderer>().enabled = false;
            monedasTexto.text = Jugador.monedas.ToString();
            plantarseClicks = 0;
        }
    }

    // Método para ajustar la apuesta del jugador
    void ApuestaClick()
    {
        Text nuevaApuesta = apostarBoton.GetComponentInChildren<Text>();
        int intApuesta = int.Parse(nuevaApuesta.text);
        Jugador.AjustarMonedas(-intApuesta);
        monedasTexto.text = Jugador.cogerMonedas().ToString();
        apuesta += (intApuesta * 2);
        apuestaTexto.text = "Apuesta: " + apuesta.ToString();
    }

    // Método para volver a la escena Clicker
    public void VolverAClicker()
    {
        // Guardar las monedas del jugador en PlayerPrefs
        PlayerPrefs.SetFloat("MonedasGanadasBlackjack", Jugador.monedas);
        PlayerPrefs.Save();

        // Cambiar a la escena Clicker
        SceneManager.LoadScene("Clicker");
    }
}
