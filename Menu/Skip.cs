using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Skip : MonoBehaviour
{
    public string target;
    public void SkipScene()
    {
        SceneManager.LoadScene(target);
    }
}
