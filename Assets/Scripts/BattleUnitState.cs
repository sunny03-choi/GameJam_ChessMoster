using UnityEngine;

/// <summary>Mutable battle stats for a unit instance; never modifies its card asset.</summary>
public class BattleUnitState : MonoBehaviour
{
    public UnitCardData sourceCard;

    [SerializeField] private int attack;
    [SerializeField] private int temporaryAttack;
    [SerializeField] private int maxHealth;
    [SerializeField] private int currentHealth;

    public int Attack => Mathf.Max(0, attack + temporaryAttack);
    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;

    public void Initialize(UnitCardData card)
    {
        if (card == null)
        {
            Debug.LogError("유닛 상태를 초기화할 UnitCardData가 없습니다.");
            return;
        }

        sourceCard = card;
        attack = card.attack;
        temporaryAttack = 0;
        maxHealth = Mathf.Max(0, card.health);
        currentHealth = maxHealth;
    }

    public void AddAttack(int amount)
    {
        attack = Mathf.Max(0, attack + amount);
    }

    public void AddTemporaryAttack(int amount)
    {
        temporaryAttack += amount;
    }

    /// <summary>Call when combat ends to remove combat-only effects such as Rage.</summary>
    public void ResetTemporaryEffects()
    {
        temporaryAttack = 0;
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || currentHealth <= 0)
            return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || currentHealth <= 0)
            return;

        currentHealth = Mathf.Max(0, currentHealth - amount);
    }
}
