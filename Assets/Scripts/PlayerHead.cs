using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The snake's head. Auto-rises upward continuously; player steers left/right
/// by touching or holding the left/right half of the screen (or A/D for
/// testing in the Editor). Records a position trail that body segments
/// follow, like a classic "snake trail" system.
/// Attach to the Player GameObject. Requires Rigidbody2D (set Gravity Scale
/// to 0, we control vertical movement manually) and a Collider2D set to
/// "Is Trigger".
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerHead : MonoBehaviour
{
    [Header("Vertical movement")]
    public float riseSpeed = 2.5f;
    public float riseSpeedIncreasePerSecond = 0.03f;

    [Header("Horizontal movement")]
    public float horizontalSpeed = 4f;
    public float horizontalSmoothing = 8f;

    [Header("Trail (used by body segments)")]
    public float trailPointSpacing = 0.05f; // world-units between recorded points
    public int maxTrailPoints = 800;

    [HideInInspector] public List<Vector3> trail = new List<Vector3>();

    private Rigidbody2D rb;
    private float targetX;
    private float elapsed;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        targetX = transform.position.x;
        trail.Add(transform.position);
    }

    void Update()
    {
        if (GameManager.Instance.isGameOver) return;

        elapsed += Time.deltaTime;

        if (Input.GetKey(KeyCode.A) || IsPointerHeldOnLeftHalf())
            targetX -= horizontalSpeed * Time.deltaTime;
        else if (Input.GetKey(KeyCode.D) || IsPointerHeldOnRightHalf())
            targetX += horizontalSpeed * Time.deltaTime;

        targetX = Mathf.Clamp(targetX, LevelGenerator.LeftBound + 0.2f, LevelGenerator.RightBound - 0.2f);
    }

    bool IsPointerHeldOnLeftHalf()
    {
        return Input.GetMouseButton(0) && Input.mousePosition.x < Screen.width * 0.5f;
    }

    bool IsPointerHeldOnRightHalf()
    {
        return Input.GetMouseButton(0) && Input.mousePosition.x >= Screen.width * 0.5f;
    }

    void FixedUpdate()
    {
        if (GameManager.Instance.isGameOver) return;

        float currentRiseSpeed = riseSpeed + riseSpeedIncreasePerSecond * elapsed;
        float smoothX = Mathf.Lerp(rb.position.x, targetX, horizontalSmoothing * Time.fixedDeltaTime);
        Vector2 newPos = new Vector2(smoothX, rb.position.y + currentRiseSpeed * Time.fixedDeltaTime);
        rb.MovePosition(newPos);

        RecordTrailPoint();
        GameManager.Instance.UpdateHeightScore(rb.position.y);
    }

    void RecordTrailPoint()
    {
        if (trail.Count == 0 || Vector3.Distance(trail[0], transform.position) >= trailPointSpacing)
        {
            trail.Insert(0, transform.position);
            if (trail.Count > maxTrailPoints)
                trail.RemoveAt(trail.Count - 1);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Spike"))
        {
            GameManager.Instance.GameOver();
        }
    }
}
