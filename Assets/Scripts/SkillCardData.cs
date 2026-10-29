using UnityEngine;

[CreateAssetMenu(
    fileName = "SkillCard",
    menuName = "Cards/Skill Card")]
public class SkillCardData : CardData
{
    public SkillCardType effectType;

    public int value;
}
