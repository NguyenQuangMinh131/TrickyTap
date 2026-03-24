using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestCrashlytic : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MakeCrash(){
        throw new System.Exception("Test exception; please ignore");
    }
}
