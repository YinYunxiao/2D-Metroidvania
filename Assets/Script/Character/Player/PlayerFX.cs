using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFX : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    [Header("FX Info")]
    [SerializeField] private Material material;
    [SerializeField] private float hitFXDuration = 0.2f;
    private Material original;

    void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        original = spriteRenderer.material;
    }

    public IEnumerator HitFX()
    {
        spriteRenderer.material = material;
        yield return new WaitForSeconds(hitFXDuration);
        spriteRenderer.material = original;
    }
}
