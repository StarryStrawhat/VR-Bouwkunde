using UnityEngine;

public class GainClue : MonoBehaviour
{
    // What clue 
    public Clue cluePrefab;
    // is it collected?
    bool collected = false;
    // hide anything after collection?
    public GameObject HideAfterTrigger;

    // when something triggers the collection, this runs
    public void ClueTriggered()
    {
        // only collect if not collected yet (ofcourse)
        if (!collected)
        {
            // add the clue to the manager.
            CluesManager.Instance.NewClue(cluePrefab);
            collected = true;

            // if somethign was provided to hide, hide it.
            if (HideAfterTrigger != null)
            {
                HideAfterTrigger.SetActive(false);
            }
        }
    }
}
