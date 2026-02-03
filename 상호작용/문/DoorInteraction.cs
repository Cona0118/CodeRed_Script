using System.Collections;
using UnityEngine;
using UnityEngine.UI;


public class DoorInteraction : MonoBehaviour
{
    public bool isOpen = false;
    public Animator anim;

    private void Start()
    {
        if(anim == null)
        {
            anim = GetComponent<Animator>();
        }
    }

    public void openDoor()
    {
        if (!isOpen)
        {
            anim.SetBool("isOpen", true);
            isOpen = true;
        }
    }
}
