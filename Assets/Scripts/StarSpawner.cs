
using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    public GameObject[] stars;

    public Vector2 xRange = new Vector2(-17, 17);
    public Vector2 zRange = new Vector2(-17, 17);

    public float safeRadius = 1.5f;
    public int maxAttempts = 200;

    public void SpawnStars()
    {
        foreach (GameObject star in stars)
        {
            if (star != null)
                star.SetActive(false);
        }

        foreach (GameObject star in stars)
        {
            if (star == null)
                continue;

            bool placed = false;

            for (int i = 0; i < maxAttempts; i++)
            {
                Vector3 position = new Vector3(
                    Random.Range(xRange.x, xRange.y),
                    0.5f,
                    Random.Range(zRange.x, zRange.y)
                );

                if (IsSafePosition(position))
                {
                    star.transform.position = position;
                    star.SetActive(true);
                    placed = true;
                    break;
                }
            }

            if (!placed)
            {
                Debug.LogWarning(
                    star.name + " could not find a safe position."
                );
            }
        }
    }

    private bool IsSafePosition(Vector3 position)
    {
        Collider[] nearbyObjects = Physics.OverlapSphere(
            position,
            safeRadius
        );

        foreach (Collider obj in nearbyObjects)
        {
            if (obj.CompareTag("Wall") ||
                obj.CompareTag("LowWall") ||
                obj.CompareTag("Star"))
            {
                return false;
            }
        }

        return true;
    }
}
