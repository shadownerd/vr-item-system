using DG.Tweening;
using UnityEngine;

namespace Sahan.Interaction
{
    /// <summary>
    /// Class for handling a rotatable item
    /// </summary>
    public class RotatableItem : BaseItem
    {
        [SerializeField] private Transform rotatableItem;
        [SerializeField] private Transform startRotation;
        [SerializeField] private Transform endRotation;
        [SerializeField] private float rotationDuration;
        
        private bool isRotated = false;
        private bool canRotate = true;
        
        /// <summary>
        /// Triggered when the use key for this item is pressed
        /// </summary>
        public override void OnItemUseButtonPressed(ItemSlotType itemSlotType)
        {
            base.OnItemUseButtonPressed(itemSlotType);

            if (!canRotate)
            {
                return;
            }
            RotateItem(isRotated ? startRotation : endRotation);
            isRotated = !isRotated;
        }

        /// <summary>
        /// Rotate the item for the given rotation state
        /// </summary>
        /// <param name="endTransform">Rotation to end after the animation</param>
        private void RotateItem(Transform endTransform)
        {
            canRotate = false;
            rotatableItem.DORotateQuaternion(endTransform.rotation, rotationDuration).OnComplete(() =>
            {
                canRotate = true;
            });
        }
    }
}
