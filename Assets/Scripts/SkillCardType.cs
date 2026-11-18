//<summary>
// 스킬카드의 효과 유형을 정의하는 열거형 DB
//</summary>

using UnityEngine;

public enum SkillCardType
{
    //소환,드로우,처치,스탯 하락/상향,진화,이동 부류의 효과
    Damage,
    Heal,
    Draw,
    BuffAttack,
    BuffHealth
}
