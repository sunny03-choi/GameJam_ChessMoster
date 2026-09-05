using System.Collections.Generic;
using UnityEngine;

public class HandManager : MonoBehaviour
{
    [Header("참조")]
    public GameObject cardPrefab;
    public Transform handArea;

    private List<GameObject> cards = new List<GameObject>();

    private void Start()
    {
        // 테스트용 카드 5장 생성
        for (int i = 0; i < 5; i++)
        {
            AddCard();
        }

        UpdateHand();
    }

    public void AddCard()
    {
        GameObject newCard = Instantiate(cardPrefab, handArea);
        cards.Add(newCard);
    }

    public void UpdateHand()
    {
        float cardSpacing = 250f;
        float curveHeight = 120f;
        float maxAngle = 25f;

        int count = cards.Count;

        for (int i = 0; i < count; i++)
        {
            float t = count == 1
                ? 0.5f
                : (float)i / (count - 1);

            RectTransform rect =
                cards[i].GetComponent<RectTransform>();

            float x = Mathf.Lerp(
                -cardSpacing * (count - 1) / 2f,
                 cardSpacing * (count - 1) / 2f,
                 t);

            float y =
                (1f - Mathf.Pow(t - 0.5f, 2) * 4f)
                * curveHeight;

            float angle =
                Mathf.Lerp(-maxAngle, maxAngle, t);

            rect.anchoredPosition =
                new Vector2(x, y);

            rect.localRotation =
                Quaternion.Euler(0, 0, angle);
        }
    }
}              
              