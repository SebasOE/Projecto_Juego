
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Velocidad")]
    public float walkSpeed = 5f;
    public float runSpeed = 9f;
    public float speedIncreasePerCrumb = 0.5f;
    public float maxSpeed = 15f;
    public float currentSpeed;

    [Header("Movimiento en el aire")]
    public float airAcceleration = 12f;
    public float airDeceleration = 2f;
    public LayerMask groundMask = ~0;

    [Header("Camara")]
    public float mouseSensitivity = 0.15f;
    public float cameraDistance = 5f;
    public float cameraHeight = 1.5f;
    public float minCameraAngle = -20f;
    public float maxCameraAngle = 60f;
    public float rotationSpeed = 10f;
    public float anguloParaGirar = 60f;

    [Header("Animacion")]
    public Animator animadorHormiga;

    private Rigidbody rb;
    private Collider playerCollider;
    private Camera playerCamera;

    private Vector2 movementInput;

    private float cameraYaw;
    private float cameraPitch = 15f;

    private bool girando = false;
    private bool grounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerCollider = GetComponent<Collider>();
        playerCamera = Camera.main;

        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        currentSpeed = walkSpeed;

        if (playerCamera != null)
            cameraYaw = playerCamera.transform.eulerAngles.y;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame &&
            Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (Cursor.lockState == CursorLockMode.Locked &&
            Mouse.current != null)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();

            cameraYaw += mouseDelta.x * mouseSensitivity;
            cameraPitch -= mouseDelta.y * mouseSensitivity;

            cameraPitch = Mathf.Clamp(
                cameraPitch,
                minCameraAngle,
                maxCameraAngle
            );
        }

        movementInput = Vector2.zero;

        if (Keyboard.current.wKey.isPressed ||
            Keyboard.current.upArrowKey.isPressed)
            movementInput.y += 1;

        if (Keyboard.current.sKey.isPressed ||
            Keyboard.current.downArrowKey.isPressed)
            movementInput.y -= 1;

        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
            movementInput.x -= 1;

        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
            movementInput.x += 1;

        movementInput = Vector2.ClampMagnitude(movementInput, 1f);

        if (animadorHormiga != null)
        {
            bool seMueve = movementInput.sqrMagnitude > 0.01f || girando;
            animadorHormiga.SetBool("Walking", seMueve);
        }
    }

    void FixedUpdate()
    {
        ComprobarSuelo();

        Quaternion cameraRotation =
            Quaternion.Euler(0f, cameraYaw, 0f);

        Vector3 forward = cameraRotation * Vector3.forward;
        Vector3 right = cameraRotation * Vector3.right;

        Vector3 direction =
            forward * movementInput.y +
            right * movementInput.x;

        float movementSpeed = currentSpeed;

        if (Keyboard.current != null &&
            (Keyboard.current.leftShiftKey.isPressed ||
             Keyboard.current.rightShiftKey.isPressed))
        {
            movementSpeed = currentSpeed * (runSpeed / walkSpeed);
        }

        Vector3 velocidadActual = new Vector3(
            rb.linearVelocity.x,
            0f,
            rb.linearVelocity.z
        );

        if (grounded)
        {
            Vector3 velocity = direction * movementSpeed;

            rb.linearVelocity = new Vector3(
                velocity.x,
                rb.linearVelocity.y,
                velocity.z
            );
        }
        else
        {
            if (direction.sqrMagnitude > 0.01f)
            {
                Vector3 velocidadObjetivo = direction * movementSpeed;

                velocidadActual = Vector3.MoveTowards(
                    velocidadActual,
                    velocidadObjetivo,
                    airAcceleration * Time.fixedDeltaTime
                );
            }
            else
            {
                velocidadActual = Vector3.MoveTowards(
                    velocidadActual,
                    Vector3.zero,
                    airDeceleration * Time.fixedDeltaTime
                );
            }

            rb.linearVelocity = new Vector3(
                velocidadActual.x,
                rb.linearVelocity.y,
                velocidadActual.z
            );
        }

        if (direction.sqrMagnitude > 0.01f)
        {
            girando = false;

            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            rb.MoveRotation(
                Quaternion.Slerp(
                    rb.rotation,
                    targetRotation,
                    rotationSpeed * Time.fixedDeltaTime
                )
            );
        }
        else
        {
            float diferencia = Mathf.DeltaAngle(
                rb.rotation.eulerAngles.y,
                cameraYaw
            );

            if (Mathf.Abs(diferencia) > anguloParaGirar)
                girando = true;
            else if (Mathf.Abs(diferencia) < 2f)
                girando = false;

            if (girando)
            {
                Quaternion targetRotation =
                    Quaternion.Euler(0f, cameraYaw, 0f);

                rb.MoveRotation(
                    Quaternion.Slerp(
                        rb.rotation,
                        targetRotation,
                        rotationSpeed * Time.fixedDeltaTime
                    )
                );
            }
        }
    }

    void ComprobarSuelo()
    {
        Bounds bounds = playerCollider.bounds;

        Vector3 origen = bounds.center +
            Vector3.up * (bounds.extents.y + 0.05f);

        float distancia = bounds.extents.y * 2f + 0.2f;

        int mascara = groundMask.value & ~(1 << gameObject.layer);

        grounded = Physics.Raycast(
            origen,
            Vector3.down,
            distancia,
            mascara,
            QueryTriggerInteraction.Ignore
        );
    }

    void LateUpdate()
    {
        if (playerCamera == null)
            return;

        Vector3 target =
            transform.position + Vector3.up * cameraHeight;

        Quaternion rotation =
            Quaternion.Euler(cameraPitch, cameraYaw, 0f);

        Vector3 offset =
            rotation * new Vector3(0f, 0f, -cameraDistance);

        playerCamera.transform.position = target + offset;
        playerCamera.transform.LookAt(target);
    }

    public void IncreaseSpeed()
    {
        currentSpeed += speedIncreasePerCrumb;
        currentSpeed = Mathf.Min(currentSpeed, maxSpeed);

        Debug.Log("Velocidad actual: " + currentSpeed);
    }
}
