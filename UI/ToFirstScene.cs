using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine;

public class ToFirstScene : MonoBehaviour
{
    public Button Button;
    public string targetScene;

    void Start()
    {
        Button.onClick.AddListener(GoFirstScene);
    }

    void GoFirstScene()
    {
        Debug.Log("¿©±â");
        Time.timeScale = 1f;
        SceneManager.LoadScene(targetScene);
    }
}
