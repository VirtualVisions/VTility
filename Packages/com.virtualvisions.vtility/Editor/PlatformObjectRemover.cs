using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace VirtualVisions.VTility.Editor
{
    public static class PlatformObjectRemover
    {

        [PostProcessScene(-100000)]
        public static void OnPostProcessScene()
        {
            PlatformObject[] objs = Object.FindObjectsByType<PlatformObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            BuildTarget platform = EditorUserBuildSettings.activeBuildTarget;
            
            switch (platform)
            {
                case BuildTarget.StandaloneWindows64:
                    foreach (PlatformObject obj in objs)
                    {
                        if (obj.platforms.HasFlag(PlatformObject.Platform.Windows)) continue;
                        Object.DestroyImmediate(obj.gameObject);
                    }
                    break;
                case BuildTarget.iOS:
                    foreach (PlatformObject obj in objs)
                    {
                        if (obj.platforms.HasFlag(PlatformObject.Platform.iOS)) continue;
                        Object.DestroyImmediate(obj.gameObject);
                    }
                    break;
                case BuildTarget.Android:
                    foreach (PlatformObject obj in objs)
                    {
                        if (obj.platforms.HasFlag(PlatformObject.Platform.Android)) continue;
                        Object.DestroyImmediate(obj.gameObject);
                    }
                    break;
            }
            
            foreach (PlatformObject obj in objs)
            {
                if (!obj) continue;
                Object.DestroyImmediate(obj);
            }
        }
        
    }
}