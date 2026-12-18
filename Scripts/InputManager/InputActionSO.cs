using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Sahan.InputSystems
{
    /// <summary>
    /// Scriptable object for custom input actions preset
    /// </summary>
    [CreateAssetMenu(fileName = "DefaultInputActions", menuName = "ScriptableObjects/Input Action Scriptable Object")]
    public class InputActionSO : ScriptableObject
    {
        /// <summary>
        /// List of all the custom input actions
        /// </summary>
        public List<InputActionData> inputActionList;
    }

    /// <summary>
    /// Input action data for a singular custom input action
    /// </summary>
    [System.Serializable]
    public class InputActionData
    {
        /// <summary>
        /// Custom InputActionType enum for the input action
        /// </summary>
        public InputActionType inputActionType;
        
        /// <summary>
        /// Input action reference for the unity input system action
        /// </summary>
        public InputActionReference inputActionReference;
    }
}
