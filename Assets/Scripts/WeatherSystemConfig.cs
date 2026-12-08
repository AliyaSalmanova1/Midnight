using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Assets.Scripts;




public class WeatherSystemConfig : MonoBehaviour
{


    //the level manager enables the matching weather setup for the current level
    public List<WeatherSystemManager> weatherSystemManagers = new List<WeatherSystemManager>(3);

   
}
