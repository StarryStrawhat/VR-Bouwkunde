using UnityEngine;
using UnityEngine.EventSystems;
public class DragNDropLinker : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    public void OnBeginDrag(PointerEventData eventData)
    {
        CluesCanvasManager.Instance.OnBeginDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        CluesCanvasManager.Instance.OnDrag(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        CluesCanvasManager.Instance.OnEndDrag(eventData);
    }
}
