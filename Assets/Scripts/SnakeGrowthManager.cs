using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Handles growing the snake when fruit is eaten. Each new segment is
/// spaced further back along the head's trail. Growth also increases the
/// head's Rigidbody2D mass and slightly reduces horizontal speed -- this is
/// the "growing makes you heavier/harder to steer" risk-reward mechanic.
/// Attach to the same GameObject as PlayerHead.
/// </summary>
[RequireComponent(typeof(PlayerHead))]
public class SnakeGrowthManager : MonoBehaviour
{
    public GameObject segmentPrefab;
    public float segmentSpacingDistance = 0.3f; // world units between segments

    [Header("Difficulty scaling per segment")]
    public float massIncreasePerSegment = 0.15f;
    public float horizontalSpeedReductionPerSegment = 0.08f;
    public float minHorizontalSpeed = 1.5f;

    private PlayerHead head;
    private Rigidbody2D rb;
    private List<SnakeBodyFollower> segments = new List<SnakeBodyFollower>();

    void Awake()
    {
        head = GetComponent<PlayerHead>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void Grow()
    {
        int spacingInPoints = Mathf.Max(1, Mathf.RoundToInt(segmentSpacingDistance / head.trailPointSpacing));
        int newIndex = (segments.Count + 1) * spacingInPoints;

        GameObject seg = Instantiate(segmentPrefab, transform.position, Quaternion.identity);
        SnakeBodyFollower follower = seg.GetComponent<SnakeBodyFollower>();
        follower.head = head;
        follower.trailIndex = newIndex;
        segments.Add(follower);

        rb.mass += massIncreasePerSegment;
        head.horizontalSpeed = Mathf.Max(minHorizontalSpeed, head.horizontalSpeed - horizontalSpeedReductionPerSegment);
    }

    public int SegmentCount => segments.Count;
}
