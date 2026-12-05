using NUnit.Framework.Constraints;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 8f; 
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;

    [Header("CursorFollow")]
    public Transform cameraTransform;
    public float mouseSensitivity = 2f;
    public float maxLookAngle = 85f;
    public bool lockCursor = true;

    [Header("Head bob")]
    public bool enableHeadBob = true;
    public float bobFrequency = 10f;
    public float bobAmplitude = 0.6f;
    public float bobSideAmplitude = 0.04f;
    public float bobSmooth = 10f;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private float xRotation = 0f;

    private float bobTimer = 0f;
    private Vector3 cameraDefaultLocalPos;
    private Vector3 currentBobOffset;

    private void Start()
    {
        controller = GetComponent<CharacterController>();

        if (cameraTransform == null && Camera.main != null ) 
        { 
            cameraTransform = Camera.main.transform; 
        }
        if (cameraTransform != null) 
        {
            cameraDefaultLocalPos = cameraTransform.localPosition;
        }
        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

    }


    private void Update()
    {
        HandleLook();
        HandleMovement();
        HandleHeadBob();
    }
    private void HandleLook()
    {
        if (cameraTransform == null) return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);
        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
    private void HandleMovement()
    {
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0) 
        {
            velocity.y = -2f; 
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        if (move.sqrMagnitude > 1f)
        {
            move.Normalize();
        }

        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;
        controller.Move(move * currentSpeed * Time.deltaTime);

        if (Input.GetButtonDown("Jump")  && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void HandleHeadBob()
    {
        if (cameraTransform == null) return;

        Vector3 targetOffset = Vector3.zero;    

        if(enableHeadBob && isGrounded)
        {
            Vector3 horizontalVelocity = new Vector3(controller.velocity.x, 0f, controller.velocity.z);
            float horizontalSpeed = horizontalVelocity.magnitude;

            if (horizontalSpeed > 0.1f)
            {
                bobTimer += Time.deltaTime * bobFrequency * (horizontalSpeed / walkSpeed);
                float y = Mathf.Sin(bobTimer) * bobAmplitude;
                float x = Mathf.Cos(bobTimer * 0.5f) * bobSideAmplitude;
                targetOffset = new Vector3(x, y, 0f);
            }
            else {
                bobTimer = 0f;
            }
        }

        currentBobOffset = Vector3.Lerp(currentBobOffset, targetOffset, Time.deltaTime * bobSmooth);
        cameraTransform.localPosition = cameraDefaultLocalPos + currentBobOffset;
    }


}
