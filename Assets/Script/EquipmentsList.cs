using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentsList : MonoBehaviour
{
    public static EquipmentsList intance;

    public List<EquipmentData> equipments;

    public EquipmentsList()
    {
        if (intance == null)
            intance = this;
        else
            Destroy(gameObject);
    }

}
