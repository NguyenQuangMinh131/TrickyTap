using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using MoreMountains.Feedbacks;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityExtensions;

namespace LoogLib.Utils
{
	
	public class CopyComponentValues : MonoBehaviour
	{
	#if UNITY_EDITOR
	    public enum CopyMode
	    {
	        ComponentValues,
	        ComponentValuesJson,
	        Components,
	        ComponentsValueReflect
	    }
	
	    public CopyMode mode = CopyMode.Components;
	
	    #region ComponentValues

	    public bool ShowFromTo =>  mode == CopyMode.ComponentValues 
	                               || mode == CopyMode.ComponentValuesJson
	                               || mode == CopyMode.ComponentsValueReflect
	                               ;
	    [ShowIf("@ShowFromTo")]
	    public Component from;
	    [ShowIf("@ShowFromTo")]
	    public Component to;
	
	    private void PerformCopyComponentValues()
	    {
	        if (from != null && to != null)
	        {
	            CopyComponent(from, to);
	        }
	        else
	        {
	            Debug.LogError($"empty input");
	        }
	    }
	    
	    private void PerformCopyComponentValuesJson()
	    {
		    if (from != null && to != null)
		    {
			    CopyComponentJson(from, to);
		    }
		    else
		    {
			    Debug.LogError($"empty input");
		    }
	    }
	    
	    private void PerformCopyComponentReflect()
	    {
		    if (from != null && to != null)
		    {
			    CopyReflect(from, to);
		    }
		    else
		    {
			    Debug.LogError($"empty input");
		    }
	    }
	
	    private void CopyComponent(Component fromC, Component toC)
	    {
	        // Debug.Log($"To Json {fromC.GetType().GetNiceName()} {JsonUtility.ToJson(fromC)}");
	        // var so = new SerializedObject(fromC);
	        // Debug.Log($"To Json {so.ToString()}");
	        // EditorJsonUtility.FromJsonOverwrite(EditorJsonUtility.ToJson(fromC), toC);
	        EditorUtility.CopySerialized(fromC, toC);
	    }
	    
	    private void CopyComponentJson(Component fromC, Component toC)
	    {
		    // Debug.Log($"To Json {fromC.GetType().GetNiceName()} {JsonUtility.ToJson(fromC)}");
		    // var so = new SerializedObject(fromC);
		    // Debug.Log($"To Json {so.ToString()}");
		    EditorJsonUtility.FromJsonOverwrite(EditorJsonUtility.ToJson(fromC), toC);
		    // EditorUtility.CopySerialized(fromC, toC);
	    }


	    private void CopyReflect(Component fromC, Component toC)
	    {
		    FieldInfo[] sourceFields = fromC.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance);
		    FieldInfo[] targetFields = toC.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance);

