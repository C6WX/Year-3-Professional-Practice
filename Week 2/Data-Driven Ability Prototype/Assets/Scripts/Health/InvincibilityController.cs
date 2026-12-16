using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InvincibilityController : MonoBehaviour
{
    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    public void StartInvincibility(float invincibilityDuration)
    {
        StartCoroutine(InvincibilityRoutine(invincibilityDuration));
    }

    private IEnumerator InvincibilityRoutine(float invincibilityDuration)
    {
        health.isInvincible = true;
        yield return new WaitForSeconds(invincibilityDuration);
        health.isInvincible = false;
    }
}
