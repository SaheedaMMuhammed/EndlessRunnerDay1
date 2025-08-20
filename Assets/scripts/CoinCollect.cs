using UnityEngine;

public class CoinCollect : MonoBehaviour
{
    [SerializeField] AudioSource coinFx;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {


            coinFx.Play();
            levelInfo.coinCount++;
            this.gameObject.SetActive(false);
        }
    }

}
