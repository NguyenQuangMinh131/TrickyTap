using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace LoogLib.Utils
{

    public class EnableStateUtil : MonoBehaviour
    {
        public UnityEvent OnEnableEvents;
        public UnityEvent OnDisableEvents;

        void OnEnable()
        {
            OnEnableEvents?.Invoke();
        }

        void OnDisable()
        {
            OnDisableEvents?.Invoke();
        }
    }

}