using UnityEngine;

namespace Sahan.Interaction
{
    /// <summary>
    /// Class for handling data for ammo clips
    /// </summary>
    [System.Serializable]
    public class AmmoClipData
    {
        public GameObject bulletPrefab;
        public int availableBulletCount;
    }
}
