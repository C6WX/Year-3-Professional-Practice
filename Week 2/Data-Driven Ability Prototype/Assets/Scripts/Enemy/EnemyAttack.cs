using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
   [SerializeField] private int damage = 10;

   private void OnCollisionStay(Collision other)
   {
      if (other.gameObject.CompareTag("Player"))
      {
         var health = other.gameObject.GetComponent<Health>();
         
         health.TakeDamage(damage);
      }
   }

   public void Death()
   {
      Destroy(gameObject);
   }
}
