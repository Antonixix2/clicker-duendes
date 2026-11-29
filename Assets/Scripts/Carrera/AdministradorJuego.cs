using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class AdministradorJuego : MonoBehaviour
{
    public GameObject dragonPrefab; // Prefab del Dragón
    public GameObject fenixPrefab; // Prefab del Fénix
    private Dragon dragon; // Instancia del Dragón
    private Fenix fenix; // Instancia del Fénix
    public static bool juegoTerminado; // Indica si el juego ha terminado
    public ControladorTablero controladorTablero; // Referencia al controlador del tablero
    
    public Text ganadorTexto;
    public Text posicionDragonTexto;
    public Text posicionFenixTexto;
    public Text creditoTexto;
    public Text apuestaActualTexto;

    public Button botonIniciarCarrera;
    public Button botonVolver; 
    public Button botonApostarDragon;
    public Button botonApostarFenix; 
    public Button botonReiniciar;

    private string apuesta = ""; // Animal al que se ha apostado
    private static int credito = 100; // Créditos iniciales
    private int apuestaCantidad = 0; // Cantidad de la apuesta actual

    void Start()
    {
        // Comprobar si venimos de la escena Clicker y reiniciar los créditos
        if (PlayerPrefs.GetInt("VolverDeClicker", 0) == 1)
        {
            ReiniciarCreditos();
            PlayerPrefs.SetInt("VolverDeClicker", 0);
        }

        // Asignar listeners a los botones
        if (botonIniciarCarrera != null) botonIniciarCarrera.onClick.AddListener(IniciarCarrera);
        if (botonVolver != null) botonVolver.onClick.AddListener(Volver);
        if (botonApostarDragon != null) botonApostarDragon.onClick.AddListener(() => Apostar("Dragon"));
        if (botonApostarFenix != null) botonApostarFenix.onClick.AddListener(() => Apostar("Fenix"));
        if (botonReiniciar != null) botonReiniciar.onClick.AddListener(Reiniciar);

        // Inicializar textos de UI
        ganadorTexto.text = "";
        posicionDragonTexto.text = "Dragón: 1";
        posicionFenixTexto.text = "Fénix: 1";
        ActualizarCreditoTexto();
        ActualizarApuestaTexto();

        // Ocultar el botón de reiniciar al inicio y habilitar botones de apostar
        botonReiniciar.gameObject.SetActive(false);
        SetApostarBotonesInteractables(true);
    }

    // Método para iniciar la carrera
    void IniciarCarrera()
    {
        if (apuesta == "")
        {
            Debug.Log("Debes hacer una apuesta antes de iniciar la carrera.");
            return;
        }

        StartCoroutine(IniciarJuegoConEspera());
        if (botonIniciarCarrera != null) botonIniciarCarrera.interactable = false;
        SetApostarBotonesInteractables(false);
        if (botonVolver != null) botonVolver.interactable = false;
    }

    // Método para volver a la escena Clicker
    void Volver()
    {
        // Guardar los créditos en PlayerPrefs
        PlayerPrefs.SetInt("Creditos", credito);
        // Marcar que volvemos de la escena Clicker
        PlayerPrefs.SetInt("VolverDeClicker", 1);

        // Volver a la escena Clicker
        SceneManager.LoadScene("Clicker");
    }

    // Método para reiniciar la carrera
    void Reiniciar()
    {
        juegoTerminado = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Método para apostar
    void Apostar(string animal)
    {
        int cantidadApuesta = 10; // Cantidad de la apuesta por defecto

        if (credito < cantidadApuesta)
        {
            Debug.Log("No tienes suficientes créditos para apostar.");
            return;
        }

        if (apuesta != "" && apuesta != animal)
        {
            Debug.Log("Ya has apostado al " + apuesta + ". No puedes cambiar tu apuesta.");
            return;
        }

        apuesta = animal;
        apuestaCantidad += cantidadApuesta;
        credito -= cantidadApuesta; // Deduce la cantidad de la apuesta del crédito
        ActualizarCreditoTexto();
        ActualizarApuestaTexto();
        Debug.Log("Apostaste al " + animal + " una cantidad de " + cantidadApuesta + " monedas. Apuesta total: " + apuestaCantidad);
    }

    // Método para actualizar el texto de créditos
    void ActualizarCreditoTexto()
    {
        if (creditoTexto != null)
        {
            creditoTexto.text = "Créditos: " + credito;
        }
        else
        {
            Debug.LogWarning("creditoTexto no está asignado.");
        }
    }

    // Método para actualizar el texto de la apuesta
    void ActualizarApuestaTexto()
    {
        if (apuestaActualTexto != null)
        {
            apuestaActualTexto.text = "Apuesta actual: " + apuestaCantidad + " en " + (apuesta != "" ? apuesta : "Ninguna");
        }
        else
        {
            Debug.LogWarning("apuestaActualTexto no está asignado.");
        }
    }

    // Corrutina para iniciar el juego con una espera
    IEnumerator IniciarJuegoConEspera()
    {
        yield return new WaitUntil(() => controladorTablero.posicionesCasillas.Count > 0);

        if (controladorTablero.posicionesCasillas.Count == 0)
        {
            Debug.LogError("Las posiciones de las casillas no se han inicializado.");
            yield break;
        }

        Vector3 posicionInicial = controladorTablero.posicionesCasillas[0];
        Debug.Log("Posición inicial de la primera casilla: " + posicionInicial);

        // Instanciar los prefabs del Dragón y el Fénix
        GameObject dragonGO = Instantiate(dragonPrefab, posicionInicial + new Vector3(0, 0, -1), Quaternion.identity);
        GameObject fenixGO = Instantiate(fenixPrefab, posicionInicial + new Vector3(1, 0, -1), Quaternion.identity);

        Debug.Log("Dragon instanciado en: " + (posicionInicial + new Vector3(0, 0, -1)));
        Debug.Log("Fenix instanciado en: " + (posicionInicial + new Vector3(1, 0, -1)));

        // Obtener referencias a los scripts de Dragón y Fénix
        dragon = dragonGO.GetComponent<Dragon>();
        fenix = fenixGO.GetComponent<Fenix>();

        // Inicializar los scripts de Dragón y Fénix
        dragon.Inicializar(controladorTablero);
        fenix.Inicializar(controladorTablero);

        // Inicializar textos de UI
        ganadorTexto.text = "";
        posicionDragonTexto.text = "Dragón: 1";
        posicionFenixTexto.text = "Fénix: 1";
        Debug.Log("Texto del ganador inicializado: " + ganadorTexto.text);

        juegoTerminado = false;

        // Iniciar la corrutina para controlar el juego
        StartCoroutine(ControlarJuego());
    }

    // Corrutina para controlar el juego
    IEnumerator ControlarJuego()
    {
        while (!juegoTerminado)
        {
            // Movimiento del Dragón
            dragon.Correr();
            posicionDragonTexto.text = $"Dragón: {dragon.posicionActual + 1}";

            // Verificar si el Dragón ha ganado
            if (dragon.posicionActual >= 29)
            {
                Debug.Log("¡El Dragón ha ganado!");
                ganadorTexto.text = "¡El Dragón ha ganado!";
                Debug.Log("Texto del ganador actualizado: " + ganadorTexto.text);
                if (apuesta == "Dragon")
                {
                    Debug.Log("¡Has ganado la apuesta!");
                    credito += apuestaCantidad * 2; // Ganancia de la apuesta
                    ActualizarCreditoTexto();
                }
                else
                {
                    Debug.Log("Has perdido la apuesta");
                }
                juegoTerminado = true;
                break;
            }

            // Movimiento del Fénix
            fenix.Volar();
            posicionFenixTexto.text = $"Fénix: {fenix.posicionActual + 1}";

            // Verificar si el Fénix ha ganado
            if (fenix.posicionActual >= 29)
            {
                Debug.Log("¡El Fénix ha ganado!");
                ganadorTexto.text = "¡El Fénix ha ganado!";
                Debug.Log("Texto del ganador actualizado: " + ganadorTexto.text);
                if (apuesta == "Fenix")
                {
                    Debug.Log("¡Has ganado la apuesta!");
                    credito += apuestaCantidad * 2; // Ganancia de la apuesta
                    ActualizarCreditoTexto();
                }
                else
                {
                    Debug.Log("Has perdido la apuesta");
                }
                juegoTerminado = true;
                break;
            }

            yield return new WaitForSeconds(1);
        }

        // Mostrar el botón de reiniciar cuando la carrera termine
        botonReiniciar.gameObject.SetActive(true);
        // Deshabilitar botones de apostar
        SetApostarBotonesInteractables(false);
    }

    // Método para habilitar o deshabilitar los botones de apostar
    void SetApostarBotonesInteractables(bool state)
    {
        if (botonApostarDragon != null) botonApostarDragon.interactable = state;
        if (botonApostarFenix != null) botonApostarFenix.interactable = state;
    }

    // Método para reiniciar los créditos
    void ReiniciarCreditos()
    {
        credito = 100; // Reiniciar los créditos al valor inicial
        ActualizarCreditoTexto();
    }
}
