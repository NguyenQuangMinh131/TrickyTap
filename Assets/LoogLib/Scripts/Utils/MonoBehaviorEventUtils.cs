using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

public class MonoBehaviorEventUtils : MonoBehaviour
{
    public string idDebug;
    public UnityEvent eventOnAwake;
    public UnityEvent eventOnStart;
    public UnityEvent eventOnDestroy;
    public UnityEvent eventOnEnable;
    public UnityEvent eventOnDisable;
    
    private void Awake()
    {
        eventOnAwake?.Invoke();   
    }

    // Start is called before the first frame update
    void Start()
    {
        eventOnStart?.Invoke();   
    }

    private void OnDestroy()
    {
        eventOnDestroy?.Invoke();   
    }

    private void OnEnable()
    {
        // if (!string.IsNullOrWhiteSpace(idDebug))
        // {
        //     Debug.Log($"MonoBehaviorEventUtils OnEnable {idDebug}");
        // }
        eventOnEnable?.Invoke();   
    }

    private void OnDisable()
    {
        // if (!string.IsNullOrWhiteSpace(idDebug))
        // {
        //     Debug.Log($"MonoBehaviorEventUtils OnDisable {idDebug}");
        // }
        eventOnDisable?.Invoke();   
    }

    [Button]
    public void LogSth(string log)
    {
        Debug.Log("Mono Utils " + log);
    }

}