		    foreach (var sourceField in sourceFields)
		    {
			    foreach (var targetField in targetFields)
			    {
				    if (sourceField.Name == targetField.Name && sourceField.FieldType == targetField.FieldType)
				    {
					    targetField.SetValue(toC, sourceField.GetValue(fromC));
				    }
			    }
		    }
	    }
	
	    #endregion
	
	    #region GameObject
	
	    [ShowIf("@mode", CopyMode.Components)]
	    public GameObject fromTarget;
	    [ShowIf("@mode", CopyMode.Components)]
	    public GameObject toTarget;
	    [ShowIf("@mode", CopyMode.Components)]
	    public bool recursiveChild = true;
	    [ShowIf("@mode", CopyMode.Components)]
	    public ExistsResolve ExistsResolveType = ExistsResolve.Override;
	
	    public enum ExistsResolve
	    {
	        JustAddNew,
	        Override,
	        Ignore
	    }
	
	
	
	    [ReadOnly]
	    [ShowIf("@ShowResult")]
	    [FoldoutGroup("Result")]
	    [HorizontalGroup("Result/Split", 0.5f)]
	    public List<Component> resultComponents;
	
	    [ReadOnly]
	    [FoldoutGroup("Result")]
	    [ShowIf("@ShowResult")]
	    [HorizontalGroup("Result/Split", 0.5f)]
	    public List<Component> resultComponentsOrigin;
	
	    private bool ShowResult => (resultComponents?.Count ?? 0) > 0;
	    private void PerformCopyComponents()
	    {
	        if (fromTarget != null && toTarget != null && fromTarget != toTarget)
	        {
	            // ClearComponentsResult();
	            resultComponents = new List<Component>();
	            resultComponentsOrigin = new List<Component>();
	            CopyGameObject(fromTarget, toTarget, recursiveChild);
	            for (int i = 0; i < resultComponents.Count; i++)
	            {
	                var compFrom = resultComponentsOrigin[i];
	                var compTo = resultComponents[i];
	                UpdateReference(compFrom, compTo);
	            }
	        }
	        else
	        {
	            Debug.LogError($"empty input");
	        }
	    }
	
	    [ShowIf("@ShowResult")]
	    [FoldoutGroup("Result")]
	    [Button]
	    public void ClearComponentsResult(bool destroy = true)
	    {
	        if (resultComponents == null) return;
	        for (int i = resultComponents.Count - 1; i >= 0; i--)
	        {
	            if (destroy)
	            {
	                DestroyImmediate(resultComponents[i]);
	            }
	            resultComponents.RemoveAt(i);
	        }
	        resultComponentsOrigin.Clear();
	    }
	
	    private void CopyGameObject(GameObject fromG, GameObject toG, bool recursive)
	    {
	        List<Type> typeProcess = new List<Type>();
	        List<Type> typeIgnore = new List<Type>()
	        {
	            typeof(Transform),
	            typeof(RectTransform),
	            typeof(CopyComponentValues)
	        };
	        foreach (var c in fromG.GetComponents<Component>())
	        {
	            var type = c.GetType();
	            Debug.Log($"copy type {type.GetNiceName()}");
	            if (typeProcess.Contains(type) || typeIgnore.Contains(type)) continue;
	            typeProcess.Add(type);
	
	
	            var m = FindMethodGetComponents(toG.GetType(), "GetComponents");
	            var mExecuteFind = m.MakeGenericMethod(new Type[] { c.GetType() });
	
	
	            var allComponentFrom = (object[])mExecuteFind.Invoke(fromG, null);
	            var allComponentTo = new List<object>();
	            var allComponentToExists = (object[])mExecuteFind.Invoke(toG, null);
	
	            var numberAdd = allComponentFrom.Length - allComponentToExists.Length;
	
	            if (ExistsResolveType == ExistsResolve.JustAddNew)
	            {
	                numberAdd = allComponentFrom.Length;
	            }
	            else if (ExistsResolveType == ExistsResolve.Override)
	            {
	                allComponentTo.AddRange(allComponentToExists);
	            }
	            else if (ExistsResolveType == ExistsResolve.Ignore)
	            {
	                allComponentTo.AddRange(allComponentToExists);
	            }
	
	            if (numberAdd > 0)
	            {
	                var mAdd = FindMethodAddComponent(toG.GetType(), "AddComponent");
	                var mExecuteAdd = mAdd.MakeGenericMethod(new Type[] { c.GetType() });
	                for (int i = 0; i < numberAdd; i++)
	                {
	                    var newComponent = mExecuteAdd.Invoke(toG, null);
	                    allComponentTo.Add(newComponent);
	                    if (newComponent == null)
	                    {
	                        Debug.LogWarning($"Add Component Not Success {c.GetType().GetNiceName()}");
	                    }
	                }
	            }
	
	            for (int i = 0; i < allComponentFrom.Length; i++)
	            {
	                if (ExistsResolveType == ExistsResolve.Ignore)
	                {
	                    if (i < allComponentToExists.Length)
	                    {
	                        continue;
	                    }
	                }
	                resultComponents.Add((Component)allComponentTo[i]);
	                resultComponentsOrigin.Add((Component)allComponentFrom[i]);
	                if (allComponentFrom[i] != null && allComponentTo[i] != null)
	                {
	                    var compFrom = (Component)allComponentFrom[i];
	                    var compTo = (Component)allComponentTo[i];
	                    CopyComponent(compFrom, compTo);
	                }
	                else
	                {
	                    Debug.LogWarning("Perform copy on null, will ignore");
	                }
	            }
	        }
	        if (recursive && fromG.transform.childCount > 0)
	        {
	            for (int i = 0; i < fromG.transform.childCount; i++)
	            {
	                if (toG.transform.childCount > i)
	                {
	                    CopyGameObject(
	                        fromG.transform.GetChild(i).gameObject,
	                        toG.transform.GetChild(i).gameObject,
	                        recursive
	                    );
	                }
	            }
	        }
	    }
	
	    private MethodInfo FindMethodGetComponents(Type type, string methodName)
	    {
	        return type.GetMethods()
	                          .Where(m => m.Name == methodName)
	                          .Select(m => new
	                          {
	                              Method = m,
	                              Params = m.GetParameters(),
	                              Args = m.GetGenericArguments()
	                          })
	                          .Where(x => x.Params.Length == 0
	                                      && x.Args.Length == 1)
	                          .Select(x => x.Method)
	                          .First();
	    }
	
	    private MethodInfo FindMethodAddComponent(Type type, string methodName)
	    {
	        return type.GetMethods()
	                          .Where(m => m.Name == methodName)
	                          .Select(m => new
	                          {
	                              Method = m,
	                              Params = m.GetParameters(),
	                              Args = m.GetGenericArguments()
	                          })
	                          .Where(x => x.Params.Length == 0
	                                      && x.Args.Length == 1
	                                      )
	                          .Select(x => x.Method)
	                          .First();
	    }
	
	    #endregion
	
	
	    [Button]
	    public void PerformCopy()
	    {
	        switch (mode)
	        {
	            case CopyMode.ComponentValues:
	                PerformCopyComponentValues();
	                break;
	            case CopyMode.ComponentValuesJson:
		            PerformCopyComponentValuesJson();
		            break;
	            case CopyMode.Components:
	                PerformCopyComponents();
	                break;
	            case CopyMode.ComponentsValueReflect:
		            PerformCopyComponentReflect();
	                break;
	            default: break;
	        }
	    }
	
	
	    private void UpdateReference(Component compFrom, Component compTo)
	    {
	        var goRootFrom = fromTarget;
	        var goRootTo = toTarget;
	        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Public |
	            BindingFlags.Instance | BindingFlags.Static;
	        FieldInfo[] fields = compFrom.GetType().GetFields(flags);
	        foreach (FieldInfo fieldInfo in fields)
	        {
	            if (
	                fieldInfo.FieldType.IsSubclassOf(typeof(GameObject))
	                ||
	                fieldInfo.FieldType.IsSubclassOf(typeof(Component))
	            )
	            {
	                if (fieldInfo.GetValue(compFrom) != null && fieldInfo.GetValue(compFrom).ToString() != "null")
	                {
	                    Debug.Log("Field: " + fieldInfo.Name + "Type: " + fieldInfo.FieldType + ", Value: " + fieldInfo.GetValue(compFrom));
	
	                    var targetGO = fieldInfo.GetValue(compFrom);
	                    if (!(targetGO is GameObject))
	                    {
	                        targetGO = ((Component)targetGO).gameObject;
	                    }
	                    GameObject goTarget = (GameObject)targetGO;
	                    if (goTarget.transform.IsChildOf(goRootFrom.transform))
	                    {
	                        var path = childPathToParent(goTarget.transform, goRootFrom.transform);
	                        var findEqual2 = FindChildByPath(goRootTo.transform, path);
	                        if (findEqual2 != null)
	                        {
	                            if (fieldInfo.FieldType.IsSubclassOf(typeof(GameObject)))
	                            {
	                                fieldInfo.SetValue(compTo, findEqual2);
	                            }
	                            else
	                            {
	                                SetComponentInField(findEqual2, compTo, fieldInfo);
	                            }
	                        }
	                        else
	                        {
	                            var findEqual = FindDeepChild(goRootTo.transform, goTarget.name);
	                            if (findEqual != null)
	                            {
	                                if (fieldInfo.FieldType.IsSubclassOf(typeof(GameObject)))
	                                {
	                                    fieldInfo.SetValue(compTo, findEqual);
	                                }
	                                else
	                                {
	                                    SetComponentInField(findEqual, compTo, fieldInfo);
	                                }
	                            }
	                        }
	                    }
	                }
	            }
	            else if (
	                 fieldInfo.FieldType.Name.Split('`')[0] == "List" || fieldInfo.FieldType.IsSubclassOf(typeof(List<GameObject>))
	            || fieldInfo.FieldType.IsSubclassOf(typeof(List<Component>))
	            )
	            {
	                if (fieldInfo.GetValue(compFrom) != null && fieldInfo.GetValue(compFrom).ToString() != "null")
	                {
	                    Debug.Log("Field list: " + fieldInfo.Name + "Type: " + fieldInfo.FieldType + ", Value: " + fieldInfo.GetValue(compFrom));
	
	                    var lst = ((System.Collections.IEnumerable)fieldInfo.GetValue(compFrom)).Cast<UnityEngine.Object>().ToList();
	                    var lstTo = ((System.Collections.IEnumerable)fieldInfo.GetValue(compTo)).Cast<UnityEngine.Object>().ToList();
	                    var originListTo = ((System.Collections.IEnumerable)fieldInfo.GetValue(compTo));
	                    originListTo.InvokeMethod("Clear", null);
	                    for (int i = 0; i < lst.Count; i++)
	                    {
	                        var valueElem = lst[i];
	                        if (lst[i] != null)
	                        {
	                            var targetGO = lst[i];
	                            if (!(targetGO is GameObject))
	                            {
	                                targetGO = ((Component)targetGO).gameObject;
	                            }
	                            GameObject goTarget = (GameObject)targetGO;
	                            if (goTarget.transform.IsChildOf(goRootFrom.transform))
	                            {
	                                var path = childPathToParent(goTarget.transform, goRootFrom.transform);
	                                var findEqual2 = FindChildByPath(goRootTo.transform, path);
	                                if (findEqual2 != null)
	                                {
	                                    if (lst[i].GetType().IsSubclassOf(typeof(GameObject)))
	                                    {
	                                        // lstTo[i] = findEqual2;
	                                        originListTo.InvokeMethod("Add", new object[] { findEqual2 });
	                                    }
	                                    else
	                                    {
	                                        var value = FindComponent(findEqual2, lst[i].GetType());
	                                        if (value != null)
	                                        {
	                                            // lstTo[i] = value;
	                                            originListTo.InvokeMethod("Add", new object[] { value });
	                                        }
	                                    }
	                                }
	                                else
	                                {
	                                    var findEqual = FindDeepChild(goRootTo.transform, goTarget.name);
	                                    if (findEqual != null)
	                                    {
	                                        if (lst[i].GetType().IsSubclassOf(typeof(GameObject)))
	                                        {
	                                            // lstTo[i] = findEqual;
	                                            originListTo.InvokeMethod("Add", new object[] { findEqual });
	                                        }
	                                        else
	                                        {
	                                            var value = FindComponent(findEqual, lst[i].GetType());
	                                            if (value != null)
	                                            {
	                                                // lstTo[i] = value;
	                                                originListTo.InvokeMethod("Add", new object[] { value });
	                                            }
	                                        }
	                                    }
	                                }
	                            }
	                            else
	                            {
	                                originListTo.InvokeMethod("Add", new object[] { lst[i] });
	                            }
	                        }
	                        else
	                        {
	                            originListTo.InvokeMethod("Add", new object[] { null });
	                        }
	                    }
	                }
	            }
	            else if (
	                (fieldInfo.FieldType.IsArray && fieldInfo.FieldType.GetElementType().IsSubclassOf(typeof(GameObject)))
	                ||
	                (fieldInfo.FieldType.IsArray && fieldInfo.FieldType.GetElementType().IsSubclassOf(typeof(Component)))
	            )
	            {
	                if (fieldInfo.GetValue(compFrom) != null && fieldInfo.GetValue(compFrom).ToString() != "null")
	                {
	                    Debug.Log("Field Array: " + fieldInfo.Name + "Type: " + fieldInfo.FieldType + ", Value: " + fieldInfo.GetValue(compFrom));
	                    var lst = (UnityEngine.Object[])fieldInfo.GetValue(compFrom);
	                    var lstTo = (UnityEngine.Object[])fieldInfo.GetValue(compTo);
	                    for (int i = 0; i < lst.Length; i++)
	                    {
	                        var valueElem = lst[i];
	                        if (lst[i] != null)
	                        {
	                            var targetGO = lst[i];
	                            if (!(targetGO is GameObject))
	                            {
	                                targetGO = ((Component)targetGO).gameObject;
	                            }
	                            GameObject goTarget = (GameObject)targetGO;
	                            if (goTarget.transform.IsChildOf(goRootFrom.transform))
	                            {
	                                var path = childPathToParent(goTarget.transform, goRootFrom.transform);
	                                var findEqual2 = FindChildByPath(goRootTo.transform, path);
	                                if (findEqual2 != null)
	                                {
	                                    if (lst[i].GetType().IsSubclassOf(typeof(GameObject)))
	                                    {
	                                        lstTo[i] = findEqual2;
	                                    }
	                                    else
	                                    {
	                                        var value = FindComponent(findEqual2, lst[i].GetType());
	                                        if (value != null)
	                                        {
	                                            lstTo[i] = value;
	                                        }
	                                    }
	                                }
	                                else
	                                {
	                                    var findEqual = FindDeepChild(goRootTo.transform, goTarget.name);
	                                    if (findEqual != null)
	                                    {
	                                        if (lst[i].GetType().IsSubclassOf(typeof(GameObject)))
	                                        {
	                                            lstTo[i] = findEqual;
	                                        }
	                                        else
	                                        {
	                                            var value = FindComponent(findEqual, lst[i].GetType());
	                                            if (value != null)
	                                            {
	                                                lstTo[i] = value;
	                                            }
	                                        }
	                                    }
	
	                                }
	                            }
	                            else
	                            {
	                                lstTo[i] = lst[i];
	                            }
	                        }
	                        else
	                        {
	                            lstTo[i] = null;
	                        }
	                    }
	                }
	            }
	        }
	    }
	
	    private void SetComponentInField(Transform holder, Component compTo, FieldInfo fieldInfo)
	    {
	        var value = FindComponent(holder, fieldInfo.FieldType);
	        if (value != null)
	        {
	            fieldInfo.SetValue(compTo, value);
	        }
	    }
	
	    private Component FindComponent(Transform holder, Type type)
	    {
	        var mt = FindMethodGetComponents(holder.GetType(), "GetComponents");
	        var mtr = mt.MakeGenericMethod(new Type[] { type });
	        var newEqual = mtr.Invoke(holder, null);
	        var arrayComp = (Component[])newEqual;
	        if (arrayComp.Length > 0)
	        {
	            return arrayComp[0];
	        }
	        return null;
	    }
	
	
	
	    private int[] childPathToParent(Transform child, Transform parent)
	    {
	        List<int> path = new List<int>();
	        var parentChild = child;
	        do
	        {
	            path.Add(parentChild.GetSiblingIndex());
	            parentChild = parentChild.parent;
	        } while (parentChild != null && parentChild != parent);
	        return path.ToArray();
	    }
	
	    private Transform FindChildByPath(Transform parent, int[] path)
	    {
	        Transform result = parent;
	        for (int i = path.Length - 1; i >= 0; i--)
	        {
	            if (result.childCount > path[i])
	            {
	                result = result.GetChild(path[i]);
	            }
	            else
	            {
	                result = null;
	                break;
	            }
	        }
	        return result;
	    }
	
	    public Transform FindDeepChild(Transform aParent, string aName)
	    {
	        Queue<Transform> queue = new Queue<Transform>();
	        queue.Enqueue(aParent);
	        while (queue.Count > 0)
	        {
	            var c = queue.Dequeue();
	            if (c.name == aName)
	                return c;
	            foreach (Transform t in c)
	                queue.Enqueue(t);
	        }
	        return null;
	    }
	
	    /*  [Button]
	     public void InspectComponet(Component target)
	     {
	         const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Public |
	             BindingFlags.Instance | BindingFlags.Static;
	         FieldInfo[] fields = target.GetType().GetFields(flags);
	         foreach (FieldInfo fieldInfo in fields)
	         {
	             if (
	                 fieldInfo.FieldType.IsSubclassOf(typeof(MonoBehaviour))
	                 ||
	                 fieldInfo.FieldType.IsSubclassOf(typeof(GameObject))
	                 ||
	                 fieldInfo.FieldType.IsSubclassOf(typeof(Component))
	                 ||
	                 fieldInfo.FieldType.IsSubclassOf(typeof(Transform))
	             )
	             {
	                 if (fieldInfo.GetValue(target) != null)
	                 {
	                     Debug.Log("Field: " + fieldInfo.Name + "Type: " + fieldInfo.FieldType + ", Value: " + fieldInfo.GetValue(target));
	                 }
	             }
	             else if (
	                 fieldInfo.FieldType.IsSubclassOf(typeof(Collection<MonoBehaviour>))
	                 ||
	                 fieldInfo.FieldType.IsSubclassOf(typeof(Collection<GameObject>))
	                 ||
	                 fieldInfo.FieldType.IsSubclassOf(typeof(Collection<Component>))
	                 ||
	                 fieldInfo.FieldType.IsSubclassOf(typeof(Collection<Transform>))
	                 ||
	                 (fieldInfo.FieldType.IsArray && fieldInfo.FieldType.GetElementType() == typeof(MonoBehaviour))
	                 ||
	                 (fieldInfo.FieldType.IsArray && fieldInfo.FieldType.GetElementType() == typeof(GameObject))
	                 ||
	                 (fieldInfo.FieldType.IsArray && fieldInfo.FieldType.GetElementType() == typeof(Component))
	                 ||
	                 (fieldInfo.FieldType.IsArray && fieldInfo.FieldType.GetElementType() == typeof(Transform))
	             )
	             {
	                 if (fieldInfo.GetValue(target) != null)
	                 {
	                     Debug.Log("Field: " + fieldInfo.Name + "Type: " + fieldInfo.FieldType + ", Value: " + fieldInfo.GetValue(target));
	                 }
	             }
	         }
	     } */
	
	
	#endif


		[BoxGroup("Find References")]
		public Transform startSearch;
		[BoxGroup("Find References")]
		public Component targetSearch;
		
		[BoxGroup("Find References")]
		[Button]
		private void DoCheckReferencesInChild()
		{
			CheckReferencesInChild(startSearch, targetSearch);
		}
		void CheckReferencesInChild(Transform parent, Component target)
		{
			for (int i = 0; i < parent.childCount; i++)
			{
				var child = parent.GetChild(i);
				Component[] components = child.GetComponents<Component>();
				foreach (Component component in components)
				{
					checkedObjects.Clear(); // Clear the list before each distinct component to avoid false positive
					CheckFields(component, target, component.gameObject.name); 
				}

				// Recursively check children
				if (child.childCount > 0)
				{
					CheckReferencesInChild(child, target);
				}
			}
		}
		private HashSet<object> checkedObjects = new HashSet<object>(); // Use a HashSet to keep track of checked objects
		void CheckFields(object obj, Component target, string gameObjectName)
		{
			// If this object has already been checked, skip it
			if (checkedObjects.Contains(obj)) return;

			Debug.Log($"Check Object {obj.GetType().Name}");
			checkedObjects.Add(obj); // Add current object to checked objects
			Type type = obj.GetType();
			while (type != null)
			{

				FieldInfo[] fields = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic |
				                                    BindingFlags.Instance | BindingFlags.DeclaredOnly);
				foreach (FieldInfo field in fields)
				{
					object fieldValue = field.GetValue(obj);
					if (fieldValue != null)
					{
						if (field.FieldType.IsGenericType && fieldValue is IEnumerable enumerable)
						{
							foreach (var nestedObj in enumerable)
							{
								if (nestedObj != null) CheckFields(nestedObj, target, gameObjectName);
							}
						}
						else if (!field.FieldType.IsPrimitive && field.FieldType != typeof(string))
						{
							// Check nested fields
							CheckFields(fieldValue, target, gameObjectName);
						}
						else if (field.FieldType == target.GetType())
						{
							Component objectFieldValue = (Component)field.GetValue(fieldValue);
							if (objectFieldValue == target)
							{
								Debug.Log(
									$"Found reference to the target component in {obj} within object {gameObjectName}");
							}
						}
					}
				}
				// Move to the base class
				type = type.BaseType;
			}
		}

		public MMF_Player mmfPlayer;
		[Button]
		private void DoTest()
		{
			mmfPlayer.FeedbacksList[0].Play(transform.position);
		}

	}
	
}