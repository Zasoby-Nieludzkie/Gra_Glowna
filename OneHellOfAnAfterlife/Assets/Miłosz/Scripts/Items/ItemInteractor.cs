using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemInteractor : MonoBehaviour
{
    
    public event Action<GameObject> OnItemEntered;
    public event Action<GameObject> OnItemExited;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Item"))
        {
            OnItemEntered?.Invoke(other.gameObject);
        }
    }
    
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Item"))
        {
            OnItemExited?.Invoke(other.gameObject);
        }
    }
}
