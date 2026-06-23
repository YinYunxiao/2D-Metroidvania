using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class Stats
{
    [SerializeField] private float baseValue;
    private float value;
    [SerializeField] private List<float> baseModifiers;
    [SerializeField] private List<float> equipmentModifiers;
    [SerializeField] private List<float> itemModifiers;

    public float GetValue()
    {
        value = baseValue;
        foreach (float modifier in equipmentModifiers)
        {
            value += modifier;
        }
        foreach (float modifier in baseModifiers)
        {
            value *= modifier;
        }
        foreach (float modifier in itemModifiers)
        {
            value *= modifier;
        }
        return value;
    }

    public void AddBaseModifier(float _modifier)
    {
        baseModifiers.Add(_modifier);
    }
    public void RemoveBaseModifier(float _modifier)
    {
        baseModifiers.Remove(_modifier);
    }

    public void AddEquipmentModifier(float _modifier)
    {
        equipmentModifiers.Add(_modifier);
    }
    public void RemoveEquipmentModifier(float _modifier)
    {
        equipmentModifiers.Remove(_modifier);
    }

    public void AddItemModifier(float _modifier)
    {
        itemModifiers.Add(_modifier);
    }
    public void RemoveItemModifier(float _modifier)
    {
        itemModifiers.Remove(_modifier);
    }
}
