using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenDoor : MonoBehaviour
{
    public Animator animator;

    public bool check_1 = false;
    public bool check_2 = false;
    public bool check_3 = false;

    BoxCollider box;

    public void Start()
    {
        if(box == null)
        {
            box = GetComponent<BoxCollider>();
        }
    }

    public void openDoor()
    {
        box.enabled = false;
        animator.SetBool("isOpen", true);
    }

    public void endOpenDoor()
    {
        box.enabled = true;
    }
}
