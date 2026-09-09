using System.Collections.Generic;
using UnityEngine;

public class HandManager : MonoBehaviour
{
    [Header("Card")]
    public GameObject cardPrefab;
    public Transform handArea;

    [Header("Layout")]
    public float spacing = 180f;
    public float maxRotation = 22f;
    public float centerLift = 60f;
    private readonly List<GameObject> cards = new();

    public IReadOnlyList<GameObject> Cards => cards;

    private void Start()
    {
        for (int i = 0; i < 5; i++)
        {
            AddCard();
        }
    }

    public void AddCard()
    {
        GameObject card =
            Instantiate(cardPrefab, handArea);

        cards.Add(card);

        UpdateHand();
    }

    public void RemoveCard(GameObject card)
    {
        cards.Remove(card);

        Destroy(card);

        UpdateHand();
    }

    public void UpdateHand()
    {
        cards.RemoveAll(card => card == null);
        if (cards.Count == 0)
            return;
        
        //----------------------------------
        // 카드 수에 따라 자동 조정
        //----------------------------------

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

        //----------------------------------

        float startX =
            -(cards.Count - 1) * dynamicSpacing * 0.5f;

        for (int i = 0; i < cards.Count; i++)
        {
           if (cards[i] == null)
                continue;

            RectTransform rect =
                cards[i].GetComponent<RectTransform>();


            float t =
                cards.Count == 1
                ? 0.5f
                : (float)i / (cards.Count - 1);

            //----------------------------------
            // X
            //----------------------------------

            float x =
                startX + dynamicSpacing * i;

            //----------------------------------
            // 중앙 살짝 상승
            //----------------------------------

            float centerFactor =
                1f - Mathf.Abs(t * 2f - 1f);

            float y =
                centerFactor * centerLift;

            //----------------------------------
            // 부채꼴 회전
            //----------------------------------

            float angle =
                Mathf.Lerp(
                    dynamicRotation,
                    -dynamicRotation,
                    t);

            //----------------------------------
            // 적용
            //----------------------------------

            rect.anchoredPosition =
                new Vector2(x, y);

            rect.localRotation =
                Quaternion.Euler(
                    0,
                    0,
                    angle);

            rect.SetSiblingIndex(i);
        }
    }
}