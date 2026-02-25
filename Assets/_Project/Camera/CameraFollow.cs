using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    [Header("Collisions Caméra")]
    public LayerMask collisionMask;
    public float cameraCollisionOffset = 0.2f;

    [Header("Cibles")]
    public Transform target;
    
    [Header("Paramètres")]
    public float distance = 6f;
    public float height = 2f;
    public float sideOffset = 0.5f; 
    public float damping = 5f;
    
    [Header("Contrôles")]
    public float mouseSensitivity = 0.2f;
    public float gamepadSensitivity = 150f;
    public float yMinLimit = -20f;
    public float yMaxLimit = 60f;

    [Header("Effet de Sprint (FOV)")]
    public float baseFOV = 60f;
    public float runFOV = 75f;
    public float fovChangeSpeed = 5f;

    private float mouseX;
    private float mouseY;
    private Camera cam;
    
    private CharMove charMove;
    private EnemyTarget enemyTarget;
    
    private bool wasLocked = false; 

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        cam = GetComponent<Camera>();
        if (cam != null) cam.fieldOfView = baseFOV;

        if (target != null)
        {
            charMove = target.GetComponent<CharMove>();
            if (charMove == null) charMove = target.GetComponentInParent<CharMove>();
            
            enemyTarget = target.GetComponent<EnemyTarget>();
            if (enemyTarget == null) enemyTarget = target.GetComponentInParent<EnemyTarget>();
        }
        
        Vector3 angles = transform.eulerAngles;
        mouseX = angles.y;
        mouseY = angles.x;
    }

    void LateUpdate()
    {
        if (target == null) return;

        bool isLockedOn = (enemyTarget != null && enemyTarget.currentTarget != null);

        wasLocked = isLockedOn;

        if (isLockedOn)
        {
            HandleLockOnMovement();
        }
        else
        {
            HandleManualInput();
        }

        ApplyCameraPosition();
        HandleFOV();
    }

    void HandleManualInput()
    {
        if (Mouse.current != null)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();
            mouseX += mouseDelta.x * mouseSensitivity;
            mouseY -= mouseDelta.y * mouseSensitivity;
        }

        if (Gamepad.current != null)
        {
            Vector2 stickInput = Gamepad.current.rightStick.ReadValue();
            if (stickInput.magnitude > 0.1f)
            {
                mouseX += stickInput.x * gamepadSensitivity * Time.deltaTime;
                mouseY -= stickInput.y * gamepadSensitivity * Time.deltaTime;
            }
        }

        mouseY = Mathf.Clamp(mouseY, yMinLimit, yMaxLimit);
    }

    void HandleLockOnMovement()
    {
        Transform enemy = enemyTarget.currentTarget;
        if (enemy == null) return;

        Vector3 dirToEnemy = (enemy.position - target.position).normalized;
        
        if (dirToEnemy != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(dirToEnemy);
            Vector3 lookAngles = lookRotation.eulerAngles;

            mouseX = Mathf.LerpAngle(mouseX, lookAngles.y, damping * Time.deltaTime);
        }
    }

    void ApplyCameraPosition()
    {
        Quaternion rotation = Quaternion.Euler(mouseY, mouseX, 0);
        Vector3 relativePosition = new Vector3(sideOffset, height, -distance);
        Vector3 desiredPosition = target.position + (rotation * relativePosition);
        Vector3 lookTarget = target.position + (rotation * new Vector3(sideOffset, 1.5f, 0));

        if (Physics.Linecast(lookTarget, desiredPosition, out RaycastHit hit, collisionMask))
        {
            Vector3 directionToTarget = (lookTarget - desiredPosition).normalized;
            transform.position = hit.point + directionToTarget * cameraCollisionOffset;
        }
        else
        {
            transform.position = desiredPosition;
        }
        
        transform.LookAt(lookTarget);
    }

    void HandleFOV()
    {
        if (cam == null || charMove == null) return;
        float targetFOV = charMove.IsRunning ? runFOV : baseFOV;
        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFOV, fovChangeSpeed * Time.deltaTime);
    }
}