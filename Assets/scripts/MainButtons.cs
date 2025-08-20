using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainButtons : MonoBehaviour
{
    [SerializeField] AudioSource buttonSelect;
    [SerializeField] GameObject fade;
    private void Awake()
    {
        fade.SetActive(false);
    }
    public void StartButton()
    {
        StartCoroutine("startTheLevel");
    }
    public void Quitbutton()
    {
        Application.Quit();
    }

    IEnumerator startTheLevel()
    {
        buttonSelect.Play();
        fade.SetActive(true);
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene(1);

    }
}
