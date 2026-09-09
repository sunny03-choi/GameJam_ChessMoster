using System.Collections.Generic;
using UnityEngine;

public class HandManager : MonoBehaviour
{
    [Header("Card")]
    public GameObject cardPrefab;
    public Transform handArea;

    [Header("Layout")]
    public float radius = 1200f;
    public float maxAngle = 25f;

    private readonly List<GameObject> cards = new();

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
        if (cards.Count == 0)
            return;

        for (int i = 0; i < cards.Count; i++)
        {
            RectTransform rect =
                cards[i].GetComponent<RectTransform>();

            float t =
                cards.Count == 1
                ? 0.5f
                : (float)i / (cards.Count - 1);

            //----------------------------------
            // 각도
            //----------------------------------

            float angle =
                Mathf.Lerp(
                    -maxAngle,
                     maxAngle,
                     t);

            float rad =
                angle * Mathf.Deg2Rad;

            //----------------------------------
            // 원호 위치
            //----------------------------------

            float x =
                Mathf.Sin(rad) * radius;

            float y =
                -(
                    radius
                    - Mathf.Cos(rad) * radius
                );

            rect.anchoredPosition =
                new Vector2(x, y + 150f);

            //----------------------------------
            // 회전
            //----------------------------------            
            rect.localRotation =
                Quaternion.Euler(
                    0,
                    0,
                    angle);

            //----------------------------------
            // 렌더 순서
            //----------------------------------

            rect.SetSiblingIndex(i);
        }
    }
}