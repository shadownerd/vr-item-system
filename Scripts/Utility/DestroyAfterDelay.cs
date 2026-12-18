using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Sahan.Util
{
    /// <summary>
    /// Handle destroying the attached game objects after a delay
    /// </summary>
    public class DestroyAfterDelay : MonoBehaviour
    {
        [SerializeField] private float delay;
        
        private void Start()
        {
            Destroy(this.gameObject, delay);
        }
    }
}