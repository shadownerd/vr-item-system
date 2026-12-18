using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Sahan.Util
{
    /// <summary>
    /// Simple mirror class to visualize the equipped items
    /// </summary>
    public class MirrorCameraMovement : MonoBehaviour
    {
        [SerializeField] private Transform playerTransform;
        [SerializeField] private Transform mirror;
        
        private void Update()
        {
            Vector3 mirroredPlayerPos = mirror.InverseTransformPoint(playerTransform.position);
            transform.position = mirror.TransformPoint(new Vector3(mirroredPlayerPos.x, mirroredPlayerPos.y, -mirroredPlayerPos.z));

            Vector3 lookAtPosition = mirror.TransformPoint(new Vector3(-mirroredPlayerPos.x, mirroredPlayerPos.y, mirroredPlayerPos.z));
            transform.LookAt(lookAtPosition);
        }
    }
}
