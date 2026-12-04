using TMPro;
using UnityEngine;

public class HealthMeter : MonoBehaviour
{
    private TextMeshProUGUI healthText;
    [SerializeField] HealthManager playerhEalth;

    void Start()
    {
        healthText = GetComponent<TextMeshProUGUI>();
    }



    void Update()
    {
        healthText.text = playerhEalth.currentHealth.ToString();
    }
}
