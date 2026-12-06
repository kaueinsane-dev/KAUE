using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// FASE 1 - Arquivo 1, atualizado na FASE 3 - Celular: Kaue em PRIMEIRA PESSOA.
/// Movimento, correr, mouse look (PC) e touch look (celular), agachar.
/// Usa CharacterController. Sem modelo 3D visível nesta fase.
/// FASE 3: olhar por toque agora segue um dedo só, e ignora toques
/// que começam em botões da UI. Antes, arrastar no botão CORRER
/// (lado direito) também girava a câmera.
/// Agachar: tecla C no PC, botão AGACHAR no celular. Abaixa a câmera,
/// diminui o CharacterController e anda mais devagar.
/// Compatível com Unity 2022.3 LTS.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movimento")]
    public float walkSpeed = 4.0f;
    public float runSpeed = 7.0f;
    public float gravity = -18f;
    public float eyeHeight = 1.65f;

    [Header("Olhar")]
    public float mouseSensitivity = 1.0f;
    public float touchSensitivity = 0.12f;
    public float minPitch = -80f;
    public float maxPitch = 80f;
    public Transform cameraTransform;

    [Header("Joystick (celular)")]
    public MobileJoystick joystick;

    [Header("Head Bob leve")]
    public float bobFrequency = 8f;
    public float bobAmplitude = 0.04f;

    [Header("Agachar - Fase 3")]
    public float crouchEyeHeight = 1.05f;
    public float crouchSpeed = 2f;
    public float standingControllerHeight = 1.8f;
    public float crouchControllerHeight = 1.2f;
    public KeyCode crouchKey = KeyCode.C;

    // Botão Correr segurado no celular (definido pelo botão de correr da UI).
    public bool RunHeld = false;

    private CharacterController controller;
    private float yaw = 0f;
    private float pitch = 0f;
    private float verticalVelocity = 0f;
    private float bobTimer = 0f;
    private Vector3 cameraBaseLocalPos;

    // Olhar por toque: segue um dedo só, para o joystick e os botões
    // não virarem a câmera junto.
    private int lookFingerId = -1;

    public bool IsRunning { get; private set; }
    public bool IsMoving { get; private set; }
    public bool IsCrouching { get; private set; }

    // Usado pelo GameManager ao salvar: a direção que o Kaue está olhando.
    // Sem esta propriedade, o SaveGame() não compilava (erro encontrado na revisão da Fase 2).
    public float Yaw { get { return yaw; } }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (cameraTransform == null)
        {
            Camera cam = GetComponentInChildren<Camera>();
            if (cam != null)
            {
                cameraTransform = cam.transform;
            }
        }
    }

    private void Start()
    {
        if (cameraTransform != null)
        {
            cameraBaseLocalPos = cameraTransform.localPosition;
            cameraBaseLocalPos.y = eyeHeight;
            cameraTransform.localPosition = cameraBaseLocalPos;
        }

        yaw = transform.eulerAngles.y;
        pitch = 0f;

        // No PC, trava o mouse no centro da tela para olhar com o mouse.
        // No celular não faz nada.
        if (!Application.isMobilePlatform)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(crouchKey))
        {
            ToggleCrouch();
        }

        HandleLook();
        HandleMovement();
    }

    private void HandleLook()
    {
        float lookX = 0f;
        float lookY = 0f;

        // Toque (celular): arrastar na metade direita da tela para olhar.
        // Segue um dedo só, e ignora toques que começam em botões da UI.
        // A metade esquerda é do joystick, por isso ignoramos toques nela aqui.
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);

            if (touch.phase == TouchPhase.Began)
            {
                if (lookFingerId == -1
                    && touch.position.x > Screen.width * 0.5f
                    && !IsTouchOnUI(touch.fingerId))
                {
                    lookFingerId = touch.fingerId;
                }
            }
            else if (touch.phase == TouchPhase.Moved && touch.fingerId == lookFingerId)
            {
                lookX += touch.deltaPosition.x * touchSensitivity;
                lookY += touch.deltaPosition.y * touchSensitivity;
            }
            else if ((touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                && touch.fingerId == lookFingerId)
            {
                lookFingerId = -1;
            }
        }

        // Mouse (PC / Editor): só quando não há toque ativo.
        if (Input.touchCount == 0)
        {
            lookX += Input.GetAxis("Mouse X");
            lookY += Input.GetAxis("Mouse Y");
        }

        yaw += lookX * mouseSensitivity * 1.6f;
        pitch -= lookY * mouseSensitivity * 1.6f;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        if (cameraTransform != null)
        {
            cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }

    private bool IsTouchOnUI(int fingerId)
    {
        if (EventSystem.current == null) return false;
        return EventSystem.current.IsPointerOverGameObject(fingerId);
    }

    // Agachar: tecla C no PC, botão AGACHAR no celular.
    public void ToggleCrouch()
    {
        if (IsCrouching)
        {
            if (!CanStandUp()) return;
            SetCrouch(false);
        }
        else
        {
            SetCrouch(true);
        }
    }

    public void SetCrouch(bool crouch)
    {
        IsCrouching = crouch;
        if (controller != null)
        {
            controller.height = crouch ? crouchControllerHeight : standingControllerHeight;
            controller.center = new Vector3(0f, controller.height * 0.5f, 0f);
        }
        if (cameraTransform != null)
        {
            cameraBaseLocalPos.y = crouch ? crouchEyeHeight : eyeHeight;
        }
    }

    private bool CanStandUp()
    {
        Vector3 origin = transform.position + Vector3.up * crouchControllerHeight;
        float distance = standingControllerHeight - crouchControllerHeight + 0.1f;
        return !Physics.Raycast(origin, Vector3.up, distance);
    }

    private void HandleMovement()
    {
        Vector2 input = Vector2.zero;

        // Teclado (PC): WASD / setas.
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        input = new Vector2(h, v);

        // Joystick (celular) tem prioridade quando está sendo usado.
        if (joystick != null && joystick.Direction.sqrMagnitude > 0.01f)
        {
            input = joystick.Direction;
        }

        input = Vector2.ClampMagnitude(input, 1f);

        bool runKey = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        IsRunning = (runKey || RunHeld) && !IsCrouching;
        float speed = IsCrouching ? crouchSpeed : (IsRunning ? runSpeed : walkSpeed);
        IsMoving = input.sqrMagnitude > 0.01f;

        Vector3 move = transform.right * input.x + transform.forward * input.y;
        move *= speed;

        if (controller.isGrounded)
        {
            verticalVelocity = -1f;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        move.y = verticalVelocity;
        controller.Move(move * Time.deltaTime);

        // Head bob leve, só quando está andando no chão.
        if (cameraTransform != null)
        {
            float currentEyeHeight = IsCrouching ? crouchEyeHeight : eyeHeight;
            cameraBaseLocalPos.y = currentEyeHeight;
            if (IsMoving && controller.isGrounded)
            {
                bobTimer += Time.deltaTime * bobFrequency * (IsRunning ? 1.4f : 1f);
                float bobY = Mathf.Sin(bobTimer * 2f) * bobAmplitude;
                Vector3 pos = cameraBaseLocalPos;
                pos.y = currentEyeHeight + bobY;
                cameraTransform.localPosition = pos;
            }
            else
            {
                cameraTransform.localPosition = Vector3.Lerp(
                    cameraTransform.localPosition, cameraBaseLocalPos, Time.deltaTime * 8f);
            }
        }
    }

    // Chamado pelo botão CORRER da UI no celular.
    public void SetRunHeld(bool value)
    {
        RunHeld = value;
    }

    public void SetYaw(float newYaw)
    {
        yaw = newYaw;
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
    }

    public void Teleport(Vector3 position, float newYaw)
    {
        controller.enabled = false;
        transform.position = position;
        SetYaw(newYaw);
        controller.enabled = true;
    }
}
