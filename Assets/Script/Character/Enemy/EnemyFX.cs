using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFX : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;

    [Header("FX Info")]
    [SerializeField] private Material hitFX;
    [SerializeField] private float FXDuration = 0.2f;
    private Material original;

    void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        original = spriteRenderer.material;
    }

    public IEnumerator HitFX()
    {
        Color color = spriteRenderer.color;

        spriteRenderer.material = hitFX;
        spriteRenderer.color = Color.white;

        yield return new WaitForSeconds(FXDuration);

        spriteRenderer.material = original;
        spriteRenderer.color = color;
    }

    public IEnumerator FreezeFX()
    {
        spriteRenderer.color = Color.white;
        spriteRenderer.material = hitFX;
        yield return new WaitForSeconds(FXDuration);
        spriteRenderer.material = original;
        spriteRenderer.color = Color.blue;
    }

    public IEnumerator ThunderStrikeFX()
    {
        spriteRenderer.color = Color.white;
        spriteRenderer.material = hitFX;
        yield return new WaitForSeconds(FXDuration);
        spriteRenderer.material = original;
        spriteRenderer.color = Color.yellow;
    }

    public IEnumerator FireFX()
    {
        spriteRenderer.color = Color.white;
        spriteRenderer.material = hitFX;
        yield return new WaitForSeconds(FXDuration);
        spriteRenderer.material = original;
        spriteRenderer.color = Color.red;
    }
}
