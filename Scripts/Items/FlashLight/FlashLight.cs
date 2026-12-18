using UnityEngine;

namespace Sahan.Interaction
{
    /// <summary>
    /// Class for handling flashlight item
    /// </summary>
    public class FlashLight : BaseItem
    {
        [SerializeField] private GameObject lightObject;
        [SerializeField] private Renderer flashLightRenderer;
        
        private bool isFlashLightOn = false;
        
        private void Start()
        {
            SetLight();
        }

        /// <summary>
        /// Triggered when the use key for this item is pressed
        /// </summary>
        public override void OnItemUseButtonPressed(ItemSlotType itemSlotType)
        {
            isFlashLightOn = !isFlashLightOn;
            SetLight();
        }

        /// <summary>
        /// Set the visuals for the flash light
        /// </summary>
        private void SetLight()
        {
            lightObject.SetActive(isFlashLightOn);

            if (isFlashLightOn)
            {
                flashLightRenderer.material.EnableKeyword("_EMISSION");
            }
            else
            {
                flashLightRenderer.material.DisableKeyword("_EMISSION");
            }
        }
    }
}
