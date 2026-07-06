using UnityEngine;

/// <summary>
/// Spawns spike rows and fruit ahead of the rising player, endlessly.
/// Uses GameManager's daily seed so every player gets the identical layout
/// on a given day -- this is what makes a same-day leaderboard / "beat
/// today's run" comparison fair (the D1 hook).
/// Attach to an empty GameObject in the scene, assign player + prefabs.
/// </summary>
public class LevelGenerator : MonoBehaviour
{
    public static float LeftBound = -2.2f;
    public static float RightBound = 2.2f;

    public Transform player;
    public GameObject spikeRowPrefab;
    public GameObject fruitPrefab;

    public float rowSpacing = 3f;
    public float gapWidth = 1.3f;
    public float spawnLookahead = 15f;
    [Range(0f, 1f)] public float fruitChancePerRow = 0.5f;

    private float nextSpawnY;
    private System.Random rng;

    void Start()
    {
        rng = new System.Random(GameManager.GetDailySeed());
        nextSpawnY = player.position.y + 5f;
    }

    void Update()
    {
        while (nextSpawnY < player.position.y + spawnLookahead)
        {
            SpawnRow(nextSpawnY);
            nextSpawnY += rowSpacing;
        }
    }

    void SpawnRow(float y)
    {
        float gapCenter = Mathf.Lerp(
            LeftBound + gapWidth * 0.5f,
            RightBound - gapWidth * 0.5f,
            (float)rng.NextDouble());

        GameObject row = Instantiate(spikeRowPrefab, new Vector3(0f, y, 0f), Quaternion.identity);
        row.GetComponent<SpikeRow>().Setup(gapCenter, gapWidth, LeftBound, RightBound);

        if (rng.NextDouble() < fruitChancePerRow)
        {
            Instantiate(fruitPrefab, new Vector3(gapCenter, y + rowSpacing * 0.5f, 0f), Quaternion.identity);
        }
    }
}
