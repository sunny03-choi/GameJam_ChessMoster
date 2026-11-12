// <summary>
// 카드 골격을 결정하는 DB
// </summary>

using UnityEngine;

public abstract class CardData : ScriptableObject
{   
    [Header("기본 정보")]
    public string cardName;

    [TextArea(3, 5)]
    public string description;
    public Sprite artwork;
}