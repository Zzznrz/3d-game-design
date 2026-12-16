using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[DefaultExecutionOrder(-100)]
public class HarborExplorer : MonoBehaviour
{
    public Transform visual;
    public Camera followCamera;
    public Animator animator;
    public Vector3[] testSpawns;
    public float walkSpeed = 3f;
    public float runSpeed = 5.5f;
    public float jumpHeight = 1f;
    public float cameraDistance = 3.2f;
    public bool inputBlocked;

    private CharacterController controller;
    private float yaw;
    private float pitch = 3f;
    private float verticalSpeed;
    public float VerticalSpeed => verticalSpeed;
    private int jumpsRemaining = 2;
    private Vector3 spawn;
    private bool controlsActive = true;

    private void Start()
    {
        if (animator && GameObject.Find("Imagination Bar")) gameObject.AddComponent<HarborCombat>();
        controller = GetComponent<CharacterController>();
        spawn = transform.position;
        yaw = visual.eulerAngles.y;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (inputBlocked) return;
        var keyboard = Keyboard.current;
        var mouse = Mouse.current;
        if (keyboard == null || mouse == null) return;
        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            controlsActive = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        if (mouse.leftButton.wasPressedThisFrame)
        {
            controlsActive = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        if (!controlsActive) return;

        var look = mouse.delta.ReadValue();
        if (Cursor.lockState == CursorLockMode.Locked || mouse.rightButton.isPressed)
        {
            yaw += look.x * 0.12f;
            pitch = Mathf.Clamp(pitch - look.y * 0.12f, -25f, 65f);
        }
        var input = new Vector3((keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f), 0f,
            (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f));
        var direction = Quaternion.Euler(0f, yaw, 0f) * Vector3.ClampMagnitude(input, 1f);

        // 默认跑步，按住 Shift 静步。
        bool walking = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
        if (animator != null)
        {
            float animSpeed = 0f;

            if (input.sqrMagnitude > 0.01f)
            {
                animSpeed = walking ? 1f : 2f;
            }

            animator.SetFloat("Speed", animSpeed);
        }

        if (direction.sqrMagnitude > 0.01f)
            visual.rotation = Quaternion.RotateTowards(visual.rotation, Quaternion.LookRotation(direction), 540f * Time.deltaTime);
        if (controller.isGrounded && verticalSpeed <= 0f)
        {
            verticalSpeed = -2f;
            jumpsRemaining = 2;
        }
        if (keyboard.spaceKey.wasPressedThisFrame && jumpsRemaining > 0)
        {
            verticalSpeed = Mathf.Sqrt(jumpHeight * 44f);
            jumpsRemaining--;
        }
        verticalSpeed -= 22f * Time.deltaTime;
        var speed = walking ? walkSpeed : runSpeed;
        var collisions = controller.Move((direction * speed + Vector3.up * verticalSpeed) * Time.deltaTime);
        if ((collisions & CollisionFlags.Above) != 0 && verticalSpeed > 0f) verticalSpeed = 0f;

        if (keyboard.f1Key.wasPressedThisFrame) Teleport(0);
        if (keyboard.f2Key.wasPressedThisFrame) Teleport(1);
        if (keyboard.f3Key.wasPressedThisFrame) Teleport(2);
        if (keyboard.rKey.wasPressedThisFrame || transform.position.y < -20f) ResetPosition(spawn);
    }

    private void LateUpdate()
    {
        if (followCamera == null) return;
        var pivot = transform.position + Vector3.up * 1.35f;
        var shoulder = Quaternion.Euler(0, yaw, 0) * Vector3.right;
        if (animator && !Physics.SphereCast(pivot, .16f, shoulder, out _, .52f, ~(1 << 2), QueryTriggerInteraction.Ignore))
            pivot += shoulder * .52f;
        var direction = -(Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward);
        var backfaces = Physics.queriesHitBackfaces;
        Physics.queriesHitBackfaces = true;
        var distance = cameraDistance;
        if (Physics.SphereCast(pivot, 0.16f, direction, out var hit, distance, ~(1 << 2), QueryTriggerInteraction.Ignore))
            distance = Mathf.Max(0.2f, hit.distance - 0.1f);
        Physics.queriesHitBackfaces = backfaces;
        followCamera.transform.SetPositionAndRotation(pivot + direction * distance, Quaternion.LookRotation(-direction));
    }

    private void Teleport(int index)
    {
        if (testSpawns == null || index >= testSpawns.Length) return;
        spawn = testSpawns[index];
        ResetPosition(spawn);
    }

    private void ResetPosition(Vector3 position)
    {
        controller.enabled = false;
        transform.position = position;
        controller.enabled = true;
        verticalSpeed = 0f;
        jumpsRemaining = 2;
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
