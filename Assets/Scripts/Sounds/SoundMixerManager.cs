using UnityEngine;
using UnityEngine.Audio;

public class SoundMixerManager : MonoBehaviour
{
    //reference naar de AudioMixer zodat je deze in je script kunt gebruiken
    [SerializeField] private AudioMixer audioMixer;

    //past Master Volume aan
    public void SetMasterVolume(float level)
    {
        //zorgt dat de waarde van de level aangepast word op de master volume in de audio mixer
        audioMixer.SetFloat("masterVolume", level);
    }

    //past SFX Volume aan
    public void SetSoundFXVolume (float level)
    {
        //zorgt dat de waarde van de level aangepast word op de SFX volume in de audio mixer
        audioMixer.SetFloat("SoundFXVolume", level);
    }

    //past SFX Volume aan
    public void SetMusicVolume (float level)
    {
        //zorgt dat de waarde van de level aangepast word op de music volume in de audio mixer
        audioMixer.SetFloat("musicVolume", level);
    }
}
