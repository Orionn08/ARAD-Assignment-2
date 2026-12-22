using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public Canvas gameplayCanvas;
    public Canvas restartCanvas;
    public TMP_Text failedLevelText;
    public TMP_Text completedLevelText;
    //UI object references

    public Transform player;
    private Vector3 playerOriginalLocalPos;
    public Transform level;
    public Vector3 levelPos;
    public bool isLevelCompleted;
    public Button jumpButton;
    //level variables

    public int coinCount = 0;
    public TMP_Text coinCounterText;
    //coin variables

    public GameObject collectablesPrefab;
    public GameObject currentCollectables;
    //collectables variables

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this; 
        //since this is the only GameManager, this gives other scripts a direct link to the functions and variables in this script

        if(gameplayCanvas == null) Debug.Log("Gameplay Canvas is null!");
        if(restartCanvas == null) Debug.Log("Restart Canvas is null!");
        //checks if needed UI elements are assigned
    }   

    public void SetUpPlayer(GameObject playerTransform) //called by PlayerControl when first created for set up
    {
        player = playerTransform.transform; //assigns the player variable
        playerOriginalLocalPos = player.localPosition; 
        //assigns the original starting position of the player, relative to the game level
        jumpButton.onClick.AddListener(player.GetComponent<PlayerControl>().Jump); 
        //links the jump button to the player
    }

    public void AddCoin() //called by Coin.cs 
    {
        coinCount++; //increases count by 1
        coinCounterText.text = "Coins: " + coinCount; //updates text to show the current count
    }

    public void ResetCollectables() //called when reseting level
    {
        if (currentCollectables != null) Destroy(currentCollectables); //destory the current collectables parents

        currentCollectables = Instantiate(collectablesPrefab, level); 
        //creates a new collectables parent, based on the assigned prefab
    }

    public void ResetLevel()
    {
        player.GetComponent<PlayerControl>().ResetPlayer(playerOriginalLocalPos);
        //resets player to its original starting position
        player.GetComponent<PlayerControl>().ResetMovementInput();
        //resets all movement of the player

        ResetCollectables(); //calls function to reset the collectables

        coinCount = 0;
        coinCounterText.text = "Coins: " + coinCount;
        //resets coins and counter

        restartCanvas.gameObject.SetActive(false);
        gameplayCanvas.gameObject.SetActive(true);
        //resets game UI back to normal
    }

    private void Update()
    {
        if (player == null || level == null) return;

        float playerHeight = level.InverseTransformPoint(player.position).y;
        //checks the player's position relative to the level

        if (playerHeight <= -0.5f || isLevelCompleted) 
        //checks if the player has either failed the level or finished it
        {
            gameplayCanvas.gameObject.SetActive(false);
            restartCanvas.gameObject.SetActive(true);
            //disables the gameplay UI and shows the player the restart button

            if (isLevelCompleted)
            {
                completedLevelText.gameObject.SetActive(true);
                failedLevelText.gameObject.SetActive(false);
                isLevelCompleted = false;
                //if the level was completed, then the completed text will show
            }
            else
            {
                completedLevelText.gameObject.SetActive(false);
                failedLevelText.gameObject.SetActive(true);
                //if not, then the failed text will show
            }
        }
    }
}