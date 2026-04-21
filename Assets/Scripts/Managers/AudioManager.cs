using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public AudioMixer audioMixer;

    public static AudioManager instance;

    void Awake()
    {
        //Para evitar que hayan dos AudioManager y cause errores
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject); 
        }
    }
   
    public void SetMasterVolume(float value)
    {
        value = Mathf.Clamp(value, 0.0001f, 1f); // Se coloca 0.0001f para así evitar errores con el 0
        audioMixer.SetFloat("MasterVolume", Mathf.Log10(value) * 20); // Se convierte el valor a decibelios para el AudioMixer
        PlayerPrefs.SetFloat("MasterVolume", value); //Se guarda el valor en PlayerPrefs 
    }
    
    public void SetMusicVolume(float value)
    {
        value = Mathf.Clamp(value, 0.0001f, 1f);
        audioMixer.SetFloat("MusicVolume", Mathf.Log10(value) * 20);
        PlayerPrefs.SetFloat("MusicVolume", value);
    }

    public void SetSFXVolume(float value)
    {
        value = Mathf.Clamp(value, 0.0001f, 1f);
        audioMixer.SetFloat("SFXVolume", Mathf.Log10(value) * 20);
        PlayerPrefs.SetFloat("SFXVolume", value);
    }
}
