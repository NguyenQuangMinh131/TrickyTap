using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using UnityEngine;

namespace LoogLib.Utils
{

    public class RegisterGOAddress : MonoBehaviour
    {
        public GameObjectVariable gameObjectAddress;
        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        private void OnEnable()
        {
            if (gameObjectAddress != null)
            {
                gameObjectAddress.Value = gameObject;
            }
        }

        private void OnDisable()
        {
            if (gameObjectAddress != null && gameObject.Equals(gameObjectAddress.Value))
            {
                gameObjectAddress.Value = null;
            }
        }
    }

}