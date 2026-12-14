using UnityEngine;
using System.Collections;

class TimeManager : MonoBehaviour
{
    private static TimeManager instance;

    private void Awake()
    {
        instance = this;
    }

    public static void StartHitStop(float HitStopTime)
    {
        instance.StartCoroutine(HitStop(HitStopTime));
    }

    static IEnumerator HitStop(float waitTime)
    {
        Time.timeScale = 0;
        yield return new WaitForSecondsRealtime(waitTime);
        Time.timeScale = 1;
    }

    public static void Slowdown()
    {

    }
}