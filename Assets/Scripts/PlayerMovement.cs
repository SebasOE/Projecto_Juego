using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class PlayerMovement : MonoBehaviour
{
    internal const string EscenaCooperativa = "SampleScene";
    private const float VelocidadGiroJ2 = 115f;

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
    private DepositZone[] zonasDeposito;
    private bool cooperativo;
    private bool jugadorDos;
    private bool corriendo;
    private Vector2 movementInput;
    private float cameraYaw;
    private float cameraPitch = 15f;
    private bool rotateWithCamera;
    private bool enDeposito;
    private bool ControlTanque => jugadorDos || cooperativo;

    private readonly RaycastHit[] impactos = new RaycastHit[16];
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
        shopUI = FindFirstObjectByType<ShopUI>();
        zonasDeposito = FindObjectsByType<DepositZone>(FindObjectsSortMode.None);
        cooperativo = gameObject.scene.name == EscenaCooperativa && ModoJuego.cooperativo;

        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        currentSpeed = walkSpeed;
        if (modeloHormiga != null)
            rotacionOriginalModelo = modeloHormiga.localRotation;

        if (jugadorDos)
        {
            cameraYaw = transform.eulerAngles.y;
            cameraPitch = 19f;
            return;
        }

        playerCamera = Camera.main;
        if (playerCamera != null)
        {
            cameraYaw = playerCamera.transform.eulerAngles.y;
            if (cooperativo)
            {
                CrearSegundoJugador();
                cameraPitch = 19f;
            }
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void CrearSegundoJugador()
    {
        Vector3 inicio = transform.position - transform.right * 2.4f;
        PlayerMovement segundo = Instantiate(this, inicio, transform.rotation);
        segundo.name = "Hormiga J2";
        segundo.jugadorDos = true;
        Physics.IgnoreCollision(playerCollider, segundo.GetComponent<Collider>());

        Camera segundaCamara = Instantiate(playerCamera);
        segundaCamara.name = "Camara J2";
        segundaCamara.tag = "Untagged";
        if (segundaCamara.TryGetComponent(out AudioListener sonido))
            sonido.enabled = false;

        playerCamera.rect = new Rect(0f, 0f, 0.5f, 1f);
        segundaCamara.rect = new Rect(0.5f, 0f, 0.5f, 1f);
        segundo.playerCamera = segundaCamara;
#if UNITY_EDITOR && PRUEBA_COOP
        StartCoroutine(VerificarCooperativo(segundo));
#endif
    }

    void Update()
    {
        Keyboard teclado = Keyboard.current;
        movementInput = Vector2.zero;
        corriendo = false;
        migaCercana = null;
        enDeposito = false;
        if (teclado == null || Time.timeScale == 0f)
            return;

        bool interactuar = jugadorDos
            ? teclado.enterKey.wasPressedThisFrame || teclado.numpadEnterKey.wasPressedThisFrame
            : teclado.eKey.wasPressedThisFrame;
        foreach (DepositZone zona in zonasDeposito)
        {
            if (zona == null || !zona.Contiene(playerCollider))
                continue;
            enDeposito = true;
            break;
        }
        if (shopUI != null && shopUI.TiendaAbierta)
        {
            if (animadorHormiga != null)
                animadorHormiga.SetBool("Walking", false);
            if (interactuar && enDeposito)
                shopUI.InteractuarEnDeposito();
            return;
        }

        if (jugadorDos)
        {
            movementInput.x = Eje(teclado.rightArrowKey.isPressed, teclado.leftArrowKey.isPressed);
            movementInput.y = Eje(teclado.upArrowKey.isPressed, teclado.downArrowKey.isPressed);
            corriendo = teclado.rightShiftKey.isPressed;
        }
        else
        {
            if (!cooperativo)
                LeerCamaraPrincipal(teclado);
            movementInput.x = Eje(teclado.dKey.isPressed || (!cooperativo && teclado.rightArrowKey.isPressed),
                teclado.aKey.isPressed || (!cooperativo && teclado.leftArrowKey.isPressed));
            movementInput.y = Eje(teclado.wKey.isPressed || (!cooperativo && teclado.upArrowKey.isPressed),
                teclado.sKey.isPressed || (!cooperativo && teclado.downArrowKey.isPressed));
            movementInput = Vector2.ClampMagnitude(movementInput, 1f);
            corriendo = teclado.leftShiftKey.isPressed || (!cooperativo && teclado.rightShiftKey.isPressed);
        }

        if (animadorHormiga != null)
            animadorHormiga.SetBool("Walking", ControlTanque ? movementInput.y != 0f : movementInput.sqrMagnitude > 0.01f);

        if (shopUI == null)
            return;
        if (enDeposito)
        {
            if (interactuar)
                shopUI.InteractuarEnDeposito();
            return;
        }

        migaCercana = EventCrumb.BuscarCercana(transform.position);
        if (interactuar && migaCercana != null && migaCercana.Recoger(shopUI))
            migaCercana = null;
    }

    private static float Eje(bool positivo, bool negativo)
    {
        return (positivo ? 1f : 0f) - (negativo ? 1f : 0f);
    }

    private void LeerCamaraPrincipal(Keyboard teclado)
    {
        if (teclado.leftCtrlKey.wasPressedThisFrame || teclado.rightCtrlKey.wasPressedThisFrame)
            rotateWithCamera = !rotateWithCamera;

        Mouse raton = Mouse.current;
        if (raton == null)
            return;
        if (raton.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 delta = raton.delta.ReadValue();
            cameraYaw += delta.x * mouseSensitivity;
            cameraPitch = Mathf.Clamp(cameraPitch - delta.y * mouseSensitivity, minCameraAngle, maxCameraAngle);
        }
    }

    void FixedUpdate()
    {
        if (shopUI != null && shopUI.TiendaAbierta)
        {
            movementInput = Vector2.zero;
            corriendo = false;
        }

        Quaternion rumboCamara = Quaternion.Euler(0f, cameraYaw, 0f);
        Vector3 direction;
        if (ControlTanque)
        {
            float giro = movementInput.x * VelocidadGiroJ2 * Time.fixedDeltaTime;
            Quaternion rumbo = Quaternion.AngleAxis(giro, Vector3.up) * rb.rotation;
            if (giro != 0f)
                rb.MoveRotation(rumbo);
            direction = rumbo * Vector3.forward * movementInput.y;
        }
        else
        {
            direction = rumboCamara * new Vector3(movementInput.x, 0f, movementInput.y);
            if (rotateWithCamera)
                rb.MoveRotation(Quaternion.Slerp(rb.rotation, rumboCamara, rotationSpeed * Time.fixedDeltaTime));
        }

        float velocidad = corriendo && walkSpeed > 0f ? currentSpeed * runSpeed / walkSpeed : currentSpeed;
        Vector3 velocity = direction * velocidad;
        if (ComprobarSuelo(out normalSuelo))
        {
            velocity = Vector3.ProjectOnPlane(direction, normalSuelo).normalized * velocity.magnitude;
            if (rb.useGravity)
                rb.AddForce(-Vector3.ProjectOnPlane(Physics.gravity, normalSuelo), ForceMode.Acceleration);
        }
        else
        {
            if (velocity.sqrMagnitude > 0.01f && rb.SweepTest(velocity.normalized, out RaycastHit golpe,
                velocity.magnitude * Time.fixedDeltaTime + 0.05f, QueryTriggerInteraction.Ignore))
                velocity = Vector3.ProjectOnPlane(velocity, golpe.normal);

            velocity.y = rb.linearVelocity.y;
        }
        rb.linearVelocity = velocity;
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
        int cantidad = Physics.RaycastNonAlloc(bounds.center, Vector3.down, impactos, bounds.extents.y + 0.16f,
            groundMask, QueryTriggerInteraction.Ignore);
        float masCercano = float.PositiveInfinity;
        float minimoY = Mathf.Cos(pendienteMaxima * Mathf.Deg2Rad);
        normal = Vector3.up;
        for (int i = 0; i < cantidad; i++)
        {
            RaycastHit impacto = impactos[i];
            if (EsHormiga(impacto) || impacto.normal.y < minimoY || impacto.distance >= masCercano)
                continue;

            masCercano = impacto.distance;
            normal = impacto.normal;
        }
        return masCercano < float.PositiveInfinity;
    }

    private static bool EsHormiga(RaycastHit impacto)
    {
        return impacto.rigidbody != null && impacto.rigidbody.TryGetComponent<PlayerMovement>(out _);
    }

    void LateUpdate()
    {
        if (modeloHormiga != null)
        {
            float mezcla = 1f - Mathf.Exp(-suavizadoInclinacion * Time.deltaTime);
            normalVisual = Vector3.Slerp(normalVisual, normalSuelo, mezcla);
            Vector3 normalLocal = modeloHormiga.parent.InverseTransformDirection(normalVisual);
            modeloHormiga.localRotation = Quaternion.FromToRotation(Vector3.up, normalLocal) * rotacionOriginalModelo;
        }

        if (playerCamera == null)
            return;

        if (ControlTanque)
            cameraYaw = Mathf.LerpAngle(cameraYaw, transform.eulerAngles.y, 1f - Mathf.Exp(-9f * Time.deltaTime));
        Vector3 target = transform.position + Vector3.up * cameraHeight;
        Quaternion rotation = Quaternion.Euler(cameraPitch, cameraYaw, 0f);
        Vector3 offset = rotation * Vector3.back;
        float distancia = ControlTanque ? DistanciaCamaraJ2(target, offset) : cameraDistance;
        playerCamera.transform.position = target + offset * distancia;
        playerCamera.transform.LookAt(target);
    }

    private float DistanciaCamaraJ2(Vector3 objetivo, Vector3 direccion)
    {
        float distancia = cameraDistance * 1.12f;
        int cantidad = Physics.SphereCastNonAlloc(objetivo, 0.22f, direccion, impactos, distancia,
            groundMask, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < cantidad; i++)
        {
            if (!EsHormiga(impactos[i]))
                distancia = Mathf.Min(distancia, Mathf.Max(0.38f, impactos[i].distance - 0.12f));
        }
        return distancia;
    }

    void OnGUI()
    {
        if (Event.current.type != EventType.Repaint || Time.timeScale == 0f || playerCamera == null)
            return;

        Rect mitad = playerCamera.pixelRect;
        float escala = Mathf.Clamp(Screen.height / 1080f, 0.45f, 2f);
        bool tiendaAbierta = shopUI != null && shopUI.TiendaAbierta;
        if (cooperativo && !tiendaAbierta)
        {
            if (!jugadorDos)
            {
                Color anterior = GUI.color;
                GUI.color = new Color32(32, 22, 16, 255);
                GUI.DrawTexture(new Rect(mitad.xMax - 2f, 0f, 4f, Screen.height), Texture2D.whiteTexture);
                GUI.color = anterior;
            }
            PintarAviso(new Rect(mitad.center.x - 41f * escala, 24f * escala, 82f * escala, 35f * escala),
                jugadorDos ? "J2" : "J1", escala, 21f);
        }

        string tecla = jugadorDos ? "ENTER" : "E";
        string accion = tiendaAbierta
            ? (enDeposito ? "PARA DEPOSITAR" : null)
            : (enDeposito ? "PARA ABRIR TIENDA" : (migaCercana != null ? "PARA RECOGER" : null));
        if (accion == null)
            return;

        float ancho = Mathf.Min(365f * escala, mitad.width - 16f);
        float alto = ancho * (98f / 379f);
        Rect placa = new Rect(mitad.center.x - ancho * 0.5f, Screen.height - 44f * escala - alto, ancho, alto);
        PintarAviso(placa, tecla + "  " + accion, escala, Mathf.Min(25f, ancho * 0.068f / escala));
    }

    private void PintarAviso(Rect placa, string texto, float escala, float tamanio)
    {
        if (estiloAviso == null)
        {
            estiloAviso = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            if (fuenteAvisoRecogida != null)
                estiloAviso.font = fuenteAvisoRecogida;
        }
        if (fondoAvisoRecogida != null)
            GUI.DrawTexture(placa, fondoAvisoRecogida.texture, ScaleMode.StretchToFill, true);

        estiloAviso.fontSize = Mathf.Max(10, Mathf.RoundToInt(tamanio * escala));
        estiloAviso.normal.textColor = new Color32(45, 22, 10, 255);
        GUI.Label(new Rect(placa.x, placa.y + 2f * escala, placa.width, placa.height), texto, estiloAviso);
        estiloAviso.normal.textColor = new Color32(255, 242, 207, 255);
        GUI.Label(placa, texto, estiloAviso);
    }

    public void IncreaseSpeed()
    {
        currentSpeed = Mathf.Min(currentSpeed + speedIncreasePerCrumb, maxSpeed);
        Debug.Log("Velocidad actual: " + currentSpeed);
    }

#if UNITY_EDITOR
    private System.Collections.IEnumerator VerificarCooperativo(PlayerMovement segundo)
    {
        yield return new WaitForSecondsRealtime(0.6f);
        var teclado = InputSystem.AddDevice<Keyboard>();
        void Teclas(params Key[] teclas)
        {
            teclado.MakeCurrent();
            InputSystem.QueueStateEvent(teclado, new UnityEngine.InputSystem.LowLevel.KeyboardState(teclas));
        }
        void Verificar(bool bien, string mensaje)
        {
            if (!bien) throw new System.InvalidOperationException("PRUEBA COOP: " + mensaje);
        }
        void Colocar(PlayerMovement jugador, Vector3 posicion)
        {
            jugador.rb.linearVelocity = Vector3.zero;
            jugador.rb.position = posicion;
        }
        Vector3 SobreSuelo(float x, float z)
        {
            Collider suelo = FindFirstObjectByType<GeneradorMigajas>().zonaSpawn;
            Verificar(suelo.Raycast(new Ray(new Vector3(x, 70f, z), Vector3.down), out RaycastHit impacto, 150f), "falta suelo para la prueba");
            return impacto.point + Vector3.up * 1.24f;
        }
        EventCrumb CrearMiga(Vector3 posicion)
        {
            var miga = new GameObject("Miga de verificacion");
            miga.transform.position = posicion;
            return miga.AddComponent<EventCrumb>();
        }
        try
        {
            Verificar(playerCamera.rect.width == 0.5f && segundo.playerCamera.rect.x == 0.5f && shopUI.migajasObjetivo == 2500, "camaras o meta incorrectas");
            Colocar(this, SobreSuelo(-40f, 20f));
            Colocar(segundo, SobreSuelo(-25f, 20f));
            cameraYaw = 0f;
            segundo.rb.rotation = Quaternion.identity;
            segundo.cameraYaw = 0f;
            yield return new WaitForSecondsRealtime(0.26f);
            Vector3 inicio = rb.position;
            Teclas(Key.W, Key.LeftShift);
            yield return new WaitForSecondsRealtime(0.34f);
            Verificar(movementInput.y == 1f && corriendo && segundo.movementInput == Vector2.zero && !segundo.corriendo && rb.position.z > inicio.z + 0.35f, "W y Shift izquierdo deben mover solo a J1");
            inicio = segundo.rb.position;
            Teclas(Key.UpArrow, Key.RightArrow, Key.RightShift);
            yield return new WaitForSecondsRealtime(0.40f);
            Verificar(segundo.movementInput.y == 1f && segundo.corriendo && movementInput == Vector2.zero && !corriendo && segundo.rb.position.z > inicio.z + 0.35f && segundo.transform.eulerAngles.y > 15f, "flechas y Shift derecho deben mover y girar solo a J2");
            Vector3 haciaCamara = segundo.playerCamera.transform.position - segundo.transform.position;
            Verificar(Vector3.Dot(segundo.transform.forward, haciaCamara) < -0.5f, "la camara de J2 no sigue su parte trasera");
            inicio = segundo.rb.position;
            Teclas(Key.DownArrow);
            yield return new WaitForSecondsRealtime(0.26f);
            Verificar(Vector3.Dot(segundo.rb.position - inicio, segundo.transform.forward) < -0.27f, "flecha abajo no retrocede");
            Teclas();
            yield return new WaitForSecondsRealtime(0.18f);

            int previo = shopUI.migajasRecogidas;
            CrearMiga(transform.position);
            Teclas(Key.E);
            yield return new WaitForSecondsRealtime(0.18f);
            Verificar(shopUI.migajasRecogidas == previo + 1, "J1 no recoge con E");
            CrearMiga(segundo.transform.position);
            Teclas(Key.Enter);
            yield return new WaitForSecondsRealtime(0.18f);
            Verificar(shopUI.migajasRecogidas == previo + 2, "J2 no recoge con Enter");
            Teclas();
            EventCrumb migaComun = CrearMiga(transform.position);
            Verificar(migaComun.Recoger(shopUI) && !migaComun.Recoger(shopUI) && shopUI.migajasRecogidas == previo + 3, "la misma miga se conto dos veces");

            var zona = zonasDeposito[0].GetComponent<Collider>().bounds;
            rb.useGravity = false;
            segundo.rb.useGravity = false;
            Colocar(this, zona.center + Vector3.up * 5f);
            Colocar(segundo, zona.center + Vector3.up * 5f + Vector3.right * 3f);
            yield return new WaitForSecondsRealtime(0.22f);
            Teclas(Key.Enter);
            yield return new WaitForSecondsRealtime(0.18f);
            Verificar(shopUI.TiendaAbierta, "J2 no abre la tienda desde el deposito");
            Teclas();
            yield return new WaitForSecondsRealtime(0.12f);
            float saldo = shopUI.dinero;
            Teclas(Key.Enter);
            yield return new WaitForSecondsRealtime(0.18f);
            Verificar(!shopUI.TiendaAbierta && shopUI.migajas == 0 && shopUI.dinero == saldo + 3 * shopUI.valorMigaja, "J2 no deposita en la cuenta comun");
            shopUI.AgregarMigaja();
            Teclas(Key.E);
            yield return new WaitForSecondsRealtime(0.18f);
            Verificar(shopUI.TiendaAbierta, "J1 no abre la misma tienda");
            Teclas();
            yield return new WaitForSecondsRealtime(0.12f);
            saldo = shopUI.dinero;
            Teclas(Key.E);
            yield return new WaitForSecondsRealtime(0.18f);
            Verificar(!shopUI.TiendaAbierta && shopUI.migajas == 0 && shopUI.dinero == saldo + shopUI.valorMigaja, "J1 no deposita en la cuenta comun");
            Debug.Log("PRUEBA COOP COMPLETA: controles separados, avance, giro, retroceso, camara trasera, recogida E/Enter, miga sin duplicar, tienda, deposito de ambos, saldo y meta 2500.");
        }
        finally
        {
            InputSystem.RemoveDevice(teclado);
        }
    }
#endif
}
