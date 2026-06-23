using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    private GameObject cam;

    [SerializeField] private float parallaxEffect;

    private float lenth;
    private float xPosition;
    private float movedDistance;

    private void Start()
    {
        cam = GameObject.Find("Main Camera");
        xPosition = transform.position.x;
        lenth = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    private void Update()
    {
        movedDistance = cam.transform.position.x * (1 - parallaxEffect);
        transform.position = new Vector3(cam.transform.position.x * parallaxEffect + xPosition, transform.position.y, transform.position.z);
        if (movedDistance > xPosition + lenth)
            xPosition += lenth;
        else if (movedDistance < xPosition - lenth)
            xPosition -= lenth;
    }
}
