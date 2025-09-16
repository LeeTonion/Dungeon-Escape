using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Shop : MonoBehaviour
{
    public static Shop Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }
    [SerializeField] private GameObject UIShop;
    [SerializeField] private GameObject HUD;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            UIShop.SetActive(true);
            HUD.SetActive(false);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            UIShop.SetActive(false);
            HUD.SetActive(true);
        }
    }
    public void BuyIteam(Item value )
    {
        value.gameObject.SetActive(false);

        if (Player.Instance.Diamond >= value.priceIteam)
        {
            Player.Instance.SetDiamond(- value.priceIteam);
            value.Effect();
        }
        else
        {
            Debug.Log("kho theer mua");
        }
    }

}
