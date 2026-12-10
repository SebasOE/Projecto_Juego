using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Velocidad")]
    public float walkSpeed = 5f;
    public float runSpeed = 9f;
    public float speedIncreasePerCrumb = 0.5f;
    public float maxSpeed = 15f;
    public float currentSpeed;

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
    private Camera playerCamera;

    private Vector2 movementInput;

    private float cameraYaw;
    private float cameraPitch = 15f;

    private bool girando = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerCamera = Camera.main;

        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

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

        // ESC para liberar el ratón
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Clic para recuperar el ratón
        if (Mouse.current != null &&
        Mouse.current.leftButton.wasPressedThisFrame &&
        Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        // ROTACION DE CAMARA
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

        // MOVIMIENTO WASD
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

        movementInput = Vector2.ClampMagnitude(
        movementInput,
        1f
        );

        // ANIMACION
        if (animadorHormiga != null)
        {
            bool seMueve = movementInput.sqrMagnitude > 0.01f || girando;
            animadorHormiga.SetBool("Walking", seMueve);
        }
    }

    void FixedUpdate()
    {
        // Direccion segun la camara
        Quaternion cameraRotation =
        Quaternion.Euler(0f, cameraYaw, 0f);

        Vector3 forward =
        cameraRotation * Vector3.forward;

        Vector3 right =
        cameraRotation * Vector3.right;

        Vector3 direction =
        forward * movementInput.y +
        right * movementInput.x;

        // VELOCIDAD
        float movementSpeed = currentSpeed;

        if (Keyboard.current != null &&
        (Keyboard.current.leftShiftKey.isPressed ||
        Keyboard.current.rightShiftKey.isPressed))
        {
            movementSpeed = currentSpeed * (runSpeed / walkSpeed);
        }

        Vector3 velocity = direction * movementSpeed;

        rb.linearVelocity = new Vector3(
        velocity.x,
        rb.linearVelocity.y,
        velocity.z
        );

        // GIRAR HACIA DONDE CAMINA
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
        // SI ESTA QUIETA Y LA CAMARA SE GIRA MUCHO, LA HORMIGA TAMBIEN GIRA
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

    void LateUpdate()
    {
        if (playerCamera == null)
            return;

        Vector3 target =
        transform.position +
        Vector3.up * cameraHeight;

        Quaternion rotation =
        Quaternion.Euler(
        cameraPitch,
        cameraYaw,
        0f
        );

        Vector3 offset =
        rotation * new Vector3(
        0f,
        0f,
        -cameraDistance
        );

        playerCamera.transform.position = target + offset;

        playerCamera.transform.LookAt(target);
    }

    // MEJORA DE VELOCIDAD
    public void IncreaseSpeed()
    {
        currentSpeed += speedIncreasePerCrumb;

        currentSpeed = Mathf.Min(
        currentSpeed,
        maxSpeed
        );

        Debug.Log("Velocidad actual: " + currentSpeed);
    }
}