using System.Collections.Generic;
using UnityEngine;

namespace Sahan.Interaction
{
    /// <summary>
    /// Class for handling gun item
    /// </summary>
    public class Gun : BaseItem
    {
        [SerializeField] private float weaponFireRate;
        [SerializeField] private List<GunFireMode> availableFireModes;
        
        [SerializeField] private Transform bulletSpawnPoint;
        [SerializeField] private float bulletSpeed;
        
        [SerializeField] private AmmoClipData initialAmmoClipData;
        
        private float currentFireCooldown;
        private bool m_IsGunFired = false;
        private bool m_IsShooting = false;
        
        private AmmoClipData currentAmmoClipData;
        private int currentFireModeID = 0;
        
        private void Start()
        {
            ReloadGun(initialAmmoClipData);
        }

        private void Update()
        {
            if (m_IsShooting)
            {
                if (currentFireCooldown <= 0)
                {
                    Shoot();
                }
                currentFireCooldown -= Time.deltaTime;
            }
        }

        /// <summary>
        /// Triggered when the use key for this item is pressed
        /// </summary>
        public override void OnItemUseButtonPressed(ItemSlotType itemSlotType)
        {
            base.OnItemUseButtonPressed(itemSlotType);
            m_IsShooting = true;
        }
        
        /// <summary>
        /// Triggered when the use key for this item is released
        /// </summary>
        public override void OnItemUseButtonReleased()
        {
            base.OnItemUseButtonReleased();
            m_IsShooting = false;
        }
        
        /// <summary>
        /// Called when this item is released from the equipped slot
        /// </summary>
        public override void OnItemReleased()
        {
            base.OnItemReleased();
            m_IsShooting = false;
        }
        
        /// <summary>
        /// Triggered when the secondary use key for this item is released
        /// </summary>
        public override void OnItemSecondaryUseButtonPressed()
        {
            ToggleFireMode();
        }
        
        /// <summary>
        /// Reload the gun with the given ammo clip data
        /// </summary>
        /// <param name="ammoClipData">Ammo clip data to use for reloading</param>
        public void ReloadGun(AmmoClipData ammoClipData)
        {
            //Instantiate a new ammo clip object here if want to save the remaining ammo on the gun
            currentAmmoClipData = ammoClipData;
        }

        /// <summary>
        /// Shoot a single bullet
        /// </summary>
        private void Shoot()
        {
            if (currentAmmoClipData.availableBulletCount > 0)
            {
                GameObject bullet = Instantiate(currentAmmoClipData.bulletPrefab, bulletSpawnPoint.position, bulletSpawnPoint.rotation);
                bullet.GetComponent<Rigidbody>().velocity = bulletSpawnPoint.forward * bulletSpeed;
                currentAmmoClipData.availableBulletCount--;
                currentFireCooldown = weaponFireRate;
            }
            else
            {
                //Play empty ammo clip sound
            }
            
            if (availableFireModes[currentFireModeID] == GunFireMode.Single)
            {
                m_IsShooting = false;
            }
        }

        /// <summary>
        /// Toggles the fire mode to the next available fire mode
        /// </summary>
        private void ToggleFireMode()
        {
            if (availableFireModes.Count < 1)
            {
                return;
            }

            if (currentFireModeID == availableFireModes.Count - 1)
            {
                currentFireModeID = 0;
            }
            else
            {
                currentFireModeID += 1;
            }
        }
    }
}
