
// <summary>
// 유닛카드의 스탯을 정의하는 DB
// </summary>

using UnityEngine;

[CreateAssetMenu(
    fileName = "UnitCard",
    menuName = "Cards/Unit Card")]
public class UnitCardData : CardData
{
    [Header("유닛 스탯")]
    public int star;

    public int attack;
    public int health;

    public int range; //공격 사거리
    public int distance; //이동
}
