using System;
using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using UnityEngine;

namespace  LoogLib.Utils
{
    public class AddictiveIntVariable : MonoBehaviour
    {
        public IntVariable value;

        private void OnEnable()
        {
            value.Value++;
        }

        private void OnDisable()
        {
            value.Value--;
        }
    }

}
