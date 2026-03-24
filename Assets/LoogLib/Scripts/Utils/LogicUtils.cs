using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using EazyEngine.UI;
#if HellTap
using HellTap.PoolKit;
#endif
using ScriptableObjectArchitecture;
using UnityEngine;
using Object = UnityEngine.Object;

namespace LoogLib.Utils
{

    public static class LogicUtils
    {
        public static readonly List<string> playerEffectTags = new List<string>() { "ReceiveEffect" };
        public static readonly List<string> playerEffectLayers = new List<string>() { "Player" };

        public static int ClampValueEvent(float value)
        {
            if (value > 60) return 60;
            return (int)value;
        }

        public static bool IsColliderWithPlayer(Collider collider)
        {
            return IsMatchTagAndLayer(collider.gameObject, playerEffectTags, playerEffectLayers);
        }

        public static bool IsMatchTagAndLayer(GameObject target, List<string> tags, List<string> layers)
        {
            bool match = false;
            if (tags != null && tags.Count > 0)
            {
                foreach (var t in tags)
                {
                    if (target.tag == t)
                    {
                        match = true;
                        break;
                    }
                }
            }

            if (match)
            {
                match = false;
                if (layers != null && layers.Count > 0)
                {
                    foreach (var l in layers)
                    {
                        if (target.layer == LayerMask.NameToLayer(l))
                        {
                            match = true;
                            break;
                        }
                    }
                }
            }

            return match;
        }

        public static bool IsSOVariableEmpty(GameObjectVariable gameObjectVariable)
        {
            return gameObjectVariable == null || gameObjectVariable.Value == null;
        }

        public static bool IsScriptAddressNull(object check)
        {
            if (check == null) return true;
            if (!(check is string) && check.ToString() == "null") return true;
            return false;
        }

        public static Transform RecursiveFindChild(Transform parent, string childName)
        {
            foreach (Transform child in parent)
            {
                if (child.name == childName)
                {
                    return child;
                }
                else
                {
                    Transform found = RecursiveFindChild(child, childName);
                    if (found != null)
                    {
                        return found;
                    }
                }
            }

            return null;
        }

        public static void ClearAllChilds(this GameObject gameObject, bool immediate = false)
        {
            for (int i = gameObject.transform.childCount; i > 0; i--)
            {
                Transform child = gameObject.transform.GetChild(i - 1);
                DestroyObject(child.gameObject, immediate);

                // if (!immediate)
                // {
                //     child.gameObject.SetActive(false);
                //     child.SetParent(null);
                //     Object.Destroy(child.gameObject);
                // }
                // else
                //     Object.DestroyImmediate(child.gameObject);
            }

        }

        public static void ClearAllChilds(this Transform transform, bool immediate = false)
        {
            for (int i = transform.childCount; i > 0; i--)
            {
                Transform child = transform.GetChild(i - 1);
                DestroyObject(child.gameObject, immediate);

                // if (!immediate)
                // {
                //     child.gameObject.SetActive(false);
                //     Object.Destroy(child.gameObject);
                // }
                // else
                // {
                //     Object.DestroyImmediate(child.gameObject);
                // }
            }
        }
        
        private static Component GetOrAddComponent(GameObject go, Type type)
        {
            var c = go.GetComponent(type);
            if (c != null)
                return c;
            return go.AddComponent(type);
        }

        public static void DestroyObject(GameObject target, bool immediate = false)
        {
#if HellTap
            if (target.GetComponent<Despawner>() != null)
            {
                // target.transform.SetParent(null);
                target.GetComponent<Despawner>().Despawn();
                return;
            }
#endif
            if (!immediate)
            {
                // target.transform.SetParent(null);
                target.SetActive(false);
                Object.Destroy(target);
            }
            else
            {
                Object.DestroyImmediate(target);
            }
        }
    }

