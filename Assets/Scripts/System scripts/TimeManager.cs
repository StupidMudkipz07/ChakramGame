using UnityEngine;
using System.Collections;
using System;
using UnityEngine.InputSystem.Controls;

class TimeManager : MonoBehaviour
{
    static TimeManager instance;
    public static bool Paused;

    private void Awake()
    {
        instance = this;
    }

    void Update()
    {
        if (Paused)
        {
            Time.timeScale = 0;
        }
        else
        {
            Time.timeScale = 1;
        }
    }

    public static void StartHitStop(float HitStopTime)
    {
        //if (!Paused) instance.StartCoroutine(HitStop(HitStopTime));
        instance.StartCoroutine(HitStop(HitStopTime));
    }

    static IEnumerator HitStop(float waitTime)
    {
      if(!Paused)
      {
            Time.timeScale = 0;
            yield return new WaitForSecondsRealtime(waitTime);
            Time.timeScale = 1;
      }
    }

    public static void LerpTimeScale(float targetSlowdown, float lerpAmount)
    {
        if (!Paused)
        {
            Time.timeScale =LerpTime(Time.timeScale, targetSlowdown, lerpAmount);
        }
    }

    static float LerpTime(float a, float b, float t)
    {
        a = Mathf.Lerp(a, b, t);
        //a = a - t; 
        //a = Math.Clamp(a, 0, 1);
        return a;
    }
}