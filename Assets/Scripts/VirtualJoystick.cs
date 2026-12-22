//this script handles inputs from the joystick and also moves it for playercontrol to receive it to 

using UnityEngine;
using UnityEngine.EventSystems;

public class VirtualJoystick : MonoBehaviour,
    IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform background;
    public RectTransform handle;
    public Vector2 InputDirection;
    private float handleRange;
    private Vector2 originalHandlePosition;
    //joystick variables

    private void Start()
    {
        handleRange = background.rect.width / 2f; //sets the range the handle can go to
        //width of the background divded by 2 for the radius
        originalHandlePosition = handle.anchoredPosition; //saves the original position of the handle for resets
    }

    public void OnPointerDown(PointerEventData eventData) //checks when the player first touches the joystick
    {
        OnDrag(eventData); //calls function to proccess the touch
    }

    public void OnDrag(PointerEventData eventData) //checks when the player continues to drag the joystick
    {
        Vector2 localPoint; 
        RectTransformUtility.ScreenPointToLocalPointInRectangle(background,
            eventData.position, eventData.pressEventCamera, out localPoint);
            //current location of the joystick's handle relative to the background

        InputDirection = Vector2.ClampMagnitude(localPoint / handleRange, 1f);
        //sets the input direction to the finger's position minus the center of the joystick limits the magnitude to 1
        handle.anchoredPosition = originalHandlePosition + (InputDirection * handleRange); 
        //moves the handle to match the finger's position
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        InputDirection = Vector2.zero;
        handle.anchoredPosition = originalHandlePosition;
        //resets the handle's position and input direction
    }

    public void ResetJoystick()
    {
        InputDirection = Vector2.zero;
        handle.anchoredPosition = originalHandlePosition;
    }
}