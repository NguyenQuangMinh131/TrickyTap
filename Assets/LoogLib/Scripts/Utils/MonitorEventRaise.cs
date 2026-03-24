using System;
using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using UnityEngine;
using UnityEngine.Events;

namespace LoogLib.Utils
{
	
	public class MonitorEventRaise : MonoBehaviour
	{
	    public GameEventBase[] eventMonitor;
	    public UnityEvent[] OnEventRaise;
	    private List<Action> actions;
	
	    // Start is called before the first frame update
	    void Start()
	    {
	
	    }
	
	    // Update is called once per frame
	    void Update()
	    {
	    }
	
	    private void RemoveAllListener()
	    {
	        if (eventMonitor == null || eventMonitor.Length == 0) return;
	        for (int i = eventMonitor.Length - 1; i >= 0; i--)
	        {
	            var e = eventMonitor[i];
	            int localI = i;
	            if (e == null) continue;
	            e.RemoveListener(actions[i]);
	            actions.RemoveAt(i);
	        }
	    }
	
	    private void OnEnable()
	    {
	        Setup();
	    }
	
	    private void OnDisable()
	    {
	        RemoveAllListener();
	    }
	
	    private void Setup()
	    {
	        if (eventMonitor == null || eventMonitor.Length == 0) return;
	        actions = new List<Action>();
	        for (int i = 0; i < eventMonitor.Length; i++)
	        {
	            var e = eventMonitor[i];
	            int localI = i;
	            if (e == null) continue;
	            actions.Add(delegate ()
	            {
	                if (OnEventRaise != null && OnEventRaise.Length > localI)
	                {
	                    OnEventRaise[localI]?.Invoke();
	                }
	            });
	            e.AddListener(actions[i]);
	        }
	
	    }
	}
}