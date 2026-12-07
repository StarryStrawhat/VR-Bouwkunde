using UnityEngine;
using UnityEngine.UI;

public class DisableBtnWhenFar : MonoBehaviour
{
    private Button btnButtonToDisable; // what button
    public GameObject OtherObject; // from what (like the player)
    public float DistanceToDisable; // how far

    private void Start()
    {
        // automatically try to get the button for this script
        if (TryGetComponent(out Button btn))
        {
            btnButtonToDisable = btn;
        } else
        {
            Debug.LogError("No button found");
        }
    }

    void Update()
    {
        // set interactable to
        //      "if distance between other object and button object is smaller than distance to disable it"

        btnButtonToDisable.interactable = Vector3.Distance(transform.position, OtherObject.transform.position) < DistanceToDisable;
    }
}
