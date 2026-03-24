using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using UnityEngine;

namespace LoogLib.Utils
{

    public class RegisterCollection : MonoBehaviour
    {
        public GameObjectCollection collection;

        private void OnEnable()
        {
            collection.Add(gameObject);
        }

        private void OnDisable()
        {
            Remove();
        }

        public void Remove()
        {
            collection.Remove(gameObject);
        }
    }

}