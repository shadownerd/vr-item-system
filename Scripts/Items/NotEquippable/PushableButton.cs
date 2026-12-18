using DG.Tweening;
using UnityEngine;

namespace Sahan.Interaction
{
    /// <summary>
    /// Class for handling a pushable button item
    /// </summary>
    public class PushableButton : BaseItem
    {
        [SerializeField] private Transform button;
        [SerializeField] private Transform startPosition;
        [SerializeField] private Transform endPosition;
        [SerializeField] private float moveDuration;
        
        private bool canPush = true;
        
        /// <summary>
        /// Triggered when the use key for this item is pressed
        /// </summary>
        public override void OnItemUseButtonPressed(ItemSlotType itemSlotType)
        {
            base.OnItemUseButtonPressed(itemSlotType);

            if (!canPush)
            {
                return;
            }
            AnimateButton();
        }

        /// <summary>
        /// Animate the button for the use animation
        /// </summary>
        private void AnimateButton()
        {
            canPush = false;
            button.DOMove(endPosition.position, moveDuration).OnComplete(() =>
            {
                button.DOMove(startPosition.position, moveDuration).OnComplete(() =>
                {
                    canPush = true;
                });
            });
        }
    }
}
