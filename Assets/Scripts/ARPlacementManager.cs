
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem;

public class ARPlacementManager : MonoBehaviour
{
    public static ARPlacementManager Instance;

    public ARRaycastManager raycastManager;
    public ARAnchorManager anchorManager;
    public ARPlaneManager planeManager;
    //references to needed AR scripts

    public GameObject levelPrefab;
    public GameObject placementIndicatorPrefab;
    private GameObject placementIndicator;
    public float floatHeight = 0.15f;
    private GameObject placedLevel;
    private bool placementInProgress = false;
    //level placement variables

    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();
    //stores the results of AR raycasts to avoid creating a new list every time a raycast is performed

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this; 
        //since this is the only ARPlacementManager, this gives other scripts a direct link to the functions and variables in this script
    }

    private void Start()
    {
        placementIndicator = Instantiate(placementIndicatorPrefab);
        placementIndicator.SetActive(false);
        //creates the placement indicator but disables it first till it's needed
    }

    private void Update()
    {
        if (placedLevel != null || placementInProgress) return;
        //don't allow another placement once the level exists or while an anchor is being created

        Vector2 screenCentre = new Vector2(Screen.width / 2f, Screen.height / 2f);
        //finds the center of the screen where the placement indicator will be placed

        if (TryGetPlanePose(screenCentre, out Pose previewPose))
        //checks if a plane was hit then outputs the position and angle
        {
            placementIndicator.SetActive(true);
            //activates the placement indicator

            placementIndicator.transform.SetPositionAndRotation(previewPose.position, previewPose.rotation);
            //moves and rotates the placement indicator to match the detected plane's position and rotation
        }
        else placementIndicator.SetActive(false);
        //if nothing is found, placement indicator becomes false
        
        Vector2 tapPosition;
        bool tapped = false;
        //stores the screen position of the user's tap and checks whether a tap has occurred

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            tapPosition = Touchscreen.current.primaryTouch.position.ReadValue();
            tapped = true;
            //gets the position of the user's finger when the screen is tapped
        }
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            tapPosition = Mouse.current.position.ReadValue();
            tapped = true;
            //gets the position of the mouse when the left mouse button is clicked
        }
        else tapPosition = Vector2.zero;
        //if no tap or click is detected, the position is set to zero
        
        if (tapped && TryGetPlanePose(tapPosition, out Pose placementPose))
        //checks if the user tapped and whether a detected plane was hit at that screen position
        {
            placementInProgress = true;
            //prevents another placement from starting while the anchor is being created
            PlaceLevel(placementPose);
            //calls the function to create an anchor and place the level at the detected position
        }
    }

    public void ToggleDetectedPlanes(bool active)
    {
        if (planeManager == null) return;
        //checks if the AR Plane Manager exists

        foreach (ARPlane plane in planeManager.trackables) plane.gameObject.SetActive(active);
        //activates or deactivates all currently detected planes

        placementIndicator.SetActive(active);
        //activates or deactivates the placement indicator
        planeManager.enabled = active;
        //enables or disables the AR Plane Manager to control plane detection
    }

    private async void PlaceLevel(Pose placementPose)
    {
        if (anchorManager == null)
        {
            Debug.LogError("AR Anchor Manager is not assigned!");
            placementInProgress = false;
            return;
        } //checks if the Anchor Manager exists before attempting to create an anchor
    
        var result = await anchorManager.TryAddAnchorAsync(placementPose);
        //attempts to create an AR anchor at the selected position and waits for the result

        if (!result.status.IsSuccess())
        {
            Debug.LogError("Failed to create AR Anchor!");
            placementInProgress = false;
            return;
        } //checks whether the anchor was successfully created

        ARAnchor anchor = result.value; //stores the newly created anchor

        if (anchor == null)
        {
            Debug.LogError("Anchor creation returned null!");
            placementInProgress = false;
            return;
        } 
        //checks if the anchor exists before placing the level

        placedLevel = Instantiate(levelPrefab, anchor.transform);
        //instantiates the level as a child of the anchor so it follows the anchor's tracked position and rotation

        placedLevel.transform.localPosition = Vector3.up * floatHeight;
        placedLevel.transform.localRotation = Quaternion.identity;
        //adjusts the level's position and rotation relative to the anchor, raising it slightly above the detected plane

        GameManager.Instance.level = placedLevel.transform;
        GameManager.Instance.levelPos = placedLevel.transform.position;
        //references to GameManager and stores the placed level's transform and world position

        Transform collectables = placedLevel.transform.Find("Collectables");
        //finds the collectables parent in the level hierarchy

        if (collectables != null) GameManager.Instance.currentCollectables = collectables.gameObject;
        //sets the currentCollectables variable in GameManager to the game object if found for future resets
        else Debug.LogError("Collectables child not found in GameplayLevel!");
        //shouldn't happen; displays an error if the Collectables object cannot be found

        placementIndicator.SetActive(false);
        ToggleDetectedPlanes(false);
        //hides the placement indicator and detected planes after the level has been placed
    }

    private bool TryGetPlanePose(Vector2 screenPosition, out Pose pose)
    {
        if (raycastManager.Raycast(screenPosition, hits, TrackableType.PlaneWithinPolygon))
        //casts a ray from the screen position variable to check if it hits a plane
        {
            pose = hits[0].pose;
            //stores the position and rotation of the first detected plane hit
            return true;
            //returns true if successfully detected
        }

        pose = Pose.identity;
        //assigns a default if no plane was detected
        return false;
        //returns false if nothing is found
    }
} // script generated by ChatGPT