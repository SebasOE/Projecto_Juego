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

    [Header("Animacion")]
    public Animator animadorHormiga;
    [SerializeField] private Transform modeloHormiga;
    [SerializeField, Range(0f, 75f)] private float pendienteMaxima = 55f;
    [SerializeField, Min(0f)] private float suavizadoInclinacion = 12f;

    [Header("Aviso de recogida")]
    [SerializeField] private Sprite fondoAvisoRecogida;
    [SerializeField] private Font fuenteAvisoRecogida;

    private Rigidbody rb;
    private Collider playerCollider;
    private Camera playerCamera;
    private ShopUI shopUI;
    private Vector2 movementInput;
    private float cameraYaw;
    private float cameraPitch = 15f;
    private bool rotateWithCamera;

    private readonly RaycastHit[] impactosSuelo = new RaycastHit[16];
    private Vector3 normalContacto;
    private Vector3 normalSuelo = Vector3.up;
    private Vector3 normalVisual = Vector3.up;
    private Quaternion rotacionOriginalModelo;
    private EventCrumb migaCercana;
    private GUIStyle estiloAviso;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerCollider = GetComponent<Collider>();
        playerCamera = Camera.main;
        shopUI = FindFirstObjectByType<ShopUI>();

        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        currentSpeed = walkSpeed;

        if (modeloHormiga != null)
            rotacionOriginalModelo = modeloHormiga.localRotation;

        if (playerCamera != null)
            cameraYaw = playerCamera.transform.eulerAngles.y;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Keyboard teclado = Keyboard.current;
        migaCercana = null;
        if (teclado == null || Time.timeScale == 0f)
            return;

        if (shopUI != null && shopUI.TiendaAbierta)
        {
            movementInput = Vector2.zero;
            if (animadorHormiga != null)
                animadorHormiga.SetBool("Walking", false);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }

        if (teclado.leftCtrlKey.wasPressedThisFrame || teclado.rightCtrlKey.wasPressedThisFrame)
            rotateWithCamera = !rotateWithCamera;

        Mouse raton = Mouse.current;
        if (raton != null && raton.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (raton != null && Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 mouseDelta = raton.delta.ReadValue();
            cameraYaw += mouseDelta.x * mouseSensitivity;
            cameraPitch = Mathf.Clamp(cameraPitch - mouseDelta.y * mouseSensitivity, minCameraAngle, maxCameraAngle);
        }

        movementInput = Vector2.zero;
        if (teclado.wKey.isPressed || teclado.upArrowKey.isPressed)
            movementInput.y += 1;
        if (teclado.sKey.isPressed || teclado.downArrowKey.isPressed)
            movementInput.y -= 1;
        if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed)
            movementInput.x -= 1;
        if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed)
            movementInput.x += 1;

        movementInput = Vector2.ClampMagnitude(movementInput, 1f);
        if (animadorHormiga != null)
            animadorHormiga.SetBool("Walking", movementInput.sqrMagnitude > 0.01f);

        migaCercana = EventCrumb.BuscarCercana(transform.position);
        if (migaCercana != null && teclado.eKey.wasPressedThisFrame)
        {
            if (shopUI == null)
                shopUI = FindFirstObjectByType<ShopUI>();

            if (migaCercana.Recoger(shopUI))
                migaCercana = null;
        }
    }

    void FixedUpdate()
    {
        Quaternion cameraRotation = Quaternion.Euler(0f, cameraYaw, 0f);
        Vector3 direction = cameraRotation * new Vector3(movementInput.x, 0f, movementInput.y);
        float movementSpeed = currentSpeed;
        Keyboard teclado = Keyboard.current;
        if (teclado != null && (teclado.leftShiftKey.isPressed || teclado.rightShiftKey.isPressed) && walkSpeed > 0f)
            movementSpeed *= runSpeed / walkSpeed;

        bool grounded = ComprobarSuelo(out normalSuelo);
        Vector3 velocity = direction * movementSpeed;
        if (grounded)
        {
            velocity = Vector3.ProjectOnPlane(direction, normalSuelo).normalized * velocity.magnitude;
            if (rb.useGravity)
                rb.AddForce(-Vector3.ProjectOnPlane(Physics.gravity, normalSuelo), ForceMode.Acceleration);
        }
        else
        {
            if (velocity.sqrMagnitude > 0.01f && rb.SweepTest(velocity.normalized, out RaycastHit golpe,
                velocity.magnitude * Time.fixedDeltaTime + 0.05f, QueryTriggerInteraction.Ignore))
            {
                velocity = Vector3.ProjectOnPlane(velocity, golpe.normal);
            }

            velocity.y = rb.linearVelocity.y;
        }
        rb.linearVelocity = velocity;

        if (rotateWithCamera)
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, cameraRotation, rotationSpeed * Time.fixedDeltaTime));
    }

    void OnCollisionEnter(Collision collision)
    {
        OnCollisionStay(collision);
    }

    void OnCollisionStay(Collision collision)
    {
        if ((groundMask.value & (1 << collision.collider.gameObject.layer)) == 0)
            return;

        float minimoY = Mathf.Cos(pendienteMaxima * Mathf.Deg2Rad);
        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector3 normal = collision.GetContact(i).normal;
            if (normal.y >= minimoY && normal.y > normalContacto.y)
                normalContacto = normal;
        }
    }

    bool ComprobarSuelo(out Vector3 normal)
    {
        normal = normalContacto;
        normalContacto = Vector3.zero;
        if (normal.y > 0f)
            return true;

        Bounds bounds = playerCollider.bounds;
        float distancia = bounds.extents.y + 0.16f;
        int cantidad = Physics.RaycastNonAlloc(bounds.center, Vector3.down, impactosSuelo, distancia,
            groundMask, QueryTriggerInteraction.Ignore);
        float masCercano = float.PositiveInfinity;
        float minimoY = Mathf.Cos(pendienteMaxima * Mathf.Deg2Rad);
        normal = Vector3.up;

        for (int i = 0; i < cantidad; i++)
        {
            RaycastHit impacto = impactosSuelo[i];
            if (impacto.rigidbody == rb || impacto.normal.y < minimoY || impacto.distance >= masCercano)
                continue;

            masCercano = impacto.distance;
            normal = impacto.normal;
        }
        return masCercano < float.PositiveInfinity;
    }

    void LateUpdate()
    {
        if (modeloHormiga != null)
        {
            float mezcla = 1f - Mathf.Exp(-suavizadoInclinacion * Time.deltaTime);
            normalVisual = Vector3.Slerp(normalVisual, normalSuelo, mezcla);
            Transform padre = modeloHormiga.parent;
            Vector3 normalLocal = padre.InverseTransformDirection(normalVisual);
            modeloHormiga.localRotation = Quaternion.FromToRotation(Vector3.up, normalLocal) * rotacionOriginalModelo;
        }

        if (playerCamera == null)
            return;

        Vector3 target = transform.position + Vector3.up * cameraHeight;
        Quaternion rotation = Quaternion.Euler(cameraPitch, cameraYaw, 0f);
        playerCamera.transform.position = target + rotation * new Vector3(0f, 0f, -cameraDistance);
        playerCamera.transform.LookAt(target);
    }

    void OnGUI()
    {
        if (Event.current.type != EventType.Repaint || migaCercana == null || Time.timeScale == 0f ||
            (shopUI != null && shopUI.TiendaAbierta))
            return;

        if (estiloAviso == null)
        {
            estiloAviso = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                richText = false
            };
            if (fuenteAvisoRecogida != null)
                estiloAviso.font = fuenteAvisoRecogida;
        }

        float escala = Mathf.Clamp(Screen.height / 1080f, 0.45f, 2f);
        float ancho = Mathf.Min(330f * escala, Screen.width - 16f);
        float alto = ancho * (98f / 379f);
        Rect placa = new Rect((Screen.width - ancho) * 0.5f, Screen.height - 44f * escala - alto, ancho, alto);
        if (fondoAvisoRecogida != null)
            GUI.DrawTexture(placa, fondoAvisoRecogida.texture, ScaleMode.StretchToFill, true);

        estiloAviso.fontSize = Mathf.Max(11, Mathf.RoundToInt(ancho * 0.075f));
        estiloAviso.normal.textColor = new Color32(45, 22, 10, 255);
        Rect sombra = new Rect(placa.x, placa.y + 2f * escala, placa.width, placa.height);
        GUI.Label(sombra, "E  PARA RECOGER", estiloAviso);
        estiloAviso.normal.textColor = new Color32(255, 242, 207, 255);
        GUI.Label(placa, "E  PARA RECOGER", estiloAviso);
    }

    public void IncreaseSpeed()
    {
        currentSpeed = Mathf.Min(currentSpeed + speedIncreasePerCrumb, maxSpeed);
        Debug.Log("Velocidad actual: " + currentSpeed);
    }
}
