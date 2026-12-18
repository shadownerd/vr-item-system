using UnityEngine;

namespace Sahan.Interaction
{
    /// <summary>
    /// Class for handling rock item
    /// </summary>
    public class Rock : BaseItem
    {
        [SerializeField] private Rigidbody rockRigidbody;
        [SerializeField] private float throwForce;
        [SerializeField] private ForceMode throwForceMode;

        /// <summary>
        /// Triggered when the use key for this item is pressed
        /// </summary>
        public override void OnItemUseButtonPressed(ItemSlotType itemSlotType)
        {
            base.OnItemUseButtonPressed(itemSlotType);
            ItemSlotManager.Instance.UnEquipCurrentItem(itemSlotType, false);
            rockRigidbody.isKinematic = false;
            rockRigidbody.AddForce(transform.forward * throwForce, throwForceMode);
        }
    }
}
