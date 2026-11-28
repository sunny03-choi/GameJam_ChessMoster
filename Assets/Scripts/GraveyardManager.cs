// <summary>
// 이번턴에 사용된 카드가 가는 곳. 턴종료 시 덱으로 돌아가야함.
// </summary>


using System.Collections.Generic;
using UnityEngine;

public class GraveyardManager : MonoBehaviour
{
    public Transform GraveyardArea;
    private readonly List<(SkillCardData data, CardView view)> cards = new();

    public bool TrySetAsideSkill(CardView card)
    {
        if (card == null || card.cardData is not SkillCardData skill || GraveyardArea == null)
            return false;

        if (cards.Exists(entry => entry.view == card))
            return false;

        cards.Add((skill, card));
        Transform cardTransform = card.transform;
        cardTransform.SetParent(GraveyardArea, false);
        cardTransform.localRotation = Quaternion.identity;
        cardTransform.localScale = Vector3.one;

        if (cardTransform is RectTransform rect)
            rect.anchoredPosition = Vector2.zero;
        else
            cardTransform.localPosition = Vector3.zero;

        if (card.TryGetComponent(out CardDrag drag))
            drag.enabled = false;

        if (card.TryGetComponent(out CardHover hover))
            hover.enabled = false;

        return true;
    }

    public void ReturnUsedSkillsToDeck(DeckManager deck)
    {
        if (deck == null)
        {
            Debug.LogError("씬에 DeckManager가 없습니다.");
            return;
        }

        foreach (var (data, view) in cards)
        {
            deck.ReturnCard(data);
            if (view != null)
            {
                view.gameObject.SetActive(false);
                Destroy(view.gameObject);
            }
        }

        cards.Clear();
    }
}
