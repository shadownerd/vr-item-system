using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Sahan.Interaction
{
    /// <summary>
    /// Handles interactions between different item slots
    /// </summary>
    public class ItemSlotManager : MonoBehaviour
    {
        public static ItemSlotManager Instance { get; private set; }
        
        [SerializeField] private List<ItemSlot> itemSlots;
        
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
        /// Get the equipped item in the other hand for the given ItemSlotType
        /// </summary>
        /// <returns>The game object equipped in the other hand</returns>
        /// <param name="currentHand">Current hand item slot type</param>
        public GameObject GetOtherHandItem(ItemSlotType currentHand)
        {
            return currentHand == ItemSlotType.LeftHand ? 
                FindItemSlotByType(ItemSlotType.RightHand).CurrentEquipedItem : 
                FindItemSlotByType(ItemSlotType.LeftHand).CurrentEquipedItem;
        }
        
        /// <summary>
        /// Unequip the item in the given slot type
        /// </summary>
        /// <param name="itemSlotType">ItemSlotType to unequip from</param>
        /// <param name="isConsumable">Is the item consumable</param>
        public void UnEquipCurrentItem(ItemSlotType itemSlotType, bool isConsumable)
        {
            ItemSlot itemSlot = FindItemSlotByType(itemSlotType);
            itemSlot.UnEquipCurrentItem(isConsumable);
        }

        /// <summary>
        /// Find the item slot by given ItemSlotType
        /// </summary>
        /// <returns>An ItemSlot that matches the given ItemSlotType</returns>
        /// <param name="itemSlotType">ItemSlotType to find the ItemSlot</param>
        private ItemSlot FindItemSlotByType(ItemSlotType itemSlotType)
        {
            return itemSlots.Find((x) => x.ItemSlotType == itemSlotType);
        }
    }
}
