using UnityEngine;

// <summary>
// 배틀 유닛의 상태를 관리하는 클래스
// </summary>
public class BattleUnitState : MonoBehaviour
{
    public UnitCardData sourceCard;

    [SerializeField] private int attack;
    [SerializeField] private int temporaryAttack;
    [SerializeField] private int maxHealth;
    [SerializeField] private int currentHealth;
    private DeckManager ownerDeck;

    public int Attack => Mathf.Max(0, attack + temporaryAttack);
    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;

    public void Initialize(UnitCardData card, DeckManager deck)
    {
        if (card == null || deck == null)
        {
            Debug.LogError("유닛 상태를 초기화할 카드 데이터 또는 소유자의 덱이 없습니다.");
            return;
        }

        sourceCard = card;
        ownerDeck = deck;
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
        if (currentHealth == 0)
            LeaveField();
    }

    public void LeaveField()
    {
        if (ownerDeck == null)
            return;

        ownerDeck.ReturnCard(sourceCard);
        ownerDeck = null;
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
