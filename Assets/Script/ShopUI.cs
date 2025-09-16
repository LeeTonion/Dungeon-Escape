using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopUI : MonoBehaviour
{

    [SerializeField] private TextMeshProUGUI PlayerGem;
    [SerializeField] private Button Flame_Sword;
    [SerializeField] private Button Boots_Of_Fight;
    [SerializeField] private Button Key_To_Castle;
    [SerializeField] private Button BuyIteam;


    private Item selectedItem;

    private void Start()
    {

        Flame_Sword.onClick.AddListener(() => {
            SelectItem(Flame_Sword, Boots_Of_Fight, Key_To_Castle);
            selectedItem = Flame_Sword.GetComponent<Item>();
        });
        Boots_Of_Fight.onClick.AddListener(() => {
            SelectItem(Boots_Of_Fight, Key_To_Castle, Flame_Sword);
            selectedItem = Boots_Of_Fight.GetComponent<Item>();
        });
        Key_To_Castle.onClick.AddListener(() => {
            SelectItem(Key_To_Castle, Flame_Sword, Boots_Of_Fight);
            selectedItem = Key_To_Castle.GetComponent<Item>();
        });



        BuyIteam.onClick.AddListener(() => { Shop.Instance.BuyIteam(selectedItem); });
        

    }
    private void Update()
    {
        PlayerGem.text = " " + Player.Instance.Diamond.ToString() + "G";
    }

    private void SelectItem(Button selected, Button other1, Button other2)
    {

        selected.interactable = false;
        selected.gameObject.GetComponentInChildren<Image>().enabled = true;
        other1.gameObject.GetComponentInChildren<Image>().enabled = false;
        other2.gameObject.GetComponentInChildren<Image>().enabled = false;
        other1.interactable = true;
        other2.interactable = true;
    }


}
