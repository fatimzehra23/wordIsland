using UnityEngine;
using UnityEngine.EventSystems;

public class Draggable : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;

    public string letter;

    [HideInInspector] public Vector3 startPosition { get; private set; }
    [HideInInspector] public Transform originalParent { get; private set; }

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        startPosition = transform.position;
        originalParent = transform.parent;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;

        // Si l'objet n'a pas été correctement drop dans un slot, on le remet à sa position d'origine
        if (transform.parent == originalParent)
        {
            rectTransform.position = startPosition;
        }
    }

    public void ResetPosition()
    {
        transform.SetParent(originalParent); // Pour être sûr que le parent soit aussi restauré
        rectTransform.position = startPosition;
    }
}
