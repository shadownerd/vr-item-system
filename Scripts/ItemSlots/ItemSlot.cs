using Sahan.InputSystems;
using UnityEngine;
using UnityEngine.InputSystem;
using InputActionType = Sahan.InputSystems.InputActionType;

namespace Sahan.Interaction
{
    /// <summary>
    /// Class to handle item slots that can equip items
    /// </summary>
    public class ItemSlot : MonoBehaviour
    {
        /// <summary>
        /// Currently equipped item in the slot
        /// </summary>
        public GameObject CurrentEquipedItem => m_CurrentEquipedItem;
        
        /// <summary>
        /// ItemSlotType of this item slot
        /// </summary>
        public ItemSlotType ItemSlotType => itemSlotType;
        
        [SerializeField] private ItemSlotType itemSlotType;
        [SerializeField] private InputActionType primaryUsePressedAction;
        [SerializeField] private InputActionType secondaryUsePressedAction;
        [SerializeField] private Transform itemAttachPoint;
        [SerializeField] private XRItemSlotHandler xrItemSlotHandler;
        
        private GameObject m_CurrentEquipedItem;
        private GameObject m_CurrentHoveringObject;

        private void Start()
        {
            RegisterEvents();
        }

        private void OnDestroy()
        {
            UnRegisterEvents();
        }
        
        /// <summary>
        /// When an item hover entered from the interractors for this item slot
        /// </summary>
        /// <param name="hoveringObject">Currently hovering game object</param>
        public void OnItemHoverStarted(GameObject hoveringObject)
        {
            m_CurrentHoveringObject = hoveringObject;
        }
        
        /// <summary>
        /// When an item hover exited from the interactors for this item slot
        /// </summary>
        /// <param name="hoveringObject">Game object that left the hovering status</param>
        public void OnItemHoverExited(GameObject hoveringObject)
        {
            if (m_CurrentHoveringObject == hoveringObject)
            {
                m_CurrentHoveringObject = null;
            }
        }
        
        /// <summary>
        /// Triggers when the item equip button pressed for this item slot
        /// </summary>
        public void OnItemEquipButtonPressed()
        {
            if (m_CurrentEquipedItem == null)
            {
                EquipItem(m_CurrentHoveringObject);
            }
            else
            {
                ReleaseEquippedItem();
            }
        }
        
        /// <summary>
        /// Unequip the current equipped item from the item slot
        /// </summary>
        /// <param name="isConsumable">Is this an consumable item, will be destroyed upon use</param>
        public void UnEquipCurrentItem(bool isConsumable)
        {
            if (m_CurrentEquipedItem == null)
            {
                return;
            }
            if (isConsumable)
            {
                Destroy(m_CurrentEquipedItem);
            }
            HandleItemReleased();
            m_CurrentEquipedItem = null;
        }
        
        /// <summary>
        /// Register input events for this class
        /// </summary>
        private void RegisterEvents()
        {
            InputManager.Instance.RegisterInputAction(primaryUsePressedAction, OnItemUseButtonPressed, OnItemUseButtonReleased);
            InputManager.Instance.RegisterInputAction(secondaryUsePressedAction, OnItemSecondaryUseButtonPressed);
        }

        /// <summary>
        /// Unregister input events for this class
        /// </summary>
        private void UnRegisterEvents()
        {
            InputManager.Instance.UnRegisterInputAction(primaryUsePressedAction, OnItemUseButtonPressed, OnItemUseButtonReleased);
            InputManager.Instance.UnRegisterInputAction(secondaryUsePressedAction, OnItemSecondaryUseButtonPressed);
        }
        
        /// <summary>
        /// Equip the given item to this slot
        /// </summary>
        /// <param name="itemToEquip">Game object to equip</param>
        private void EquipItem(GameObject itemToEquip)
        {
            if (itemToEquip == null)
            {
                return;
            }
            IUsable usableItem = GetUsableItem(itemToEquip);
            if (usableItem != null && usableItem.IsItemEquippable && !usableItem.IsItemAlreadyEquipped && usableItem.EquippableSlots.Contains(itemSlotType))
            {
                m_CurrentEquipedItem = itemToEquip;
                GetUsableItem(m_CurrentEquipedItem)?.OnItemEquipped();
                HandleItemEquipped();
            }
        }
        
