using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Volumen : MonoBehaviour
{
    public Slider slider; // Referencia al componente Slider de la UI para controlar el volumen
    public Image imagenMute; // Referencia a la imagen que se muestra cuando el audio está en silencio

    // Start is called before the first frame update
    void Start()
    {
        // Obtiene el valor del volumen almacenado en PlayerPrefs, si no existe, se establece en 0.5
        slider.value = PlayerPrefs.GetFloat("volumenAudio", 0.5f);

        // Establece el volumen global de audio en el valor del slider
        AudioListener.volume = slider.value;

        // Revisa si el volumen actual es 0 para mostrar la imagen de mute
        RevisarSiEstoyMute();
    }

    // Método llamado cuando el valor del slider cambia
    public void ChangeSlider(float valor)
    {
        // Actualiza el valor del slider
        slider.value = valor;

        // Guarda el nuevo valor del volumen en PlayerPrefs
        PlayerPrefs.SetFloat("volumenAudio", slider.value);

        // Establece el volumen global de audio en el valor del slider
        AudioListener.volume = slider.value;

        // Revisa si el volumen actual es 0 para mostrar la imagen de mute
        RevisarSiEstoyMute();
    }

    // Método para revisar si el volumen está en mute (0)
    public void RevisarSiEstoyMute()
    {
        // Si el valor del slider es 0, habilita la imagen de mute, de lo contrario la deshabilita
        if (slider.value == 0)
        {
            imagenMute.enabled = true;
        }
        else
        {
            imagenMute.enabled = false;
        }
    }
}
