using UnityEngine;
using UnityEngine.Events;
using System;

[Serializable]
public class HealthManager : MonoBehaviour, IDamageable
{
   [SerializeField] public float maxHealth;
   [SerializeField] public float currentHealth;

   public bool Invincible = false;

   public UnityEvent OnTakeDamage;
   public UnityEvent OnDead;

   void Start()
   {
      currentHealth = maxHealth;
   }

   public void TakeDamage(float damage)
   {
      if (!Invincible)
      {
         currentHealth -= damage;
         if (currentHealth <= 0)
         {
            // OnTakeDamage.Invoke();
            OnDead.Invoke();
         }
         else
         {
            OnTakeDamage.Invoke();
         }
      }

   }
}