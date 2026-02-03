using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CKS : MonoBehaviour
{
    public List<Light> pointLights;
    public Animator anim;
    public float lighting;

    void Start()
    {  
        if(anim == null)
        {
            anim = GetComponent<Animator>();
        }
    }

    public void shutDownElectric()
    {
        Debug.Log("¿©±â4");
        anim.SetBool("DownElectric", true);
    }

    public void offElectric()
    {
        foreach(var light in pointLights)
        {
            light.intensity = lighting;
        }
    }
}
