using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI gemCount;
    [SerializeField] private List<GameObject> Health;

    private void Update()
    {
        GemCount();
        HeathPlayer();
    }
    private void GemCount()
    {
        gemCount.text  = Player.Instance.Diamond.ToString() ;

    }
    private void HeathPlayer()
    {
        
        for (int i = 0; i < Health.Count - Player.Instance.maxHealth; i++) 
        {
            if(Player.Instance.maxHealth >= 0)
            {
                Health[i].SetActive(false);
            }
            
        }
    }
}
