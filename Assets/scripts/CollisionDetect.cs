using UnityEngine;
using System;
using System.Collections;
using UnityEngine.SceneManagement;
using TMPro;
public class CollisionDetect : MonoBehaviour
{
    [SerializeField] GameObject thePlayer;
    [SerializeField] GameObject playerAnim;
    [SerializeField] AudioSource collisionFx;
    [SerializeField] GameObject cam;
    [SerializeField] GameObject fade;
    [SerializeField] GameObject lastScore;
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        StartCoroutine("collisionEnd");
        lastScore.SetActive(false);
    }

    IEnumerator collisionEnd()
    {
        thePlayer.GetComponent<PlayerMovement>().enabled = false;
        collisionFx.Play();
        playerAnim.GetComponent<Animator>().Play("Stumble Backwards");
        cam.GetComponent<Animator>().Play("camAnimator");
        yield return new WaitForSeconds(3);
        fade.SetActive(true);
        
        lastScore.SetActive(true);
        lastScore.GetComponent<TextMeshProUGUI>().text = levelInfo.coinCount.ToString();
        yield return new WaitForSeconds(4);
        SceneManager.LoadScene(0);


    }
}
