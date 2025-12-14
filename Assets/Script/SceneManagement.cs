using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagement : MonoBehaviour
{
    public AudioSource audioSource;

    public void LoadScene(string SceneName)
    {
        if (audioSource != null)
        {
            audioSource.Play();
            StartCoroutine(LoadSceneAfterDelay(SceneName, 0.1f));
        }
        else
        {
            SceneManager.LoadScene(SceneName);
        }
    }

    private IEnumerator LoadSceneAfterDelay(string SceneName, float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(SceneName);
    }

    public void ExitApp(){
        Application.Quit();
    }
}
