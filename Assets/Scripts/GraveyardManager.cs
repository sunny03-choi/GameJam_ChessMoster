using UnityEngine;
using System.Collections.Generic;

public class GraveyardManager : MonoBehaviour
{
 public Transform GraveyardArea;
 public static GraveyardManager Instance;

    private List<CardView> cards = new();

    private void Awake()
    {
        Instance = this;
    }

public bool AddCard(CardView card)
{
    if (card == null)
    {
        Debug.LogError("무덤으로 이동할 CardView가 없습니다.");
        return false;
    }

    if (GraveyardArea == null)
    {
        Debug.LogError("GraveyardArea가 연결되지 않았습니다.");
        return false;
    }

    if (cards.Contains(card))
    {
        Debug.LogWarning("이미 무덤에 등록된 카드입니다.");
        return false;
    }

    card.transform.SetParent(GraveyardArea, false);

    if (card.TryGetComponent<RectTransform>(out RectTransform rect))
    {
        rect.anchoredPosition = Vector2.zero;
        rect.localRotation = Quaternion.identity;
        rect.localScale = Vector3.one;
    }
    else
    {
        card.transform.localPosition = Vector3.zero;
        card.transform.localRotation = Quaternion.identity;
        card.transform.localScale = Vector3.one;
    }

    cards.Add(card);
    Debug.Log($"묘지 카드 수: {cards.Count}");

    return true;
}
}
