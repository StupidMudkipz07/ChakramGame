using UnityEngine;
using System.Collections;

class TimeManager : MonoBehaviour
{
    static TimeManager instance;
    static bool busyTimer = false;

    public static float TimeScale
    {

        get { return Time.timeScale; }
        set
        {
            if (!busyTimer) Time.timeScale = value;
        }
    }

    private void Awake()
    {
        instance = this;
    }

    public static void PauseGame()
    {
        TimeScale = 0;
        busyTimer = true;
    }

    public static void UnPauseGame()
    {
        busyTimer = false;
        TimeScale = 1;
    }

    public static void StartHitStop(float HitStopTime)
    {
        instance.StartCoroutine(HitStop(HitStopTime));
    }

    static IEnumerator HitStop(float waitTime)
    {
        TimeScale = 0;
        busyTimer = true;
        yield return new WaitForSecondsRealtime(waitTime);
        busyTimer = false;
        TimeScale = 1;
    }

    public static void LerpTimeScale(float targetSlowdown, float lerpAmount)
    {
        TimeScale = LerpigtVärre(TimeScale, targetSlowdown, lerpAmount);
    }

    static float LerpigtVärre(float a, float b, float t)
    {
        a = Mathf.Lerp(a, b, t);
        //a = a - t; 
        //a = Math.Clamp(a, 0, 1);
        return a;
    }
}