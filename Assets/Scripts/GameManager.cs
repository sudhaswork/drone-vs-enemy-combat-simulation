
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Victory UI")]
    public GameObject missionCompleteText;
    public GameObject restartButton;

    [Header("Mission UI")]
    public TMP_Text missionObjectiveText;
    public TMP_Text enemiesRemainingText;

    private int enemiesRemaining;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        enemiesRemaining = FindObjectsByType<EnemyHealth>().Length;

        if (missionCompleteText != null)
            missionCompleteText.SetActive(false);

        if (missionObjectiveText != null)
            missionObjectiveText.text = "DESTROY ALL ENEMIES";

        UpdateEnemyCounter();

        Debug.Log("Enemies Remaining: " + enemiesRemaining);
    }

    public void RegisterEnemyDestroyed()
    {
        enemiesRemaining--;

        UpdateEnemyCounter();

        Debug.Log("Enemies Remaining: " + enemiesRemaining);

        if (enemiesRemaining <= 0)
        {
            MissionComplete();
        }
    }

    void UpdateEnemyCounter()
    {
        if (enemiesRemainingText != null)
        {
            enemiesRemainingText.text =
                "ENEMIES REMAINING: " + enemiesRemaining;
        }
    }

    void MissionComplete()
    {
        Debug.Log("MISSION COMPLETE!");

        if (missionCompleteText != null)
            missionCompleteText.SetActive(true);

        if (restartButton != null)
            restartButton.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
