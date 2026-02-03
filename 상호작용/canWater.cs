using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class canWater : MonoBehaviour
{
    public GameObject itemPlacer;

    public GameObject waterParticle;

    private Coroutine water;

    public Vector3 itemScale = new Vector3(1f, 1f, 1f);

    public void Start()
    {
        waterParticle.SetActive(false);
    }
    public void voidWaterFall()
    {
        if(water == null)
        {
            water = StartCoroutine(waterFall());
        }
    }
    public IEnumerator waterFall()
    {
        waterParticle.SetActive(true);

        yield return new WaitForSeconds(2.0f);

        water = null;
        waterParticle.SetActive(false);
    }
}
