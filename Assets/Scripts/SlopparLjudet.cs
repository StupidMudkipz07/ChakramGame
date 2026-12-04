using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;


public class HejJagHeterStatisk : MonoBehaviour
{
    [SerializeField] AudioSource slop;
    [SerializeField] public static UnityEvent PlaySlop = new();


    void Start()
    {
        void Hej()
        {
            slop.Play();
        }

        PlaySlop.AddListener(Hej);
    }



}