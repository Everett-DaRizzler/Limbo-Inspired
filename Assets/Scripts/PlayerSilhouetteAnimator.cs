using UnityEngine;

/// <summary>
/// Gives the small silhouette a readable walk, airborne pose, landing compression, and death pose
/// without coupling presentation to the player physics controller.
/// </summary>
public sealed class PlayerSilhouetteAnimator : MonoBehaviour
{
    public Rigidbody2D body;
    public Transform rig;
    public Transform torso;
    public Transform head;
    public Transform backArm;
    public Transform frontArm;
    public Transform backLeg;
    public Transform frontLeg;
    public Transform eye;

    private bool grounded;
    private bool dead;
    private float landingPulse;
    private float facing = 1f;
    private bool poseCached;
    private Vector3 headBasePosition;
    private Vector3 torsoBasePosition;

    public void SetState(bool isGrounded, float currentLandingPulse, bool isDead)
    {
        grounded = isGrounded;
        landingPulse = currentLandingPulse;
        dead = isDead;
    }

    private void LateUpdate()
    {
        if (body == null || rig == null) return;
        CachePose();

        var horizontalSpeed = body.linearVelocity.x;
        if (Mathf.Abs(horizontalSpeed) > 0.08f) facing = Mathf.Sign(horizontalSpeed);
        transform.localScale = new Vector3(facing, 1f, 1f);

        if (dead)
        {
            PoseDeath();
            return;
        }

        var speed01 = Mathf.Clamp01(Mathf.Abs(horizontalSpeed) / 5.2f);
        var airborne = !grounded;
        var phase = Time.time * (5.2f + speed01 * 10f);
        var stride = Mathf.Sin(phase) * speed01;
        var squash = 1f - landingPulse * 0.18f;
        var stretch = airborne ? 1f + Mathf.Clamp01(Mathf.Abs(body.linearVelocity.y) / 12f) * 0.09f : 1f;
        var bob = grounded ? Mathf.Abs(Mathf.Sin(phase)) * speed01 * 0.045f : 0f;

        rig.localScale = new Vector3(squash, stretch / squash, 1f);
        rig.localPosition = new Vector3(0f, bob - landingPulse * 0.085f, 0f);
        rig.localRotation = Quaternion.Euler(0f, 0f, airborne ? -horizontalSpeed * 1.65f : -horizontalSpeed * 0.65f);
        torso.localPosition = torsoBasePosition + new Vector3(0f, bob * 0.20f, 0f);
        head.localPosition = headBasePosition + new Vector3(0f, bob * 0.30f, 0f);
        head.localRotation = Quaternion.Euler(0f, 0f, -stride * 2f + (airborne ? horizontalSpeed * 0.4f : 0f));

        if (airborne)
        {
            var rise = Mathf.Clamp(body.linearVelocity.y / 10f, -1f, 1f);
            SetRotation(backLeg, 14f + rise * 17f);
            SetRotation(frontLeg, -24f + rise * 17f);
            SetRotation(backArm, -24f - rise * 10f);
            SetRotation(frontArm, 29f - rise * 10f);
            return;
        }

        SetRotation(backLeg, 13f + stride * 31f);
        SetRotation(frontLeg, -8f - stride * 31f);
        SetRotation(backArm, -8f - stride * 24f);
        SetRotation(frontArm, 10f + stride * 24f);
    }

    private void CachePose()
    {
        if (poseCached) return;
        if (head != null) headBasePosition = head.localPosition;
        if (torso != null) torsoBasePosition = torso.localPosition;
        poseCached = true;
    }

    private void PoseDeath()
    {
        rig.localScale = Vector3.one;
        rig.localPosition = new Vector3(0f, -0.03f, 0f);
        rig.localRotation = Quaternion.Euler(0f, 0f, 8f);
        SetRotation(backLeg, 42f);
        SetRotation(frontLeg, -34f);
        SetRotation(backArm, -48f);
        SetRotation(frontArm, 52f);
    }

    private static void SetRotation(Transform joint, float z)
    {
        if (joint != null) joint.localRotation = Quaternion.Euler(0f, 0f, z);
    }
}
