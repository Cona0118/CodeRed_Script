using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightController : MonoBehaviour
{
    public List<Light> pointLights;

    public void Start()
    {
        offElectric();
    }

    public void offElectric()
    {
        foreach (var light in pointLights)
        {
            StartCoroutine(lightGone(light));
        }
    }

    public IEnumerator lightGone(Light light)
    {
        yield return new WaitForSeconds(5f);

        light.intensity = 0.5f;

        yield return new WaitForSeconds(0.2f);

        light.intensity = 1f;

        yield return new WaitForSeconds(1f);

        light.intensity = 0.5f;

        yield return new WaitForSeconds(0.2f);

        light.gameObject.SetActive(false);
    }
}