using UnityEngine;

public class GainClue : MonoBehaviour
{
    public Clue cluePrefab;
    bool collected = false;
    public GameObject HideAfterTrigger;

    public void ClueTriggered()
    {
        if (!collected)
        {
            CluesManager.Instance.NewClue(cluePrefab);
            collected = true;

            if (HideAfterTrigger != null)
            {
                HideAfterTrigger.SetActive(false);
            }
        }
    }
}
