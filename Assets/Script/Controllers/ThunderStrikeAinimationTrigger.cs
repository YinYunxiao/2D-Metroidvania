using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThunderStrikeAinimationTrigger : MonoBehaviour
{
    private GameObject thunder;

    private void Start()
    {
        thunder = transform.parent.gameObject;
    }

    public void HitAinCalled()
    {
        Destroy(thunder);
    }

    public void ThunderHit()
    {
        thunder.GetComponent<ThunderStrikeController>().ThunderHit();
    }
}
