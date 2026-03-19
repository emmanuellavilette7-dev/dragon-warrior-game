using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelDisplay : MonoBehaviour
{
    private TextMeshProUGUI text;

    private void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    private void Start()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        // Extraire numéro du level
        if (sceneName.StartsWith("Level"))
        {
            string number = sceneName.Replace("Level", "");
            text.text = "LEVEL " + number;
        }
        else
        {
            text.text = "";
        }
    }
}