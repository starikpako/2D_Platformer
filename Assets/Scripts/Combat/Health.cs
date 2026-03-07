using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float _maxHealth = 100f;
    private float _currentHealth;

    private const float MinHealth = 0f;

    public event Action Died;
    public event Action<float> Changed;

    private void Awake()
    {
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (damage < 0) return;

        _currentHealth -= damage;
        _currentHealth = Mathf.Clamp(_currentHealth, MinHealth, _maxHealth);

        Changed?.Invoke(_currentHealth);

        if (_currentHealth <= MinHealth)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (amount < 0) return;

        _currentHealth += amount;
        _currentHealth = Mathf.Clamp(_currentHealth, MinHealth, _maxHealth);

        Changed?.Invoke(_currentHealth);
        Debug.Log($"{gameObject.name} healed. Current Health: {_currentHealth}");
    }

    private void Die()
    {
        Died?.Invoke();
        gameObject.SetActive(false);
    }
}