using System;
using UnityEngine;

namespace VirtualVisions.VTility
{
    public class PlatformObject : MonoBehaviour
    {
        
        [Flags]
        public enum Platform
        {
            None = 0,
            Everything = 1 << 0,
            Windows = 1 << 1,
            Android = 1 << 2,
            iOS = 1 << 3,
        }

        public Platform platforms = Platform.Everything;


    }
}