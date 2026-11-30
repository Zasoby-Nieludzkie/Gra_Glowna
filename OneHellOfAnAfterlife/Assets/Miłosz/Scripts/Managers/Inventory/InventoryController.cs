using System;
using Miłosz.Scripts.Managers;
using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryController : MonoBehaviour
{
    
    [SerializeField] private GameObject inventoryPanel;
    
    private InputSystem_Actions _inputActions;
    private bool isOpen =  false;
    

    void Awake()
    {
        inventoryPanel.SetActive(true);
        _inputActions = InputManager.Instance.InputActions;
    }
    
    private void Start()
    {
        inventoryPanel.SetActive(false);
        _inputActions.Player.ToggleInventory.performed += ToggleInventory;
    }

    private void OnDestroy()
    {
        _inputActions.Player.ToggleInventory.performed -= ToggleInventory;
    }

    private void ToggleInventory(InputAction.CallbackContext context)
    {
        isOpen = !isOpen;
        inventoryPanel.SetActive(isOpen);
    }
    
}
