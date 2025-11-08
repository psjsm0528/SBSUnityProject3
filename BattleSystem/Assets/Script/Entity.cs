using System.Runtime.InteropServices;
using UnityEngine;

public class Entity : MonoBehaviour
{
    // 정수 형식으로 HealthPoint AttackPower
    // 접근 지정자 private, public, protected 하나를 선택해서 선언을 하세요.
    //접근
    [SerializeField] private int HealthPoint;
    [SerializeField] private int AttackPower; // Enemy가 player의 공격력을 직접적으로 변경할 수 있게 되버립니다.
    [SerializeField] Animator animator;

    bool IsDeath;

    public int GetHP() => HealthPoint;
    public void SetHP(int value) => HealthPoint = value;
    public int GetAttackPower() => AttackPower;
    public void SetAttackPower(int value) => AttackPower = value;

    private void Start()
    {
        IsDeath = false;
    }

    public void Damage(int amount)
    {
        if (IsDeath) { return; }

        // 공격자의 공격력으로 부터 자신의 체력을 감소시킨다.
        int attackerPower = amount;

        HealthPoint = HealthPoint - attackerPower;
        animator.SetTrigger("Hit");
        if (HealthPoint <= 0)
        {
            Dead();
        }
    }

    protected virtual void Dead()
    {
        IsDeath = true;
        animator.SetTrigger("Death");
        Destroy(gameObject);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent<Entity>(out var entity)) // 충돌한 대상이 Entity 있으면 실행하라
        {
            Damage(entity.GetAttackPower());
        }
    }
}
