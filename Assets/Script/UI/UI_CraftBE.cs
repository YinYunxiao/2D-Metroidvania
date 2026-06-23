using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_CraftBE : MonoBehaviour
{
    public void Craft()
    {
        transform.parent.GetComponent<UI_CraftingInfo>().Craft();
    }
}
