using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class BrevMenyScript : MonoBehaviour
{
    [SerializeField] List<int> collectedLetters = new List<int>();

    [SerializeField] List<Button> buttons;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        if (collectedLetters.Count == 0)
        {
            return;
        }
        
        for (int i = 0; i < collectedLetters.Count; i++)
        {
            setButtonActive(collectedLetters[i]-1);
        }
        
            
    }


    // Update is called once per frame
    void Update()
    {
        
    }

    private void setButtonActive(int a)
    {
        buttons[a].gameObject.SetActive(true);
    }
    public void Collect(int a)
    {
        collectedLetters.Add(a);
    }
}
