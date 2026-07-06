using UnityEngine;

/// <summary>
/// A single body segment. Follows a point on the head's trail, offset by
/// index so segments trail behind each other, like classic Snake.
/// Because it retraces the head's exact path, a long tail generally survives
/// clean dodges -- but a long tail also increases mass on the head (see
/// SnakeGrowthManager), making sharp last-second dodges harder to pull off
/// in the first place. That's the source of risk from growing.
/// Attach to the segment prefab, along with a Collider2D (Is Trigger) and
/// a SpriteRenderer.
/// </summary>
public class SnakeBodyFollower : MonoBehaviour
{
    [HideInInspector] public PlayerHead head;
    [HideInInspector] public int trailIndex;
    public bool checkSpikeCollision = true;

    void Update()
    {
        if (head == null || head.trail.Count <= trailIndex) return;
        transform.position = head.trail[trailIndex];
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (checkSpikeCollision && other.CompareTag("Spike"))
        {
            GameManager.Instance.GameOver();
        }
    }
}
