using UnityEngine;

public sealed class AtmosphericCamera : MonoBehaviour
{
    public Transform target;
    public float smoothTime = 0.22f;
    public float lookAhead = 1.4f;
    public float framingOffset = 0f;
    private Vector3 velocity;
    private float baseY;
    private Rigidbody2D targetBody;

    private void Start()
    {
        baseY = transform.position.y;
    }

    private void LateUpdate()
    {
        if (target == null) return;
        if (targetBody == null) targetBody = target.GetComponent<Rigidbody2D>();
        var horizontalVelocity = targetBody != null ? targetBody.linearVelocity.x : 0f;
        var desired = new Vector3(target.position.x + framingOffset + Mathf.Clamp(horizontalVelocity * 0.18f, -lookAhead, lookAhead), baseY + Mathf.Clamp(target.position.y - 0.2f, -1.1f, 1.2f), -10f);
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
        transform.position += new Vector3(0, Mathf.Sin(Time.time * 0.35f) * 0.008f, 0);
    }
}
