
using System.Collections;
using UnityEngine;

public class TimedWeatherPrefabSpawner : MonoBehaviour
{
    [SerializeField] private GameObject prefab;

    [SerializeField, Min(0.01f)]
    private float minSpawnInterval = 1f;

    [SerializeField, Min(0.01f)]
    private float maxSpawnInterval = 3f;

    private Coroutine spawnCoroutine;

    private void OnEnable()
    {
        //start spawning whenever this object is activated
        spawnCoroutine = StartCoroutine(Spawn());
    }

    private void OnDisable()
    {
        //stop spawning when this object is disabled
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }
    }

    private IEnumerator Spawn()
    {
        while (true)
        {
            //a missing prefab is allowed while the spawner is being set up
            if (prefab != null)
            {
                Instantiate(
                    prefab,
                    transform.position,
                    transform.rotation
                );
            }

            //swap the bounds if they were entered in the wrong order
            float min = Mathf.Min(
                minSpawnInterval, maxSpawnInterval
            );

            float max = Mathf.Max(
                minSpawnInterval, maxSpawnInterval
            );

            yield return new WaitForSeconds(
                Random.Range(min, max)
            );
        }
    }
}
