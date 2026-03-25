using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public List<Transform> spawnPoints = new List<Transform>();
    public GameObject prefabToSpawn;
    public int count = 3;

    void Start()
    {
        GameManager.Instance.SetTotalItems(spawnPoints.Count + 1);

        var points = new List<Transform>(spawnPoints);

        for (int i = 0; i < count && points.Count > 0; i++)
        {
            int index = Random.Range(0, points.Count);
            Transform sp = points[index];
            points.RemoveAt(index);

            Instantiate(prefabToSpawn, sp.position, sp.rotation);
        }
    }
}