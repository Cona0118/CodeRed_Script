using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Extinguisher : MonoBehaviour
{
    [Header("소화기 사용 옵션")]
    public float holdDuration = 2.0f; // E 키 누르고 있어야 하는 시간
    private float holdTimer = 0.0f;
    public bool canUserFireEx = false; // 소화기 사용 가능 여부
    public bool heldingItem = false;
    private bool isPressKey = false;

    [Header("애니메이션 bool")]
    public bool isActivated = false;
    public Animator animator;

    [Header("안전핀")]
    public GameObject safeKey;

    [Header("노즐 오브젝트")]
    public GameObject canNotUse;
    public GameObject canUse;

    [Header("카메라 스크립트")]
    public CameraController cc;


    void Update()
    {
        if (cc == null)
        {
            cc = FindObjectOfType<CameraController>();
            cc.HoldingUI.GetComponent<Slider>().value = 0f;
        }

        if (heldingItem)
        {
            if (!cc.doOnlyOnce)
            {
                cc.HintUI.GetComponent<HintUI>().isAlreadyShow = false;
                cc.HintUI.SetActive(true);
                cc.HintUIText.text = "우클릭을 눌러\n안전핀 제거";

                animator = GetComponent<Animator>();
                canNotUse.SetActive(!canUserFireEx);
                canUse.SetActive(canUserFireEx);

                cc.doOnlyOnce = true;
            }

            if (canUserFireEx) return;

            if (cc.HoldingUI != null)
                cc.HoldingUI.GetComponent<Slider>().value = holdTimer / holdDuration;

            if (Input.GetMouseButton(1))
            {
                if(holdTimer < holdDuration)
                {
                    cc.HoldingUI.SetActive(true);
                }

                if (!isPressKey)
                {
                    isPressKey = true;
                    holdTimer = 0.0f;
                }

                holdTimer += Time.deltaTime;


                if (!isActivated && holdTimer >= holdDuration)
                {
                    cc.HoldingUI.SetActive(false);

                    isActivated = true;

                    animator.SetBool("KeyOpen", true);
                }
            }
            else
            {
                cc.HoldingUI.SetActive(false);

                if (holdTimer >= holdDuration) return;

                isPressKey = false;
                holdTimer = 0.0f;
            }
        }
    }

    public void useFireEx() {
        safeKey.SetActive(false);
        canUserFireEx = true;
        canNotUse.SetActive(!canUserFireEx);
        canUse.SetActive(canUserFireEx);
        cc.HoldingUI.SetActive(false);
    }
}
