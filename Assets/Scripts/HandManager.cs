// <summary>
// 플레이 영역UI 를 관리하는 스크립트
// </summary>

using System.Collections.Generic;
using UnityEngine;

public class HandManager : MonoBehaviour
{
    [Header("Card")]
    public GameObject cardPrefab;
    public Transform handArea;
    [SerializeField] private DeckManager deckManager;
    [SerializeField] private GraveyardManager graveyardManager;
    [SerializeField] private BattleManager battleManager;

    [Header("Layout")]
    public float spacing = 180f;
    public float maxRotation = 22f;
    public float centerLift = 60f;
    public float fanRadius = 1500f;
    public float fanVerticalOffset = 220f;

    private readonly List<GameObject> cards = new();

    public IReadOnlyList<GameObject> Cards => cards;
    public bool HasValidDeck => deckManager != null && deckManager.HasValidStartingDeck;

    public void DrawCards(int count)
    {
        if (deckManager == null || battleManager == null || !battleManager.IsTurnInProgress)
            return;

        if (cardPrefab == null || handArea == null)
        {
            Debug.LogError(
                "HandManager의 Card Prefab 또는 Hand Area가 연결되지 않았습니다.");
            return;
        }

        if (!cardPrefab.TryGetComponent(out CardView cardViewPrefab))
        {
            Debug.LogError("Card Prefab에 CardView가 없습니다.");
            return;
        }

        for (int i = 0; i < count; i++)
        {
            CardData data = deckManager.DrawCard();
            if (data == null)
                break;

            CardView cardView = Instantiate(cardViewPrefab, handArea, false);
            cardView.SetCard(data);
            if (cardView.TryGetComponent(out CardDrag drag))
                drag.Bind(this, battleManager);

            cards.Add(cardView.gameObject);
        }

        UpdateHand();
    }

    // 스킬 발동이 확정된 뒤 호출한다.
    public bool TrySetAsideSkill(GameObject card, int turnNumber)
    {
        if (battleManager == null || !battleManager.IsTurnInProgress ||
            battleManager.TurnNumber != turnNumber || card == null || !cards.Contains(card) ||
            graveyardManager == null || !card.TryGetComponent(out CardView cardView))
            return false;

        if (!graveyardManager.TrySetAsideSkill(cardView))
            return false;

        cards.Remove(card);
        UpdateHand();
        return true;
    }

    public void ReturnUsedSkillsToDeck()
    {
        if (graveyardManager != null)
            graveyardManager.ReturnUsedSkillsToDeck(deckManager);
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
