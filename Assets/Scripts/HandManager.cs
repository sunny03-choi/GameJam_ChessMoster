using System.Collections.Generic;
using UnityEngine;

public class HandManager : MonoBehaviour
{
    [Header("Card")]
    public GameObject cardPrefab;
    public Transform handArea;

    [Header("Card Data")]
    public List<CardData> testCards;

    [Header("Layout")]
    public float spacing = 180f;
    public float maxRotation = 22f;
    public float centerLift = 60f;
    public float fanRadius = 1500f;
    public float fanVerticalOffset = 220f;

    private readonly List<GameObject> cards = new();

    public IReadOnlyList<GameObject> Cards => cards;

    private void Start()
    {
        for (int i = 0; i < 5; i++)
        {
            AddCard();
        }
    }

    public void AddCard() //TODO:DeckManager로 옮겨줄 것.
    {
        if (DeckManager.Instance == null)
        {
            Debug.LogError("씬에 DeckManager가 없습니다.");
            return;
        }

        if (cardPrefab == null || handArea == null)
        {
            Debug.LogError(
                "HandManager의 Card Prefab 또는 Hand Area가 연결되지 않았습니다.");
            return;
        }

        if (cardPrefab.GetComponent<CardView>() == null)
        {
            Debug.LogError("Card Prefab에 CardView가 없습니다.");
            return;
        }

        CardData data = DeckManager.Instance.DrawCard();

        if (data == null)
        {
            Debug.LogWarning("덱에 뽑을 카드가 없습니다.");
            return;
        }

        GameObject card = Instantiate(cardPrefab, handArea, false);
        CardView cardView = card.GetComponent<CardView>();

        cardView.SetCard(data);
        //cards.Add(card);

        UpdateHand();
    }

    public void MoveCardToGraveyard(GameObject card)
    {
        if (card == null)
        {
            Debug.LogError("무덤으로 이동할 카드가 없습니다.");
            return;
        }

        if (!cards.Contains(card))
        {
            Debug.LogWarning("이 카드는 현재 손패 목록에 없습니다.");
            return;
        }

        if (GraveyardManager.Instance == null)
        {
            Debug.LogError("씬에 GraveyardManager가 없습니다.");
            return;
        }

        CardView cardView = card.GetComponent<CardView>();

        if (cardView == null)
        {
            Debug.LogError("카드 오브젝트에 CardView가 없습니다.");
            return;
        }

        bool moved = GraveyardManager.Instance.AddCard(cardView);

        if (!moved)
            return;

        cards.Remove(card);
        UpdateHand();
    }

    public void UpdateHand()
    {
        cards.RemoveAll(card => card == null);

        if (cards.Count == 0)
            return;

        float dynamicSpacing =
            Mathf.Lerp(
                spacing,
                spacing * 0.7f,
                Mathf.InverseLerp(3, 10, cards.Count));

        float dynamicRotation =
            Mathf.Lerp(
                maxRotation,
                maxRotation * 1.5f,
                Mathf.InverseLerp(3, 10, cards.Count));

        float halfWidth =
            (cards.Count - 1) * dynamicSpacing * 0.5f;

        float halfAngle =
            Mathf.Min(
                dynamicRotation,
                Mathf.Asin(
                    Mathf.Clamp(halfWidth / fanRadius, 0f, 0.99f)) *
                    Mathf.Rad2Deg);

        float edgeHeight =
            Mathf.Cos(halfAngle * Mathf.Deg2Rad);

        for (int i = 0; i < cards.Count; i++)
        {
            if (cards[i] == null)
                continue;

            RectTransform rect =
                cards[i].GetComponent<RectTransform>();

            if (rect == null)
                continue;

            float t =
                cards.Count == 1
                    ? 0.5f
                    : (float)i / (cards.Count - 1);

            float angle = Mathf.Lerp(-halfAngle, halfAngle, t);
            float radians = angle * Mathf.Deg2Rad;

            float x = Mathf.Sin(radians) * fanRadius;
            float y = fanVerticalOffset + centerLift +
                fanRadius * (Mathf.Cos(radians) - edgeHeight);

            rect.anchoredPosition = new Vector2(x, y);
            rect.localRotation = Quaternion.Euler(0, 0, -angle);
            rect.SetSiblingIndex(i);
        }
    }
}
