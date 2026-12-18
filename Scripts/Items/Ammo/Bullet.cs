using UnityEngine;

namespace Sahan.Interaction
{
    /// <summary>
    /// Class for handling bullet hit events
    /// </summary>
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private GameObject hitParticle;
        
        private void OnCollisionEnter(Collision collision)
        {
            // TODO : Replace with a object pooling system for better performance
            Instantiate(hitParticle, transform.position, Quaternion.identity);
            Destroy(this.gameObject); 
        }
    }
}
