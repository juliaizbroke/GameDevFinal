using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PropellerController : MonoBehaviour
{
    public float spinSpeed = 1000f;
    
    // Update is called once per frame
    void Update()
    {
        // Spin the propeller around its z-axis
        transform.Rotate(0, 0, spinSpeed * Time.deltaTime);
    }
}