        /// <summary>
        /// Release the currently equipped item
        /// </summary>
        private void ReleaseEquippedItem()
        {
            GetUsableItem(m_CurrentEquipedItem)?.OnItemReleased();
            HandleItemReleased();
            m_CurrentEquipedItem = null;
        }
        
        /// <summary>
        /// Handle the logic for when an item is equipped for the slot
        /// ToDO : Add audio and visual cues for equipping items
        /// </summary>
        private void HandleItemEquipped()
        {
            xrItemSlotHandler.SetXRComponentStatus(false);
            
            m_CurrentEquipedItem.GetComponent<Rigidbody>().isKinematic = true;
            m_CurrentEquipedItem.transform.SetParent(itemAttachPoint);
            m_CurrentEquipedItem.transform.localPosition = Vector3.zero;
            m_CurrentEquipedItem.transform.localRotation = Quaternion.identity;
        }

        /// <summary>
        /// Handle the logic for when an item is released from the slot
        /// ToDO : Add audio and visual cues for equipping items
        /// </summary>
        private void HandleItemReleased()
        {
            xrItemSlotHandler.SetXRComponentStatus(true);
            
            m_CurrentEquipedItem.GetComponent<Rigidbody>().isKinematic = false;
            m_CurrentEquipedItem.transform.SetParent(null);
        }

        /// <summary>
        /// Handles when an item use button pressed
        /// </summary>
        /// <param name="callbackContext">Unity input action callback data</param>
        private void OnItemUseButtonPressed(InputAction.CallbackContext callbackContext)
        {
            if (m_CurrentEquipedItem != null)
            {
                OnItemUsed(m_CurrentEquipedItem, true);
            }
            else
            {
                OnItemUsed(m_CurrentHoveringObject, false);
            }
        }
        
        /// <summary>
        /// Handles when an item secondary use button pressed
        /// </summary>
        /// <param name="callbackContext">Unity input action callback data</param>
        private void OnItemSecondaryUseButtonPressed(InputAction.CallbackContext callbackContext)
        {
            if (m_CurrentEquipedItem != null)
            {
                OnItemSecondaryUsed(m_CurrentEquipedItem, true);
            }
            else
            {
                OnItemSecondaryUsed(m_CurrentHoveringObject, false);
            }
        }

        /// <summary>
        /// Logic for when an item is used
        /// </summary>
        /// <param name="item">Used item</param>
        /// <param name="shouldItemBeEquippable">If the used item should be an equippable item or not</param>
        private void OnItemUsed(GameObject item, bool shouldItemBeEquippable)
        {
            IUsable usableItem = GetUsableItem(item);
            if (usableItem != null && usableItem.IsItemEquippable == shouldItemBeEquippable)
            {
                usableItem.OnItemUseButtonPressed(itemSlotType);
            }
        }
        
        /// <summary>
        /// Logic for when an item is used with secondary use button
        /// </summary>
        /// <param name="item">Used item</param>
        /// <param name="shouldItemBeEquippable">If the used item should be an equippable item or not</param>
        private void OnItemSecondaryUsed(GameObject item, bool shouldItemBeEquippable)
        {
            IUsable usableItem = GetUsableItem(item);
            if (usableItem != null && usableItem.IsItemEquippable == shouldItemBeEquippable)
            {
                usableItem.OnItemSecondaryUseButtonPressed();
            }
        }

        /// <summary>
        /// Logic for when an item use button is released
        /// </summary>
        /// <param name="callbackContext">Unity input action callback data</param>
        private void OnItemUseButtonReleased(InputAction.CallbackContext callbackContext)
        {
            IUsable usableItem = GetUsableItem(m_CurrentEquipedItem);
            if (usableItem != null)
            {
                usableItem.OnItemUseButtonReleased();
            }
        }

        /// <summary>
        /// Get IUsable type component from the given gameobject
        /// </summary>
        /// <returns>IUsable type component</returns>
        /// <param name="item">Game object to check the component for</param>
        private IUsable GetUsableItem(GameObject item)
        {
            if (item == null)
            {
                return null;
            }
            return item.GetComponent<IUsable>();
        }
    }
}
