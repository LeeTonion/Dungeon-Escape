using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Item : MonoBehaviour
{
    public int priceIteam;
    [SerializeField] private TextMeshProUGUI priceText;
    
    
   public virtual void Effect() { }

    private void Update()
    {
        priceText.text = priceIteam.ToString() + "G";
    }

}
