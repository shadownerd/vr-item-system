using UnityEngine;

namespace Sahan.Interaction
{
    /// <summary>
    /// Class for handling ammo clip item
    /// </summary>
    public class AmmoClip : BaseItem
    {
        [SerializeField] private AmmoClipData ammoClipData;

        /// <summary>
        /// Triggered when the use key for this item is pressed
        /// </summary>
        public override void OnItemUseButtonPressed(ItemSlotType itemSlotType)
        {
            base.OnItemUseButtonPressed(itemSlotType);
            GameObject otherHandItem = ItemSlotManager.Instance.GetOtherHandItem(itemSlotType);
            if (otherHandItem == null)
            {
                return;
            }

            Gun otherHandGunItem = otherHandItem.GetComponent<Gun>();
            if (otherHandGunItem != null)
            {
                otherHandGunItem.ReloadGun(ammoClipData);
                ItemSlotManager.Instance.UnEquipCurrentItem(itemSlotType, true);
            }
        }
    }
}
