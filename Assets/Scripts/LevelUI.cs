using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Assets.Scripts;





public class LevelUI : MonoBehaviour
{
    public TMP_Text levelText;

    public TMP_Text miniLevelText;

    public void UpdateLevelUI()
    {
        //show the current level name when the saved index is valid
        Debug.Log("Updating level UI");

        if (PlayerPrefs.GetInt("CurrentLevel", 0) < Config.config.levels.Count)
        {
            levelText.text = Config.config.levels[PlayerPrefs.GetInt("CurrentLevel", 0)].name;
        }
   
    }
    public void UpdateMiniLevelUI()
    {
        Debug.Log("Updating mini level UI: " + PlayerPrefs.GetInt("CurrentMiniLevel", 1));
        //progress is stored from zero, but the label should start at one
        miniLevelText.text = "Mini level: " + (PlayerPrefs.GetInt("CurrentMiniLevel", 1) + 1);
    }

    public void ClearMiniLevelUI(){
        //clear the break screen when the next mini-level starts
        miniLevelText.text = "";
    }


}