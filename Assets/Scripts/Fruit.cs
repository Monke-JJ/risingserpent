using UnityEngine;

/// <summary>
/// Collectible fruit. On touching the player, adds score and grows the tail.
/// Attach to the fruit prefab along with a Collider2D (Is Trigger).
/// The player GameObject must be tagged "Player".
/// </summary>
public class Fruit : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.AddFruit();
            SnakeGrowthManager growth = other.GetComponent<SnakeGrowthManager>();
            if (growth != null) growth.Grow();
            Destroy(gameObject);
        }
    }
}
