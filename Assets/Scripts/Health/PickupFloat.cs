using UnityEngine;

public class PickupFloat : MonoBehaviour
{
    [SerializeField] private float floatSpeed = 2f;
    [SerializeField] private float floatHeight = 0.1f;
    [SerializeField] private float rotateSpeed = 50f;

    private Vector3 startPos;

    private void Awake()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);
    }
}