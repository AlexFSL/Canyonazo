using TMPro;
using UnityEngine;

public class GameManagerV3 : MonoBehaviour
{
    static TextMeshProUGUI powerText, bulletText, targetText;
    static string  baseStringPower, baseStringBullet, baseStringTarget;
    static int bulletCounter, targetCounter;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        powerText = GameObject.Find("PowerText").GetComponent<TextMeshProUGUI>();
        bulletText = GameObject.Find("NumBulletsText").GetComponent<TextMeshProUGUI>();
        targetText = GameObject.Find("NumTargetsText").GetComponent<TextMeshProUGUI>();
        baseStringBullet = bulletText.text;
        baseStringPower = powerText.text;
        baseStringTarget = targetText.text;
        bulletCounter = 0;
        targetCounter = 0;
    }


    private void OnEnable()
    {
        CannonHandlerV3.NewBullet += IncreaseBullets;
        TargetHandlerV3.TargetScored += IncreaseTargets;
    }

    void OnDisable()
    {
        CannonHandlerV3.NewBullet -= IncreaseBullets;
        TargetHandlerV3.TargetScored += IncreaseTargets;
    }

    static void IncreaseBullets()
    {
        bulletCounter++;
        bulletText.text = baseStringBullet + bulletCounter;
    }

    static void IncreaseTargets()
    {
        targetCounter++;
        targetText.text = baseStringTarget + targetCounter;
        
    }

    
    public static void UpdatePowerUI(float value)
    {
        powerText.text = baseStringPower + ((int)value);
    }
}