    public static class GameObjectExtensions
    {

#if HellTap
        public static void CreatOrExpandPool(this GameObject prefab, string poolName, int poolSize = 10,
            Transform parent = null)
        {
            var pool = PoolKit.GetPool(poolName);

            if (pool == null)
            {
                Physics2D.simulationMode = SimulationMode2D.Script;
                var mpi = new PoolItem
                {
                    prefabToPool = prefab,
                    poolSize = poolSize,

                    poolSizeOptions = PoolItem.PoolResizeOptions.AlwaysExpandPoolWhenNeeded,
                    notifications = PoolItem.Notifications.PoolKitListeners
                };
                pool = PoolKit.CreatePool(poolName, HellTap.PoolKit.Pool.PoolType.DynamicList, false, false,
                    false, new[] { mpi });
                pool.poolType = Pool.PoolType.DynamicList;
                pool.enablePoolEvents = true;
                Physics2D.simulationMode = SimulationMode2D.FixedUpdate;
            }
            else
            {
                var poolItem = pool.GetPoolItem(prefab);
                if (poolItem == null)
                {
                    Physics2D.simulationMode = SimulationMode2D.Script;
                    var mpi = new PoolItem
                    {
                        prefabToPool = prefab,
                        poolSize = poolSize,

                        poolSizeOptions = PoolItem.PoolResizeOptions.AlwaysExpandPoolWhenNeeded,
                        notifications = PoolItem.Notifications.PoolKitListeners
                    };
                    pool.Add(mpi);
                    Physics2D.simulationMode = SimulationMode2D.FixedUpdate;
                }
                else
                {
                    if (poolItem.poolSize < poolSize)
                    {
                        pool.ExpandPoolSize(poolItem, poolSize);
                    }
                }
            }
        }
        public static GameObject SpawnFromPool(this GameObject prefab, string poolName, int poolSize = 10, Transform parent = null)
        {
            var pool = PoolKit.GetPool(poolName);

            if (pool == null)
            {
                Physics2D.simulationMode = SimulationMode2D.Script;
                var mpi = new PoolItem
                {
                    prefabToPool = prefab,
                    poolSize = poolSize,

                    poolSizeOptions = PoolItem.PoolResizeOptions.AlwaysExpandPoolWhenNeeded,
                    notifications = PoolItem.Notifications.PoolKitListeners
                };
                pool = PoolKit.CreatePool(poolName, HellTap.PoolKit.Pool.PoolType.DynamicList, false, false,
                    false, new[] { mpi });
                pool.poolType = Pool.PoolType.DynamicList;
                pool.enablePoolEvents = true;
                Physics2D.simulationMode = SimulationMode2D.FixedUpdate;
            }
            else
            {
                var poolItem = pool.GetPoolItem(prefab);
                if (poolItem == null)
                {
                    Physics2D.simulationMode = SimulationMode2D.Script;
                    var mpi = new PoolItem
                    {
                        prefabToPool = prefab,
                        poolSize = poolSize,

                        poolSizeOptions = PoolItem.PoolResizeOptions.AlwaysExpandPoolWhenNeeded,
                        notifications = PoolItem.Notifications.PoolKitListeners
                    };
                    pool.Add(mpi);
                    Physics2D.simulationMode = SimulationMode2D.FixedUpdate;
                }
            }

            return pool.SpawnGO(prefab, Vector3.zero, prefab.transform.localRotation, parent);
        }


#endif

        public static T GetComponentInParents<T>(this GameObject pObject, bool includeSelf = true) where T : UnityEngine.Component
        {
            var currentObject = pObject;
            if (includeSelf)
            {
                var value = currentObject.GetComponent<T>();
                if (value)
                {
                    return value;
                }
            }
            while (currentObject.transform.parent != null)
            {
                var value = currentObject.transform.parent.GetComponent<T>();
                if (value)
                {
                    return value;
                }
                else
                {
                    if (currentObject.transform.parent == null)
                    {
                        break;
                    }
                    currentObject = currentObject.transform.parent.gameObject;
                }
            }
            return null;
        }
        public static bool IsDestroyed<T>(this T mono) where T : UnityEngine.Object
        {
            // UnityEngine overloads the == opeator for the GameObject type
            // and returns null when the object has been destroyed, but 
            // actually the object is still there but has not been cleaned up yet
            // if we test both we can determine if the object has been destroyed.
            return mono == null || ReferenceEquals(mono, null);
        }
        public static Type[] getAllComponentStringType(this GameObject gObj)
        {
            if (gObj)
            {
                var mObjs = gObj.GetComponents<Component>();
                Type[] mTypes = new Type[mObjs.Length];
                for (int i = 0; i < mObjs.Length; ++i)
                {
                    mTypes[i] = mObjs[i].GetType();
                }
                return mTypes;
            }
            return null;
        }
        public static string[] convertStrings(this Type[] v)
        {
            string[] strs = new string[v.Length];
            for (int i = 0; i < v.Length; ++i)
            {
                strs[i] = v[i].ToString();
            }
            return strs;
        }
        /// <summary>
        /// Returns all monobehaviours (casted to T)
        /// </summary>
        /// <typeparam name="T">interface type</typeparam>
        /// <param name="gObj"></param>
        /// <returns></returns>
        public static T[] GetInterfaces<T>(this GameObject gObj)
        {
            if (!typeof(T).IsInterface) throw new System.SystemException("Specified type is not an interface!");
            var mObjs = gObj.GetComponents<MonoBehaviour>();

            return (from a in mObjs where a.GetType().GetInterfaces().Any(k => k == typeof(T)) select (T)(object)a).ToArray();
        }

        public static void DestroyAllChildren(this GameObject go)
        {
            foreach (Transform child in go.transform)
            {
                if (child.gameObject == go) continue;
                GameObject.Destroy(child.gameObject);
            }
        }

