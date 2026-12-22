//this script checks for collisions with the player and if it does it's destoryed

using UnityEngine;

public class Coin : MonoBehaviour
{
    public float rotateSpeed = 20;
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.name == "Player") //checks if the player collided with the coin
        {
            GameManager.Instance.AddCoin(); //calls a function in GameManager to add a coin
            Destroy(gameObject); //destorys itself to not let the player be affected by the coin's collider
        }
    }

    void Update()
    {
        transform.Rotate(rotateSpeed * Time.deltaTime, 0f, 0f, Space.Self); //rotates the coins to add more visuals to the game
    }
}
