using System.ComponentModel.Design.Serialization;
using UnityEngine;

public class SoundFXManager : MonoBehaviour
{
    //references zodat je dit kunt gebruiken in je script
    public static SoundFXManager instance;
    [SerializeField] private AudioSource soundFXObject;

    private void Awake()
    {
        //checkt of de instance al toegewezen is
        if (instance == null)
        {
            //zo niet dan slaat het op in 'this' om een singleton pattern te implementeren
            instance = this;
        }
    }


    public void PlaySoundFXClip(AudioClip audioClip, Transform spawnTransform, float volume)
    {
        if (audioClip == null) return;

        //checkt of welke audio sources bestaan
        foreach (AudioSource activeSource in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
        {
            //Zorgt dat er geen nieuwe audio van dezelfde sound wordt afgespeeld als die als bestaat
            if (activeSource.isPlaying && activeSource.clip != null && activeSource.clip.name == audioClip.name)
            {
                //geeft niks terug als er al een audio bestaat
                return;
            }
        }

        //spawns gameobject
        AudioSource audioSource = Instantiate(soundFXObject, spawnTransform.position, Quaternion.identity);

        //Wijst de audioClip toe
        audioSource.clip = audioClip;

        //wijst de volume toe
        audioSource.volume = volume;

        //speelt de audio
        audioSource.Play();

        //Haalt de lengte van de audio op
        float clipLength = audioSource.clip.length;

        //verwijdert de clip nadat het afgespeeld is
        Destroy(audioSource.gameObject, clipLength);
    }
}

