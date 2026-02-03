using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exit : MonoBehaviour
{
    private Coroutine playerClear;
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Player p = other.GetComponent<Player>();

            if(playerClear == null)
            {
                p.smokeOverlay.gameObject.SetActive(false);
                p.finished = true;
                p.resultUI.clearType = 1;
                playerClear = StartCoroutine(p.DelayShowGameClearResult());
            }
        }
    }
}
