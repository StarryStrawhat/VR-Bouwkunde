using UnityEngine;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    private RectTransform rectTransform;
    public float hoverScale = 1.2f;
    public float animationTime = 0.12f;

    private Vector3 normalScale;
    private Vector3 targetScale;

    
    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        normalScale = rectTransform.localScale;
        targetScale = normalScale;
    }

    // Update is called once per frame
    void Update()
    {
        rectTransform.localScale = Vector3.Lerp(rectTransform.localScale, targetScale, animationTime);
    }


    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = normalScale * hoverScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = normalScale;
    }
}


