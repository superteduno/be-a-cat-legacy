using UnityEngine;
using GorillaLocomotion;

public class WASD : MonoBehaviour
{

    [Header("MADE BY SHADOW")]
    [Header("https://discord.gg/6U3eEdAyyd for more scripts")]

    public Player GorillaPlayer;
    public Transform cameraTransform;
    public float moveSpeed = 5f;
    public float rotationSpeed = 2f;

    private Rigidbody playerRigidbody;
    private Vector3 rotationVector = Vector3.zero;

    void Start()
    {
        playerRigidbody = GorillaPlayer.GetComponent<Rigidbody>();
    }

    void Update()
    {
        
        Vector3 moveDirection = Vector3.zero;

        if (Input.GetKey(KeyCode.W))
        {
            moveDirection += cameraTransform.forward;
        }

        if (Input.GetKey(KeyCode.S))
        {
            moveDirection -= cameraTransform.forward;
        }

        if (Input.GetKey(KeyCode.A))
        {
            moveDirection -= cameraTransform.right;
        }

        if (Input.GetKey(KeyCode.D))
        {
            moveDirection += cameraTransform.right;
        }

        moveDirection.y = 0;
        moveDirection.Normalize();

        if (Input.GetKey(KeyCode.Space))
        {
            moveDirection -= cameraTransform.up;
            moveDirection.y = 2;
        }

        playerRigidbody.MovePosition(playerRigidbody.position + moveDirection * moveSpeed * Time.deltaTime);

        
        if (Input.GetMouseButton(1))
        {
            float mouseX = Input.GetAxis("Mouse X") * rotationSpeed;
            float mouseY = Input.GetAxis("Mouse Y") * rotationSpeed;

            rotationVector.x -= mouseY;
            rotationVector.y += mouseX;
            rotationVector.x = Mathf.Clamp(rotationVector.x, -90f, 90f);

            cameraTransform.localRotation = Quaternion.Euler(rotationVector);
        }
    }
}
