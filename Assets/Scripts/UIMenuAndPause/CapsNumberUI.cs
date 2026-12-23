using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class CapsNumberUI : MonoBehaviour
{

    private TextMeshProUGUI capText;
    

    void Start()
    {
        capText = GetComponent<TextMeshProUGUI>();
        PlayerInventory plInv = FindObjectOfType<PlayerInventory>();
        if (plInv != null)
        {
            UpdateCapText(plInv);
        }
    }

    public void UpdateCapText(PlayerInventory playerInventory)
    {
        capText.text = playerInventory.capNumber.ToString();
    }
}
