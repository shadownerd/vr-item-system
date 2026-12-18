using System.Collections.Generic;
using UnityEngine;

namespace Sahan.Interaction
{
    /// <summary>
    /// Base class for the items
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class BaseItem : MonoBehaviour, IUsable
    {
        /// <summary>
        /// Can this item be equipped
        /// </summary>
        public bool IsItemEquippable => isItemEquippable;
        
        /// <summary>
        /// Is this item already equipped
        /// </summary>
        public bool IsItemAlreadyEquipped => isItemAlreadyEquipped;
        
        /// <summary>
        /// Slots this item can be equipped
        /// </summary>
        public List<ItemSlotType> EquippableSlots => equippableSlots;

        [SerializeField] private bool isItemEquippable;
        [SerializeField] private List<ItemSlotType> equippableSlots;

        private bool isItemAlreadyEquipped = false;

        /// <summary>
        /// Triggered when the use key for this item is pressed
        /// </summary>
        public virtual void OnItemUseButtonPressed(ItemSlotType itemSlotType)
        {
            //No base class implementations
        }

        /// <summary>
        /// Triggered when the use key for this item is released
        /// </summary>
        public virtual void OnItemUseButtonReleased()
        {
            //No base class implementations
        }

        /// <summary>
        /// Triggered when this item is equipped
        /// </summary>
        public virtual void OnItemEquipped()
        {
            isItemAlreadyEquipped = true;
        }

        /// <summary>
        /// Called when this item is released from the equipped slot
        /// </summary>
        public virtual void OnItemReleased()
        {
            isItemAlreadyEquipped = false;
        }
        
        /// <summary>
        /// Triggered when the secondary use key for this item is released
        /// </summary>
        public virtual void OnItemSecondaryUseButtonPressed()
        {
            //No base class implementations
        }
    }
}
