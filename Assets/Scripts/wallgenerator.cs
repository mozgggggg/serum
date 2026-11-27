using UnityEngine;

public class wallgenerator : MonoBehaviour
{
    [Header("Wall Settings")]
    public GameObject wallPrefab;
    public int wallCount = 10;

    [Header("Map Boundaries")]
    public Vector2 mapMin = new Vector2(-10, -10);
    public Vector2 mapMax = new Vector2(10, 10);

    [Header("Maximum Spawn Height")]
    public int maxSpawnY = 50;

    [Header("Random Scale")]
    public int minScale = 2;
    public int maxScale = 6;

    void Start()
    {
        GenerateWalls();
    }

    void GenerateWalls()
    {
        if (wallPrefab == null)
        {
            return;
        }

        for (int i = 0; i < wallCount; i++)
        {
            int randomX = Random.Range((int)mapMin.x, (int)mapMax.x + 1);

            int randomY = Random.Range(
                (int)mapMin.y,
                Mathf.Min((int)mapMax.y, maxSpawnY) + 1
            );

            Vector2 spawnPosition = new Vector2(randomX, randomY);

            GameObject wall = Instantiate(
                wallPrefab,
                spawnPosition,
                Quaternion.identity
            );

            Vector2 spawnPosition2 = new Vector2(-randomX, randomY);

            GameObject wall2 = Instantiate(
                wallPrefab,
                spawnPosition2,
                Quaternion.identity
            );

            int scaleX = Random.Range(minScale, maxScale + 1);
            int scaleY = Random.Range(minScale, maxScale + 1);

            Vector3 originalScale = wall.transform.localScale;

            Vector3 newScale = new Vector3(
                originalScale.x * scaleX,
                originalScale.y * scaleY,
                originalScale.z
            );

            wall.transform.localScale = newScale;
            wall2.transform.localScale = newScale;
        }
    }
}

