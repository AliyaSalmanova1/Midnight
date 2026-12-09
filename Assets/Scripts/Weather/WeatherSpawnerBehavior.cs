using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class WeatherSpawnerBehavior : MonoBehaviour
{
    public GameObject weatherPiecePrefab;

    //keep spawning under the provided spawner, with a random pause between drops.
    public IEnumerator SpawnWeatherPiece(float weatherActionIntervalMin = 0f,
        float weatherActionIntervalMax = 0f,
        float weatherActionLeftSpeed = 0f,
        float weatherActionFallSpeed = 0f,
        float weatherSpawnerActivationInterval = 0f,
        GameObject weatherSpawner = null)
    {

        while (true)
        {
            //parent each drop to its spawner so it stays in the same hierarchy.
            GameObject rainDrop = Instantiate(weatherPiecePrefab, weatherSpawner.transform);

            int currentMiniLevel = PlayerPrefs.GetInt("CurrentMiniLevel");

            //vary the gap between drops within the configured range.
            float randomAmountOfSecs = Random.Range(weatherActionIntervalMin, weatherActionIntervalMax);

            WeatherMovementBehavior moveWeatherAction = rainDrop.GetComponent<WeatherMovementBehavior>();

            if (!moveWeatherAction.enabled || !moveWeatherAction.gameObject.activeInHierarchy)
            {
                moveWeatherAction.gameObject.SetActive(true);
                moveWeatherAction.enabled = true;
            }

            if (weatherPiecePrefab.GetComponent<SpriteRenderer>().enabled == false){
                weatherPiecePrefab.GetComponent<SpriteRenderer>().enabled = true;
            }
                
                
            //start the new drop with the requested drift and fall speed.
            moveWeatherAction.MakeWeatherMove(weatherActionLeftSpeed, weatherActionFallSpeed);
    
            yield return new WaitForSeconds(randomAmountOfSecs);
        }
    }

    public void StopSpawning()
    {
        //end the repeating spawn loop when this spawner shuts down.
        StopAllCoroutines();
    }
}