using System;
using TMPro;
using UnityEngine;

public class GameManagerV4 : MonoBehaviour
{
    static TextMeshProUGUI powerText, bulletText, targetText, timerText;
    static GameObject postGameResultsGO;
    static string baseStringPower, baseStringBullet, baseStringTarget, baseStringTimer;
    static int bulletCounter, targetCounter;
    static float timeLeft = 20f;
    public static event Action FinishGame;
    static bool isGameFinished;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isGameFinished = false;
        postGameResultsGO = GameObject.Find("PostGameResults");
        postGameResultsGO.SetActive(false);
        powerText = GameObject.Find("PowerText").GetComponent<TextMeshProUGUI>();
        bulletText = GameObject.Find("NumBulletsText").GetComponent<TextMeshProUGUI>();
        targetText = GameObject.Find("NumTargetsText").GetComponent<TextMeshProUGUI>();
        timerText = GameObject.Find("TimerText").GetComponent<TextMeshProUGUI>();
        baseStringBullet = bulletText.text;
        baseStringPower = powerText.text;
        baseStringTarget = targetText.text;
        baseStringTimer = timerText.text;
        bulletCounter = 0;
        targetCounter = 0;
        timerText.text = Math.Truncate(timeLeft).ToString();
        

    }

    void Update()
    {
        FormatAndShowTime();
    }




    private void OnEnable()
    {
        CannonHandlerV4.NewBullet += IncreaseBullets;
        TargetHandlerV4.TargetScored += IncreaseTargets;
    }

    private void OnDisable()
    {
        CannonHandlerV4.NewBullet -= IncreaseBullets;
        TargetHandlerV4.TargetScored += IncreaseTargets;
    }

    private static void IncreaseBullets()
    {
        bulletCounter++;
        bulletText.text = baseStringBullet + bulletCounter;
    }

    private static void IncreaseTargets()
    {
        targetCounter++;
        targetText.text = baseStringTarget + targetCounter;
        IncreaseTime();

    }

    private static void IncreaseTime()
    {
        timeLeft += 3f;
    }


    public static void UpdatePowerUI(float value)
    {
        powerText.text = baseStringPower + ((int)value);
    }

    private void GameOver()
    {
        timerText.transform.parent.gameObject.SetActive(false); // Coge el padre canvas y lo desactiva. Esto afecta los demás elementos del canvas que están al mismo nivel
        FinishGame?.Invoke();
        isGameFinished = true;
        postGameResultsGO.SetActive(true);
        float precision = bulletCounter==0? 0f: ((float) targetCounter/ (float) bulletCounter)*100f;
        bool isVictory = precision >= 50f && targetCounter >= 10;
        TextMeshProUGUI statisticsText = postGameResultsGO.transform.Find("StatisticsText").GetComponent<TextMeshProUGUI>();
        statisticsText.text = $"Balas: {bulletCounter}\n\nDianas: {targetCounter}\n\nPrecisión: {precision:n2}%";
        postGameResultsGO.transform.Find("Results").Find(isVictory? "ImageDefeat":"ImageVictory").gameObject.SetActive(false);
        postGameResultsGO.transform.Find("Results").Find("Text").GetComponent<TextMeshProUGUI>().text = isVictory? "Victoria" : "Derrota";
    }

    private void FormatAndShowTime()
    {
        float minutes = Mathf.FloorToInt(timeLeft / 60);
        float seconds = timeLeft % 60;

        if (timeLeft > 0f)
        {
            timeLeft -= Time.deltaTime;
            timerText.text = baseStringTimer + (seconds > 5f && minutes == 0f ? $"{minutes:00}:{seconds:00}" : $"{minutes:00}:{seconds:00.00}");
        }
        else if (timeLeft < 0f && !isGameFinished)
        {
            timeLeft = 0f;
            seconds = 0f;
            timerText.text = baseStringTimer + $"{minutes:00}:{seconds:00.00}";
            GameOver();
        }
    }
}
