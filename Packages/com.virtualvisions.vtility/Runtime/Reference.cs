using UnityEngine;

namespace VirtualVisions.VTility
{
    public static class Reference
    {
        public static T GetFromSelf<T>(ref T backingValue, Component self) where T : Component
        {
            if (!backingValue) backingValue = self.GetComponent<T>();
            return backingValue;
        }
    }
}