        /// <summary>
        /// Returns the first monobehaviour that is of the interface type (casted to T)
        /// </summary>
        /// <typeparam name="T">Interface type</typeparam>
        /// <param name="gObj"></param>
        /// <returns></returns>
        public static T GetInterface<T>(this GameObject gObj)
        {
            if (!typeof(T).IsInterface) throw new SystemException("Specified type is not an interface!");
            return gObj.GetInterfaces<T>().FirstOrDefault();
        }

        /// <summary>
        /// Returns the first instance of the monobehaviour that is of the interface type T (casted to T)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="gObj"></param>
        /// <returns></returns>
        public static T GetInterfaceInChildren<T>(this GameObject gObj)
        {
            if (!typeof(T).IsInterface) throw new SystemException("Specified type is not an interface!");
            return gObj.GetInterfacesInChildren<T>().FirstOrDefault();
        }

        /// <summary>
        /// Gets all monobehaviours in children that implement the interface of type T (casted to T)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="gObj"></param>
        /// <returns></returns>
        public static T[] GetInterfacesInChildren<T>(this GameObject gObj)
        {
            if (!typeof(T).IsInterface) throw new SystemException("Specified type is not an interface!");

            var mObjs = gObj.GetComponentsInChildren<MonoBehaviour>();

            return (from a in mObjs where a.GetType().GetInterfaces().Any(k => k == typeof(T)) select (T)(object)a).ToArray();
        }

        public static GameObject findInActiveObject(this List<GameObject> pList)
        {
            for (int i = 0; i < pList.Count; ++i)
            {
                if (!pList[i].activeSelf)
                {
                    return pList[i];
                }
            }
            return null;
        }
        public static T FindAndClean<T>(this List<T> v, Predicate<T> match, Predicate<T> matchClean) where T : UnityEngine.Object
        {

            for (int index = v.Count - 1; index >= 0; --index)
            {
                if (matchClean(v[index]))
                {
                    v.RemoveAt(index);
                    continue;
                }
                if (match(v[index]))
                    return v[index];
            }
            return null;
        }
        public static void SetLayerRecursively(this GameObject obj, int layer)
        {
            obj.layer = layer;

            foreach (Transform child in obj.transform)
            {
                if (null == child)
                {
                    continue;
                }
                SetLayerRecursively(child.gameObject, layer);
            }
        }



        public static void SetShow(this GameObject obj, bool isShow, bool immmediate = false)
        {
            if (obj.TryGetComponent(out UIElement uiElem))
            {
                if (isShow) uiElem.show(immmediate);
                else
                {
                    if (immmediate)
                    {
                        uiElem.close(immmediate);
                    }
                    else
                    {
                        uiElem.close();
                    }
                }
            }
            else
            {
                obj.SetActive(isShow);
            }
        }

        public static T AddComponent<T>(this GameObject go, T toAdd) where T : Component
        {
            return go.AddComponent<T>().GetCopyOf(toAdd) as T;
        }
    }

    public static class TypeExtensions
    {
        public static IEnumerable<Type> GetInterfacesAndSelf(this Type type)
        {
            if (type == null)
                throw new ArgumentNullException();
            if (type.IsInterface)
                return new[] { type }.Concat(type.GetInterfaces());
            else
                return type.GetInterfaces();
        }

        public static IEnumerable<Type> GetCollectItemTypes(this Type type)
        {
            foreach (Type intType in type.GetInterfacesAndSelf())
            {
                if (intType.IsGenericType
                    && intType.GetGenericTypeDefinition() == typeof(ICollection<>))
                {
                    yield return intType.GetGenericArguments()[0];
                }
            }
        }
    }

    public static class ComponentExtensions
    {
        public static T GetCopyOf<T>(this T comp, T other) where T : Component
        {
            Type type = comp.GetType();
            Type othersType = other.GetType();
            if (type != othersType)
            {
                Debug.LogError($"The type \"{type.AssemblyQualifiedName}\" of \"{comp}\" does not match the type \"{othersType.AssemblyQualifiedName}\" of \"{other}\"!");
                return null;
            }

            BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Default;
            PropertyInfo[] pinfos = type.GetProperties(flags);

            foreach (var pinfo in pinfos)
            {
                if (pinfo.CanWrite)
                {
                    try
                    {
                        pinfo.SetValue(comp, pinfo.GetValue(other, null), null);
                    }
                    catch
                    {
                        /*
                         * In case of NotImplementedException being thrown.
                         * For some reason specifying that exception didn't seem to catch it,
                         * so I didn't catch anything specific.
                         */
                    }
                }
            }

            FieldInfo[] finfos = type.GetFields(flags);

            foreach (var finfo in finfos)
            {
                finfo.SetValue(comp, finfo.GetValue(other));
            }
            return comp as T;
        }
    }
}