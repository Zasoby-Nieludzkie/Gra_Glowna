using Unity.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class MoveItemScript : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private CanvasGroup _canvasGroup;
    
    private Transform _grandParent;
    private Transform _parent;
    private Vector3 _oldPosition;
    
    private bool _wasDropped;
    
    void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    void Start()
    {
        _grandParent = transform.parent.parent;
        _parent =  transform.parent;
    }
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        _oldPosition = transform.position;
        
        transform.SetParent(_grandParent);
        transform.SetAsLastSibling();

        _wasDropped = false;
        
        _canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _canvasGroup.blocksRaycasts = true;

        if (!_wasDropped)
        {
            transform.SetParent(_parent);
            transform.SetAsLastSibling();
            
            transform.position = _oldPosition;
        }
        
        _wasDropped = true;
    }

    public void DropOn(Transform targetSlot)
    {
        transform.SetParent(targetSlot);
        transform.SetAsLastSibling();
        
        _parent = targetSlot;
        _oldPosition = transform.position;
        
        _wasDropped = true;
    }
}
