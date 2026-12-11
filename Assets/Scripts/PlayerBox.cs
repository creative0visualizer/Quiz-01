using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerBox : MonoBehaviour
{
    public static PlayerBox Current { get; private set; }

    [SerializeField] float moveSpeed = 6f;
    [SerializeField] float acceleration = 45f;
    [SerializeField] float turnSpeed = 720f;
    [SerializeField] float bumpForce = 7f;
    [SerializeField] Renderer body;
    [SerializeField] Wobble wobble;

    public Paint CurrentPaint { get; private set; } = Paint.None;
    public event Action<Paint> PaintChanged;

    Rigidbody rb;
    Vector3 wish;
    float stunTimer;

    void Awake()
    {
        Current = this;
        rb = GetComponent<Rigidbody>();
        PaintColors.Tint(body, PaintColors.Get(CurrentPaint));
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsOver)
        {
            wish = Vector3.zero;
            return;
        }

        Vector2 input = Vector2.zero;
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.leftArrowKey.isPressed || kb.aKey.isPressed) input.x -= 1f;
            if (kb.rightArrowKey.isPressed || kb.dKey.isPressed) input.x += 1f;
            if (kb.upArrowKey.isPressed || kb.wKey.isPressed) input.y += 1f;
            if (kb.downArrowKey.isPressed || kb.sKey.isPressed) input.y -= 1f;
        }
        if (Gamepad.current != null)
            input += Gamepad.current.leftStick.ReadValue();

        wish = new Vector3(input.x, 0f, input.y);
        if (wish.sqrMagnitude > 1f) wish.Normalize();
    }

    void FixedUpdate()
    {
        if (stunTimer > 0f)
        {
            stunTimer -= Time.fixedDeltaTime;
            return;
        }

        Vector3 v = rb.linearVelocity;
        Vector3 flat = new Vector3(v.x, 0f, v.z);
        flat = Vector3.MoveTowards(flat, wish * moveSpeed, acceleration * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector3(flat.x, v.y, flat.z);

        if (wish.sqrMagnitude > 0.01f)
        {
            Quaternion look = Quaternion.LookRotation(wish, Vector3.up);
            rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, look, turnSpeed * Time.fixedDeltaTime));
        }
    }

    public void SetPaint(Paint p)
    {
        if (p == CurrentPaint) return;

        CurrentPaint = p;
        PaintColors.Tint(body, PaintColors.Get(p));
        if (wobble) wobble.Pop(0.4f);
        Fx.Burst(transform.position + Vector3.up * 0.6f, PaintColors.Get(p), 18);
        Blip.Play(Blip.Sound.Gate);
        PaintChanged?.Invoke(p);
    }

    void OnCollisionEnter(Collision hit)
    {
        var buddy = hit.collider.GetComponentInParent<BuddyBox>();
        if (buddy == null) return;

        if (buddy.TryCatch(this)) return;

        // wrong color -> get pushed back a bit
        Vector3 away = transform.position - buddy.transform.position;
        away.y = 0f;
        if (away.sqrMagnitude < 0.001f) away = -transform.forward;
        rb.linearVelocity = Vector3.zero;
        rb.AddForce(away.normalized * bumpForce, ForceMode.VelocityChange);
        stunTimer = 0.3f;

        if (wobble) wobble.Pop(-0.3f);
        Blip.Play(Blip.Sound.Bonk);
        CameraRig.Shake(0.15f);
        HudView.Floater(transform.position, "Oops!", new Color(1f, 0.45f, 0.45f));
    }
}
