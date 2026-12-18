using UnityEngine;
using UnityEngine.UI;

public class JuiceBarcontroller : MonoBehaviour
{
    [SerializeField] Slider slider;
    [SerializeField] PlayerController player;

    void Start()
    {
        SetMax((int)Mathf.Round(player.maxJuice));
    }


    void Update()
    {
        SetValue((int)Mathf.Round(player.Juice));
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
