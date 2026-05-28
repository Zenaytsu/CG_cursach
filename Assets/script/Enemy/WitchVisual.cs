using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WitchVisual : MonoBehaviour
{
    [SerializeField] private EnemyAI _enemyAI;
    [SerializeField] private EnemyEntity _enemyEntity;

    private Animator _animator;
    private SpriteRenderer _spriteRenderer;

    private const string IS_RUNNING = "IsRunning";
    private const string CHASING_SPEED_MULTIPLIER = "chasingSpeedMutiplater";
    private const string ATTACK_TRIGGER = "Attack";
    private const string TAKE_HIT = "TakeHit";
    private const string IS_DIE = "IdDie";

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (_enemyAI != null)
            _enemyAI.OnEnemyAttack += OnEnemyAttack;
        if (_enemyEntity != null)
        {
            _enemyEntity.OnTakeHit += OnTakeHit;
            _enemyEntity.OnDeath += OnDeath;
        }
    }

    private void OnDestroy()
    {
        if (_enemyAI != null)
            _enemyAI.OnEnemyAttack -= OnEnemyAttack;
        if (_enemyEntity != null)
        {
            _enemyEntity.OnTakeHit -= OnTakeHit;
            _enemyEntity.OnDeath -= OnDeath;
        }
    }

    private void Update()
    {
        if (_enemyAI != null)
        {
            _animator.SetBool(IS_RUNNING, _enemyAI.IsRunning);
            _animator.SetFloat(CHASING_SPEED_MULTIPLIER, _enemyAI.GetRoamingAnimationSpeed());
        }
    }

    private void OnEnemyAttack(object sender, System.EventArgs e)
    {
        if (_animator != null)
            _animator.SetTrigger(ATTACK_TRIGGER);
    }

    private void OnTakeHit(object sender, System.EventArgs e)
    {
        if (_animator != null)
            _animator.SetTrigger(TAKE_HIT);
    }

    private void OnDeath(object sender, System.EventArgs e)
    {
        if (_animator != null)
            _animator.SetBool(IS_DIE, true);
        if (_spriteRenderer != null)
            _spriteRenderer.sortingOrder = -1;
    }

    public void EnableSwordCollider()
    {
        if (_enemyEntity != null)
            _enemyEntity.PolygonColliderTurnOn();
    }

    public void DisableSwordCollider()
    {
        if (_enemyEntity != null)
            _enemyEntity.PolygonColliderTurnOff();
    }

    public void TriggerAttackAnimationTurnOff()
    {
        DisableSwordCollider();
    }

    public void TriggerAttackAnimationTurnOn()
    {
        EnableSwordCollider();
    }
}