using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonAnimationTrigger : MonoBehaviour
{
    private Skeleton skeleton => GetComponentInParent<Skeleton>();

    private void AttackOverTrigger()
    {
        skeleton.AttackOverTrigger();
    }

    private void HitOverTrigger()
    {
        skeleton.HitOverTrigger();
    }

    private void AttackedPlayer()
    {
        skeleton.AttackedPlayer();
    }

}
