using UnityEngine;

/// <summary>
/// One obstacle "row": a left wall segment and a right wall segment with a
/// gap between them. Setup() stretches and positions both walls so the gap
/// sits at gapCenter with width gapWidth.
/// Prefab structure: an empty parent with two child objects "LeftSpike" and
/// "RightSpike", each with a SpriteRenderer + BoxCollider2D (NOT trigger --
/// or trigger, matching whatever OnTriggerEnter2D setup you use) tagged
/// "Spike". Assign leftSpike/rightSpike in the Inspector.
/// </summary>
public class SpikeRow : MonoBehaviour
{
    public Transform leftSpike;
    public Transform rightSpike;

    public void Setup(float gapCenter, float gapWidth, float leftBound, float rightBound)
    {
        float gapLeftEdge = gapCenter - gapWidth * 0.5f;
        float gapRightEdge = gapCenter + gapWidth * 0.5f;

        float leftWidth = Mathf.Max(0.1f, gapLeftEdge - leftBound);
        leftSpike.localScale = new Vector3(leftWidth, leftSpike.localScale.y, 1f);
        leftSpike.localPosition = new Vector3(leftBound + leftWidth * 0.5f, 0f, 0f);

        float rightWidth = Mathf.Max(0.1f, rightBound - gapRightEdge);
        rightSpike.localScale = new Vector3(rightWidth, rightSpike.localScale.y, 1f);
        rightSpike.localPosition = new Vector3(gapRightEdge + rightWidth * 0.5f, 0f, 0f);
    }
}
