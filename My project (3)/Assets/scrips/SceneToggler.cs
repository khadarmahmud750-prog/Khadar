using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class SceneToggler : MonoBehaviour
{
public void Play()
{
SceneManager.LoadScene("ARScene");
}

public void Quit()
{
Application.Quit();
}
}
