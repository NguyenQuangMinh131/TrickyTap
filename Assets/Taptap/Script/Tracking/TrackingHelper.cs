using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.Tracking
{
	
	public class TrackingHelper : MonoBehaviour
	{
		public float cooldown = 1f;
		private float _lastTimeSend;
		[ValueDropdown("GetDropdownValues")]
		public string eventName;
		private IEnumerable<string> GetDropdownValues()
		{
			
			foreach (FieldInfo field in typeof(ITDTracking.EVENT_NAME).GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy))
			{
				if (field.IsLiteral && !field.IsInitOnly)
				{
					yield return field.GetRawConstantValue().ToString();
				}
			}

		}
		public List<TrackingParam> trackingParams;

		private Dictionary<string, string> dictParams;

		private void Awake()
		{
			dictParams = new Dictionary<string, string>();
			foreach (var p in trackingParams)
			{
				dictParams.Add(p.paramName,p.paramValue);
			}
		}

		private void OnEnable()
		{
			if (TryGetComponent<Button>(out var btn))
			{
				btn.onClick.AddListener(SendTracking);
			}
		}

		private void OnDisable()
		{
			if (TryGetComponent<Button>(out var btn))
			{
				btn.onClick.RemoveListener(SendTracking);
			}
		}

		[Button]
		public void SendTracking()
		{
			if (_lastTimeSend != 0 && Time.realtimeSinceStartup - _lastTimeSend < cooldown)
			{
				return;
			}
			if(ITDTracking.Instance==null) return;
			_lastTimeSend = Time.realtimeSinceStartup;
			ITDTracking.Instance.LogEvent(eventName,dictParams);
		}
	}


	[System.Serializable]
	public class TrackingParam
	{
		[ValueDropdown("GetDropdownValues")]
		public string paramName = ITDTracking.EVENT_PARAM.NAME;
		private IEnumerable<string> GetDropdownValues()
		{
			
			foreach (FieldInfo field in typeof(ITDTracking.EVENT_PARAM).GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy))
			{
				if (field.IsLiteral && !field.IsInitOnly)
				{
					yield return field.GetRawConstantValue().ToString();
				}
			}

		}
		[ValueDropdown("GetDropdownParamValue")]
		public string paramValue;
		
		private IEnumerable<string> GetDropdownParamValue()
		{
			
			foreach (FieldInfo field in typeof(ITDTracking.EVENT_PARAM_VALUE).GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy))
			{
				if (field.IsLiteral && !field.IsInitOnly)
				{
					yield return field.GetRawConstantValue().ToString();
				}
			}

		}
	}
}