using UnityEngine;
using UnityEngine.EventSystems;

public class SlotDrop : MonoBehaviour, IDropHandler
{
    public int slotIndex;
    public WordPuzzle puzzle;

    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;

        if (dropped != null)
        {
            Draggable draggable = dropped.GetComponent<Draggable>();

            // Placer la lettre sur le slot
            dropped.transform.position = transform.position;

            // Fixer la lettre comme enfant du slot
            dropped.transform.SetParent(transform);

            Debug.Log("Lettre placée : " + draggable.letter + " à la position " + slotIndex);

            // Vérifier si le mot est correct après chaque placement de lettre
            puzzle.CheckWord();
        }
    }
}
