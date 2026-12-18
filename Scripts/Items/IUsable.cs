using System.Collections.Generic;

namespace Sahan.Interaction
{
    /// <summary>
    /// Interface for usable item functionalities
    /// </summary>
    public interface IUsable
    {
        /// <summary>
        /// Can this item be equipped
        /// </summary>
        bool IsItemEquippable  { get; }
        
        /// <summary>
        /// Is this item already equipped
        /// </summary>
        bool IsItemAlreadyEquipped  { get; }
        
        /// <summary>
        /// Slots this item can be equipped
        /// </summary>
        List<ItemSlotType> EquippableSlots { get; }

        /// <summary>
        /// Triggered when the use key for this item is pressed
        /// </summary>
        void OnItemUseButtonPressed(ItemSlotType itemSlotType);
        
        /// <summary>
        /// Triggered when the use key for this item is released
        /// </summary>
        void OnItemUseButtonReleased();
        
        /// <summary>
        /// Triggered when this item is equipped
        /// </summary>
        void OnItemEquipped();

        /// <summary>
        /// Called when this item is released from the equipped slot
        /// </summary>
        void OnItemReleased();

        /// <summary>
        /// Triggered when the secondary use key for this item is released
        /// </summary>
        void OnItemSecondaryUseButtonPressed();
    }
}
