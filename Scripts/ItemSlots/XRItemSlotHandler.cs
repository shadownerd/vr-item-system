using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Sahan.Interaction
{
    /// <summary>
    /// Class to handle xr related interactions for item slots
    /// </summary>
    public class XRItemSlotHandler : MonoBehaviour
    {
        [SerializeField] private List<GameObject> xrHandComponents;

        /// <summary>
        /// Enable/Disable any xr related components when the items are equipped/released
        /// </summary>
        public void SetXRComponentStatus(bool status)
        {
            foreach (GameObject xrHandComponent in xrHandComponents)
            {
                xrHandComponent.SetActive(status);
            }
        }
    }
}
