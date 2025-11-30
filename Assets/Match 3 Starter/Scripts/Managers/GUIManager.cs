using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GUIManager : MonoBehaviour
{
    public static GUIManager instance;

    [Header("UI References")]
    public Text scoreTxt;
    public Text moveCounterTxt;
    public GameObject gameOverPanel;

    private int score;
    private int moveCounter;

    public int Score
    {
        get => score;
        set
        {
            score = value;
            scoreTxt.text = score.ToString();
        }
    }

    public int MoveCounter
    {
        get => moveCounter;
        set
        {
            moveCounter = value;
            moveCounterTxt.text = moveCounter.ToString();
            if (moveCounter <= 0)
            {
                moveCounter = 0;
                StartCoroutine(WaitForShifting());
            }
        }
    }

    void Awake()
    {
        instance = this;
        moveCounter = 60;
        score = 0;
        moveCounterTxt.text = moveCounter.ToString();
        scoreTxt.text = score.ToString();
        gameOverPanel.SetActive(false);
    }

    public void GameOver()
    {
        gameOverPanel.SetActive(true);
    }

    private IEnumerator WaitForShifting()
    {
        yield return new WaitUntil(() => !BoardManager.instance.IsShifting);
        yield return new WaitForSeconds(0.25f);
        GameOver();
    }
}