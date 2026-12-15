using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        MoveItemScript draggedItem = eventData.pointerDrag.GetComponent<MoveItemScript>();
        
        if(draggedItem != null) draggedItem.DropOn(transform);
        
        InventoryManager.instance.AddToInventory(eventData.pointerDrag);
    }
}
