//this script checks if the player collides with it, meaning that the player completed the level

using UnityEngine;

public class FlagPole : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.name == "Player") GameManager.Instance.isLevelCompleted = true;
        //if the collided object is the player, the GameManger's level completed variable is set to true
    }
}
