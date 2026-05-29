using System;
using System.Collections;
using UnityEngine;

public class PlayerEntity : MonoBehaviour
{
    public event EventHandler OnFlashBlink;
    public event EventHandler OnPlayerDeath;

    public event EventHandler<OnHPChangedArgs> OnHPChanged;
    public class OnHPChangedArgs : EventArgs
    {
        public float NormalizedHP;
    }

    [SerializeField] private int _maxHP = 5;
    [SerializeField] private float _damageRecoveryTime = 0.5f;

    private int _currentHP;
    private bool _canTakeDamage = true;
    private bool _isAlive = true;

    private void Start()
    {
        _currentHP = _maxHP;
        _canTakeDamage = true;
        _isAlive = true;
    }

    public bool IsAlive() => _isAlive;

    public void TakeDamage(int damage)
    {
        if (!_canTakeDamage || !_isAlive) return;

        _currentHP -= damage;
        Debug.Log("Player HP: " + _currentHP);

        OnFlashBlink?.Invoke(this, EventArgs.Empty);

        OnHPChanged?.Invoke(this, new OnHPChangedArgs
        {
            NormalizedHP = Mathf.Clamp01((float)_currentHP / _maxHP)
        });

        _canTakeDamage = false;
        StartCoroutine(DamageRecoveryRoutine());

        if (_currentHP <= 0)
            DetectDeath();
    }

    private void DetectDeath()
    {
        _isAlive = false;
        _currentHP = 0;
        Debug.Log("Player dead");
        OnPlayerDeath?.Invoke(this, EventArgs.Empty);
    }

    private IEnumerator DamageRecoveryRoutine()
    {
        yield return new WaitForSeconds(_damageRecoveryTime);
        _canTakeDamage = true;
    }
}