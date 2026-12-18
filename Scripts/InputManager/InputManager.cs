using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Sahan.InputSystems
{
    /// <summary>
    /// Custom InputActionType enum for the input action
    /// </summary>
    public class InputManager : MonoBehaviour
    {
        public static InputManager Instance { get; private set; }
        
        [SerializeField] private InputActionSO inputActionPreset;
        
        private void Awake() 
        {
            if (Instance != null && Instance != this) 
            { 
                Destroy(this); 
            } 
            else 
            { 
                Instance = this; 
            } 
        }
        
        /// <summary>
        /// Register the given type of input action type with events
        /// </summary>
        /// <param name="actionType">InputActionType enum to register</param>
        /// <param name="actionPerformed">Event to trigger when the action is performed</param>
        /// <param name="actionCancelled">Event to trigger when the action is cancelled. Can use to detect the button released events</param>
        public void RegisterInputAction(InputActionType actionType, Action<InputAction.CallbackContext> actionPerformed, Action<InputAction.CallbackContext> actionCancelled = null)
        {
            InputActionData actionData = GetActionDataForType(actionType);
            if (actionData != null)
            {
                actionData.inputActionReference.action.performed += actionPerformed;
                if (actionCancelled != null)
                {
                    actionData.inputActionReference.action.canceled += actionCancelled;
                }
            }
        }
        
        /// <summary>
        /// Unregister the given type of input action type with events
        /// </summary>
        /// <param name="actionType">InputActionType enum to register</param>
        /// <param name="actionPerformed">Event to trigger when the action is performed</param>
        /// <param name="actionCancelled">Event to trigger when the action is cancelled. Can use to detect the button released events</param>
        public void UnRegisterInputAction(InputActionType actionType, Action<InputAction.CallbackContext> actionPerformed, Action<InputAction.CallbackContext> actionCancelled = null)
        {
            InputActionData actionData = GetActionDataForType(actionType);
            if (actionData != null)
            {
                actionData.inputActionReference.action.performed -= actionPerformed;
                if (actionCancelled != null)
                {
                    actionData.inputActionReference.action.canceled -= actionCancelled;
                }
            }
        }

        /// <summary>
        /// Get the InputActionData for the given action type
        /// </summary>
        /// <returns>InputActionData for the given action type</returns>
        /// <param name="actionType">InputActionType enum to find the InputActionData for</param>
        private InputActionData GetActionDataForType(InputActionType actionType)
        {
            return inputActionPreset.inputActionList.Find((x) => x.inputActionType == actionType);
        }
    }
}
