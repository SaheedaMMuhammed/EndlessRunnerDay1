using UnityEngine;

public class levelInfo : MonoBehaviour
{
    public static int coinCount = 0;
    [SerializeField] GameObject CoinDisplay;
    private void Update()
    {
        CoinDisplay.GetComponent<TMPro.TMP_Text>().text= coinCount.ToString();
    }
}
