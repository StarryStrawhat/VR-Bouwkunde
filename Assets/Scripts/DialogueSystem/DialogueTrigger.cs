using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueTrigger : MonoBehaviour
{
    //References naar andere gameobjecten/script/inputs zodat je ze kunt gebruiken in je script
    [SerializeField] private DialogueUI dialogueUI;
    [SerializeField] private DialogueObject dialogue;
    [SerializeField] private InputActionReference nextDialogueAction;
    //Boolean die checkt of de speler in of uit het veld zit
    bool player_detection = false;
    //Boolean die checkt of de speler geïnteract heeft met de NPC
    bool hasInteracted = false;

   
    void Update()
    {
        // Checkt of de player in het veld van de dialogue zit en Spatie wordt ingedrukt
       
    }

    public void TriggerDialogue(InputAction.CallbackContext context)
    {
        if (!context.started) //If this isn't the first time you get a signal, stop immidiately. With 1 key input you send more than 1 signal.
            return; //To make sure you toggle the xray once, it stops if it's not the first signal from the input.

        if (player_detection && !hasInteracted)
        {
            Debug.Log("NEXTDIALOGUE ACTION PRESSED");
            //Regelt dat er met de NPC is geïnteract
            hasInteracted = true;
            //Vertoont de dialogue
            dialogueUI.ShowDialogue(dialogue);
        }
    }


    //valideert dat de speler in het veld van de dialogue zit
    private void OnTriggerEnter(Collider other)
    {
        //checkt of er iets collides met de collider en schrijft stukje tekst in de console
        Debug.Log("Checking...");
        //als de inkomende collider de tag player heeft, gaat player detection aan en returned dit in de console
        if (other.CompareTag("Player")) 
        {
            player_detection = true;
            Debug.Log("Player detected!!!");
        }
    }

    
    private void OnTriggerExit(Collider other)
    {
        //De dialogue box sluit als de collider met de player tag het veld verlaat
        if (other.CompareTag("Player"))
        {
            player_detection = false;
        }
    }
}