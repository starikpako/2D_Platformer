using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    private const float MinValue = 0f;

    [SerializeField] private float _maxHealth = 100f;

    private float _currentHealth;

    public event Action Died;

    private void Awake()
    {
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (amount <= MinValue || _currentHealth <= MinValue) return;

        _currentHealth -= amount;

        if (_currentHealth <= MinValue)
        {
            _currentHealth = MinValue;
            Died?.Invoke();
        }
    }

    public void Heal(float amount)
    {
        if (amount <= MinValue || _currentHealth <= MinValue) return;

        _currentHealth += amount;

        if (_currentHealth > _maxHealth)
        {
            _currentHealth = _maxHealth;
        }
    }
}