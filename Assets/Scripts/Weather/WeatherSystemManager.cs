using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class WeatherSystemManager : MonoBehaviour
{
    List<GameObject> weatherSpawners;



    [SerializeField] float secondsBetweenWeatherSpawnerActivation = 2f;

    void Awake()
    {
        weatherSpawners = new List<GameObject>();
    }


    public IEnumerator ActivateWeatherSpawners(float weatherSpawnerActivationInterval,
        float weatherActionIntervalMin,
        float weatherActionIntervalMax,
        float weatherActionLeftSpeed,
        float weatherActionFallSpeed)
  
    {
        weatherSpawners.Clear();
        //add child spawners to the pool before choosing which one to start.
        foreach(Transform child in transform)
        {
            weatherSpawners.Add(child.gameObject);
        }

        while (weatherSpawners.Count > 0)
        {
            //pick a random entry, then remove it so the pool shrinks over time.
            int randomIndex = Random.Range(0, weatherSpawners.Count);

            weatherSpawners[randomIndex].SetActive(true);

            GameObject weatherSpawnerInstance = weatherSpawners[randomIndex];

            //pass the same timing and movement settings to each spawner.
            StartCoroutine(weatherSpawnerInstance.GetComponent<WeatherSpawnerBehavior>().SpawnWeatherPiece(
                weatherActionIntervalMin,
                weatherActionIntervalMax,
                weatherActionLeftSpeed,
                weatherActionFallSpeed,
                weatherSpawnerActivationInterval,
                weatherSpawnerInstance));
            weatherSpawners.RemoveAt(randomIndex);

            //stagger activation so all spawners don't start at once.
            yield return new WaitForSeconds(weatherSpawnerActivationInterval);

            
        }
        
    }

    public IEnumerator DeactivateWeatherSpawners(float weatherSpawnerDeactivationInterval)
    {
        Debug.Log("Deactivating weather spawners");
        //stop manager-owned work before walking the spawner children.
        StopAllCoroutines();

        
 
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            //stop new drops, clear existing ones, then hide this spawner.
            child.GetComponent<WeatherSpawnerBehavior>().StopSpawning(); 
            for (int j = child.childCount - 1; j >= 0; j--)
            {
                Transform grandChild = child.GetChild(j);
                Destroy(grandChild.gameObject);
            }
            

            child.gameObject.SetActive(false);

            //spread shutdowns across the requested interval.
            yield return new WaitForSeconds(weatherSpawnerDeactivationInterval);
        }

    }

    
    
}