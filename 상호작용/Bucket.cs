using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bucket : MonoBehaviour
{
    public List<GameObject> buckets;
    public bool fullWater = false;
    public Animator anim;
    public AudioClip useWaterBucket;

    public void Start()
    {
        buckets[0].SetActive(true);
        buckets[1].SetActive(false);
        buckets[2].SetActive(false);
        buckets[3].SetActive(false);
        buckets[4].SetActive(false);

        if(anim == null)
        {
            anim = GetComponent<Animator>();
        }
    }

    public void OnCollisionEnter(Collision collision)
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if(rb != null)
        {
            rb.isKinematic = true;
        }
    }

    public void onAnimation()
    {
        anim.SetBool("isUse", true);
    }

    public void offAnimation()
    {
        anim.SetBool("isUse", false);
    }

    public void useWater()
    {
        SFXManager.Instance.PlaySFX(useWaterBucket);
    }

    public IEnumerator watering()
    {
        yield return new WaitForSeconds(0.5f);

        buckets[0].SetActive(false);
        buckets[1].SetActive(true);

        yield return new WaitForSeconds(0.5f);

        buckets[1].SetActive(false);
        buckets[2].SetActive(true);

        yield return new WaitForSeconds(0.5f);

        buckets[2].SetActive(false);
        buckets[3].SetActive(true);

        yield return new WaitForSeconds(0.5f);

        buckets[3].SetActive(false);
        buckets[4].SetActive(true);
        fullWater = true;
    }
}
