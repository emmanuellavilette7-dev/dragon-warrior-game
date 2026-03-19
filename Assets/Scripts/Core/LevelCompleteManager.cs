using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class LevelCompleteManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private TextMeshProUGUI victoryText;

    [Header("Settings")]
    [SerializeField] private float delayBeforeNextLevel = 3f;
    [SerializeField] private string nextLevelName = "";

    private bool levelCompleted;

    private void Start()
    {
        if (victoryPanel != null)
            victoryPanel.SetActive(false);
    }

    private void Update()
    {
        if (levelCompleted) return;

        if (AllEnemiesDefeated())
        {
            StartCoroutine(HandleVictory());
        }
    }

    private bool AllEnemiesDefeated()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        return enemies.Length == 0;
    }

    private IEnumerator HandleVictory()
    {
        levelCompleted = true;

        if (victoryPanel != null)
            victoryPanel.SetActive(true);

        if (victoryText != null)
            victoryText.text = "Victoria";

        yield return new WaitForSeconds(delayBeforeNextLevel);

        if (!string.IsNullOrEmpty(nextLevelName))
            SceneManager.LoadScene(nextLevelName);
    }
}