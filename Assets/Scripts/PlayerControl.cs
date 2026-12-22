//this script deals with all player movement, ground movement and jumps

using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{
    public CharacterController controller;
    private VirtualJoystick joystick;
    private FollowPlayer camera;
    //assigning needed object variables for usage later

    public float movementSpeed = 5f;
    private float xInput;
    private float zInput;
    //movement variables
    
    public float jumpHeight = 2f;
    public float gravity = -9.81f;
    private Vector3 velocity;
    private bool isGrounded;
    //jump variables

    void Start()
    {
        GameManager.Instance.SetUpPlayer(gameObject);
        //calls a function in GameManager to help set up the player's needed variables
        joystick = FindFirstObjectByType<VirtualJoystick>();
        camera = FindFirstObjectByType<FollowPlayer>();
        //finds the joystick and camera by the first of each type, since only one of each should exist at a time
        camera.player = transform; //sets FollowCamera's "player" vaiable to this transform (aka the player)
    }

    private void HandleInputs()
    {
        Vector2 joystickInput;
        if (joystick != null) joystickInput = joystick.InputDirection;
        //checks if there's a joystick and gets its position if there is
        else joystickInput = Vector2.zero;
        //still sets the Vector2 to (0,0) as the it needs to exist for the next step 

        xInput = joystickInput.x;
        zInput = joystickInput.y;
        //connects the joystick's position to variables for movement later

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed) xInput -= 1f;
            if (Keyboard.current.dKey.isPressed) xInput += 1f;
            //horizontal inputs

            if (Keyboard.current.wKey.isPressed) zInput += 1f;
            if (Keyboard.current.sKey.isPressed) zInput -= 1f;
            //vertical inputs

            if (Keyboard.current.spaceKey.wasPressedThisFrame) Jump();
            //jump input
        } 
        //for testing movement mechanics on laptop before testing in AR
    }

    private void Move()
    {
        Vector3 forward = transform.forward; Vector3 right = transform.right;
        //takes the direction (rotation) the player is facing and creates unit vectors for the x and z axises
        Vector3 movement = (forward * zInput) + (right * xInput);
        //changes from positive to negative if the opposite movement (either from keyboard or joystick) is inputted.
        movement = Vector3.ClampMagnitude(movement, 1f);
        //ensures that movement, especially diagonal, can only be a max of 1
        controller.Move(movement * movementSpeed * Time.deltaTime);
        //gets the player's character controller component to move in the inputted direction based on the movement speed

    }

    public void Jump()
    {
        if (isGrounded) velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        //uses the jump velocity formula if the player is on ground
    }

    public void ResetMovementInput()
    {
        if (joystick != null) joystick.ResetJoystick();
        xInput = zInput = 0f; //resets movement inputs
    } //called by GameManager to reset the joystick

    public void ResetPlayer(Vector3 originalLocalPosition)
    {
        controller.enabled = false; //temperarily pauses collisions by disabling the character controller
        transform.localPosition = originalLocalPosition; //resets the player back to its local position within the level
        velocity = Vector3.zero; //resets velocity to not have weird collisions due to gravity
        isGrounded = false; //resets grounded state to not allow unwanted jumping
        xInput = 0f; zInput = 0f; //clears movement input
        controller.enabled = true;
    } //function created by Chat GPT

    private void Update()
    {
        if (controller == null)
        {
            Debug.LogError("CharacterController reference is NULL!");
            return;
        }

        if (!controller.gameObject.activeInHierarchy)
        {
            Debug.LogError("CharacterController GameObject is inactive: " + controller.gameObject.name);
            return;
        }

        if (!controller.enabled)
        {
            Debug.LogError("CharacterController component is disabled!");
            return;
        }
        //checks for needed variables and throws a log message if one isn't assigned

        isGrounded = controller.isGrounded; //sets the grounded variable according to the character controller
        if (isGrounded && velocity.y < 0) velocity.y = -2f; 
        //if the player is grounded, apply the velocity to keep the player on the ground and collisions more reliable

        HandleInputs();
        Move();

        velocity.y += gravity * Time.deltaTime;
        //ensures to always apply gravity continuously
        controller.Move(Vector3.up * velocity.y * Time.deltaTime);
        // Apply vertical movement smoothly based on frame rate
    }
}
