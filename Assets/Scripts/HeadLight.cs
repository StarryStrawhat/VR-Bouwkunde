using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
public class HeadLight : MonoBehaviour
{
   public Light characterLight;

    public void SwitchLightEvent(InputAction.CallbackContext context)
    {
        if (context.performed && characterLight != null)
        {
            characterLight.enabled = !characterLight.enabled;
        }
    }
}   