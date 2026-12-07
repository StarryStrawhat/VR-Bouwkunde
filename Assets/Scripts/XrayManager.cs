using System;
using System.Collections;
using TMPro;
using TMPro.Examples;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class XrayManager : MonoBehaviour
{
    [Header("X-Ray Booleans")] 
    public bool XrayState = false; //Boolean that controls if X-ray is on or off.
    public bool XrayAllowed = true; //Boolean that controls if the Xray is allowed to be used or not.

    [Header("X-Ray 2.0")] //Array with Objects that swap material.
    public GameObject[] TestCubes;
    //De 2 Materialen waar het object tussen wisselt.
    public Material XrayMaterial;
    public Material VisibleMaterial;

    [Header("Notifications")]
    public GameObject notifBackground; //Background image
    public Color32 notifBackgroundColor; //Color for the background image, will change alpha.
    public TextMeshProUGUI[] notifMessages; //Array with the notification texts.
    public Color32 notifMessagesColor; //Color that will change alpha for texts.
    public Color32 notifMessagesInvis; //Color that's always alpha = 0, to make texts invisible.
    public Coroutine fadeCheck; //Giving the fade coroutine a location so StopCoroutine() can find it.

    [Header("Battery Check")]
    public ItemManager itemManager; //Referencing script for items.
    public bool rechargedMessageSent; //Bool for checking if battery recharge message was sent.

    [Header("Sounds")]
    [SerializeField] private AudioClip XrayActivateClip; //reference to activation sound
    [SerializeField] private AudioClip XrayDeactivateClip; //reference to deactivation sound
    [SerializeField] private AudioClip XrayEmptyClip; //reference to battery empty sound
    private AudioSource audioSource;

    void Start()
    {
        XrayAllowed = true; //To make sure that the boolean is set right at start of game.
        XrayState = false; //To make sure X-Ray is off at start of game.
        rechargedMessageSent = false; //Making sure this is false at start of game.
        notifBackgroundColor.a = 0; //Setting alpha to 0 so background is invisible.
        notifBackground.GetComponent<Image>().color = notifBackgroundColor; //Make sure background of notification is right at start.
        notifMessagesColor.a = 0; //Setting alpha to 0 so messages are invisible.

        foreach (TextMeshProUGUI notifMessage in notifMessages)
        {
            notifMessage.color = notifMessagesColor; //Make sure each notification message is invisible at start.
        }
    }

    private void Update()
    {
        notifBackground.GetComponent<Image>().color = notifBackgroundColor; //Constantly set the color of the background image to notifBackgroundColor so the alpha is updated.
    }

    //This is the function that flips the XrayState boolean when an input is detected.
    public void OnXrayToggle(InputAction.CallbackContext context)
    {
        if (!context.started) //If this isn't the first time you get a signal, stop immidiately. With 1 key input you send more than 1 signal.
            return; //To make sure you toggle the xray once, it stops if it's not the first signal from the input.

        ResetFade(); //Checks if fade coroutine is running, if yes, stop it.

        if (XrayAllowed == true) //Checks if the Xray is allowed to be use, this is true before finding Door Key & after finding Battery.
        {   
            XrayState = !XrayState; //Flips the boolean

            ActivateXray(); //Toggles the xray on/off

            if (itemManager.BatteryFound == true) //If battery is found, set rechargeMessageSent true.
            {
                rechargedMessageSent = true; //This is to make sure the Recharge notification is replaced by on/off notification on input.
            }

            if (XrayState == true)
            {
                SoundFXManager.instance.PlaySoundFXClip(XrayActivateClip, transform, 1f); //plays activation sound
            }
            else
            {
                SoundFXManager.instance.PlaySoundFXClip(XrayDeactivateClip, transform, 1f); //plays deactivation sound
            }
        }
        else //If xray isn't allowed:
        {
            notifMessages[2].GetComponent<TextMeshProUGUI>().color = notifMessagesColor; //Set message of empty batteries active.
            SoundFXManager.instance.PlaySoundFXClip(XrayEmptyClip, transform, 1f); // Play empty sound once when battery empty and using X-ray
        }
        
        fadeCheck = StartCoroutine(FadeNotificationBackground()); //Start to fade out notification background
    }

    public IEnumerator FadeNotificationBackground() //Called in a coroutine so it happens alongside everything else.
    {
        Debug.Log("Coroutine Background STARTED");
        for (notifBackgroundColor.a = 255; notifBackgroundColor.a >= 0; notifBackgroundColor.a -= 5) //Set alpha to 255, it will decrease by 5 until it hits 0.
        {
            notifMessagesColor.a = notifBackgroundColor.a;
            if (notifBackgroundColor.a > 250) //If alpha is greater than 0.98, wait longer before looping, this is to make sure the notification stays for a few seconds.
            {
                Debug.Log("Background:" + notifBackgroundColor.a); //Checking current value.
                ShowNotification();
                yield return new WaitForSecondsRealtime(3f); //Wait 3 seconds before looping
            }
            else
            {
                Debug.Log("Background:" + notifBackgroundColor.a); //Checking current value.
                ShowNotification();
                yield return new WaitForSecondsRealtime(0.1f); //Wait 0.5 seconds before looping.
            }

            if (notifBackgroundColor.a == 0)
            {
                break; //stop the forloop if alpha is 0
            }
                
        }
    }

    public void ShowNotification()
    {        
        if (XrayState == true && itemManager.BatteryFound == false || XrayState == true && rechargedMessageSent == true) //Set "X-Ray ON" to color that changes alpha 
        {
            notifMessages[1].color = notifMessagesInvis; //X-Ray OFF invisible
            notifMessages[3].color = notifMessagesInvis; //X-Ray RECHARGE invisible
            notifMessages[0].color = notifMessagesColor; //X-Ray ON visible
        }
        if (XrayState == false && XrayAllowed == true && itemManager.BatteryFound == false || XrayState == false && rechargedMessageSent == true) //Set "X-Ray OFF" to color that changes alpha
        {                                               //Also only if X-Ray is allowed
            notifMessages[0].color = notifMessagesInvis; //X-Ray ON invisible
            notifMessages[3].color = notifMessagesInvis; //X-Ray RECHARGE invisible
            notifMessages[1].color = notifMessagesColor; //X-Ray OFF visible
        }
        if (XrayAllowed == false) //Set "Battery EMPTY" to color that changes alpha
        {
            notifMessages[2].color = notifMessagesColor; //X-Ray EMPTY visible
            notifMessages[1].color = notifMessagesInvis; //X-Ray OFF invisible
            notifMessages[0].color = notifMessagesInvis; //X-Ray ON invisible
        }
        if (itemManager.BatteryFound == true && rechargedMessageSent == false) //Set "X-Ray RECHARGE" to color that changes alpha
        {
            notifMessages[3].color = notifMessagesColor; //X-Ray RECHARGE visible
            notifMessages[2].color = notifMessagesInvis; //X-Ray EMPTY invisible
        }

    }

    public void ResetFade()
    {
        if (fadeCheck != null) //Checks if fadeCheck is running
        {
            StopCoroutine(fadeCheck); //Stops the fade coroutine
        }
    }

    public void ActivateXray()
    {
        //X-Ray 2.0: 1 Object, wisselt het materiaal van het Object om zodat die doorzichtig wordt.
        //Wisselt het materiaal om.
        SwapMaterial();
    }

    //X-Ray 2.0
    //Checks XrayState, if true, zet het materiaal van geselecteerde Object naar
    // materiaal A, if false, zet materiaal naar materiaal B.
    public void SwapMaterial()
    {
        if (XrayState == true)
        {
            //Kijkt voor elk Object in TestCube Array naar MeshRenderer component, veranderd het materiaal voor elk Object.
            foreach (GameObject TestCube in TestCubes)
            {
                TestCube.GetComponent<MeshRenderer>().material = XrayMaterial;
            }
        }
        else
        {
            //Kijkt voor elk Object in TestCube Array naar MeshRenderer component, veranderd het materiaal voor elk Object.
            foreach (GameObject TestCube in TestCubes)
            {
                TestCube.GetComponent<MeshRenderer>().material = VisibleMaterial;
            }
        }
    }
}
