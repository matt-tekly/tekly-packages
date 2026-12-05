using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Pool;

namespace Tekly.Common.Utils
{
    public static class UnityExtensions
    {
        /// <summary>
        /// Like GetComponentInParent but doesn't include itself
        /// </summary>
        public static T GetComponentInAncestor<T>(this Transform transform, bool includeInactive = true) where T : class
        {
            var parent = transform.parent;
            return parent != null ? parent.GetComponentInParent<T>(includeInactive) : null;
        }
        
        public static T GetComponentInDirectParent<T>(this MonoBehaviour component) where T : Component
        {
            var parent = component.transform.parent;
            return parent != null ? parent.GetComponent<T>() : null;
        }
        
        /// <summary>
        /// Like GetComponentInParent but doesn't include itself
        /// </summary>
        public static T GetComponentInAncestor<T>(this MonoBehaviour component, bool includeInactive = true) where T : Component
        {
            return component.transform.GetComponentInAncestor<T>(includeInactive);
        }
        
        /// <summary>
        /// Like GetComponentsInChildren but doesn't include itself
        /// </summary>
        public static void GetComponentsInDescendents<T>(this Component component, List<T> items, bool includeInactive = true) where T : Component
        {
            using (ListPool<T>.Get(out var list)) {
                for (var index = 0; index < component.transform.childCount; ++index) {
                    component.transform.GetChild(index).GetComponentsInChildren(includeInactive, list);
                    items.AddRange(list);  
                } 
            }
        }
        
        /// <summary>
        /// Object.FindObjectsByType without a sort, on every supported Unity version. Unity 6000.6 deprecated
        /// FindObjectsSortMode, and earlier versions have no overload without it. Matches the 6000.6 signature,
        /// so dropping older versions means calling Object.FindObjectsByType directly.
        /// </summary>
        public static T[] FindObjectsByType<T>(FindObjectsInactive inactive) where T : Object
        {
#if UNITY_6000_6_OR_NEWER
            return Object.FindObjectsByType<T>(inactive);
#else
            return Object.FindObjectsByType<T>(inactive, FindObjectsSortMode.None);
#endif
        }

        public static T[] GetInScene<T>() where T : Component
        {
#if UNITY_EDITOR
            var sceneObjects = new List<T>();
            var allObjects = FindObjectsByType<T>(FindObjectsInactive.Include);

            for (var index = 0; index < allObjects.Length; index++) {
                var obj = allObjects[index];
                var go = obj.gameObject;

                if (go.hideFlags == HideFlags.NotEditable || go.hideFlags == HideFlags.HideAndDontSave) {
                    continue;
                }
                
                if (UnityEditor.EditorUtility.IsPersistent(go.transform.root.gameObject)) {
                    continue;
                }

                sceneObjects.Add(obj);
            }

            return sceneObjects.ToArray();
#else
            return FindObjectsByType<T>(FindObjectsInactive.Include);
#endif
        }
        
        /// <summary>
        /// Int id for an Object. GetInstanceID before Unity 6.5, a hash of GetEntityId after.
        /// The hash is lossy once EntityId outgrows an int, so don't rely on it being unique.
        /// Prefer GetEntityId directly when the id doesn't have to be an int.
        /// </summary>
        public static int GetObjectId(this Object obj)
        {
#if UNITY_6000_5_OR_NEWER
            return obj.GetEntityId().GetHashCode();
#else
            return obj.GetInstanceID();
#endif
        }

        public static T FindResource<T>(int instanceId) where T : Object
        {
            return Resources.FindObjectsOfTypeAll<T>().FirstOrDefault(resource => resource.GetObjectId() == instanceId);
        }
		
        public static T FindResource<T>(string name) where T : Object
        {
            var resources = Resources.FindObjectsOfTypeAll<T>();
            return resources.FirstOrDefault(resource => resource.name == name);
        }
        
        /// <summary>
        /// If the passed in component is null then this will fill it by using GetComponent
        /// </summary>
        public static void TryFillComponent<T>(this Component target, ref T component) where T : Component
        {
            if (component == null) {
                component = target.GetComponent<T>();
            }
        }
        
        /// <summary>
        /// If the passed in component is null then this will fill it by using GetComponentInChildren
        /// </summary>
        public static void TryFillComponentInChildren<T>(this Component target, ref T component, bool includeInactive = false) where T : Component
        {
            if (component == null) {
                component = target.GetComponentInChildren<T>(includeInactive);
            }
        }

        /// <summary>
        /// Return the name of an UnityEngine Object or null if it is null
        /// </summary>
        public static string GetNameSafe(this Object obj)
        {
            return obj ? obj.name : "<null>";
        }
    }
}