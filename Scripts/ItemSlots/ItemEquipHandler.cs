using Sahan.InputSystems;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using InputActionType = Sahan.InputSystems.InputActionType;

namespace Sahan.Interaction
{
    /// <summary>
    /// Class for handling item hover events and equip interactions
    /// </summary>
    public class ItemEquipHandler : MonoBehaviour
    {
        [SerializeField] private ItemSlot itemSlotToEquip;
        
        [SerializeField] private InputActionType equipHoveredItemAction;

        private void Start()
        {
            RegisterEvents();
        }

        private void OnDestroy()
        {
            UnRegisterEvents();
        }
        
        /// <summary>
        /// Triggers when the hover enter is triggered from the vr controller
        /// </summary>
        /// <param name="args">Hover enter data</param>
        public void OnHoverEnter(HoverEnterEventArgs args)
        {
            itemSlotToEquip.OnItemHoverStarted(args.interactableObject.transform.gameObject);
        }
        
        /// <summary>
        /// Triggers when the hover exit is triggered from the vr controller
        /// </summary>
        /// <param name="args">Hover exit data</param>
        public void OnHoverExit(HoverExitEventArgs args)
        {
            itemSlotToEquip.OnItemHoverExited(args.interactableObject.transform.gameObject);
        }
        
        /// <summary>
        /// Register item hover events
        /// </summary>
        private void RegisterEvents()
        {
            InputManager.Instance.RegisterInputAction(equipHoveredItemAction, OnItemEquipButtonPressed);
        }

        /// <summary>
        /// Unregister item hover events
        /// </summary>
        private void UnRegisterEvents()
        {
            InputManager.Instance.UnRegisterInputAction(equipHoveredItemAction, OnItemEquipButtonPressed);
        }
        
        /// <summary>
        /// Event for the item equip button pressed events
        /// </summary>
        /// <param name="callbackContext">Unity input action callback</param>
        private void OnItemEquipButtonPressed(InputAction.CallbackContext callbackContext)
        {
            itemSlotToEquip.OnItemEquipButtonPressed();
        }
    }
}
