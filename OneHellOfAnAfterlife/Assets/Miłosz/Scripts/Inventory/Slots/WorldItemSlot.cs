using UnityEngine;
using UnityEngine.EventSystems;

public class WorldItemSlot : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        MoveItemScript draggedItem = eventData.pointerDrag.GetComponent<MoveItemScript>();
        
        if(draggedItem != null) draggedItem.DropOn(transform);
        
        InventoryManager.instance.RemoveFromInventory(eventData.pointerDrag);
    }
}
