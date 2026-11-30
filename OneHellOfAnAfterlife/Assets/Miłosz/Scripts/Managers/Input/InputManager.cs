using UnityEngine;

namespace Miłosz.Scripts.Managers
{
    public class InputManager :  MonoBehaviour
    {
        public static InputManager Instance { get; private set; }
        
        public InputSystem_Actions InputActions { get; private set; }
        
        private void Awake()
        {
            Instance = this;
            InputActions = new InputSystem_Actions();
            InputActions.Player.Enable();
        }
    }
}