using UnityEngine;
using UnityEngine.UI;

public class Barcontroller : MonoBehaviour
{
    [SerializeField] Slider slider;
    [SerializeField] HealthManager playerhEalth;

    void Start()
    {
        SetMax((int)Mathf.Round(playerhEalth.maxHealth));
    }


    void Update()
    {
        SetValue((int)Mathf.Round(playerhEalth.currentHealth));
    }


    public void SetValue(int value)
    {
        slider.value = value;
    }

    public void SetMax(int value)
    {
        slider.maxValue = value;
        slider.value = value;
    }
}
