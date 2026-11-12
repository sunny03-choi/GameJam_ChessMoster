// <summary>
// 플레이어 한 명의 시작 덱, 셔플, 드로우와 카드 반환을 관리한다.
// </summary>
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DeckManager : MonoBehaviour
{
    [SerializeField] private List<CardData> deck = new();
    [SerializeField] private TMP_Text deckCountText;

    private List<CardData> drawPile;

    public bool HasValidStartingDeck { get; private set; }

    private void Awake()
    {
        drawPile = deck.FindAll(card => card != null);
        HasValidStartingDeck = drawPile.Count == 20;
        UpdateDeckCount();
    }

    public CardData DrawCard()
    {
        if (drawPile.Count == 0)
            return null;

        for (int i = drawPile.Count - 1; i > 0; i--)
        {
            int other = Random.Range(0, i + 1);
            (drawPile[i], drawPile[other]) = (drawPile[other], drawPile[i]);
        }

        int top = drawPile.Count - 1;
        CardData card = drawPile[top];
        drawPile.RemoveAt(top);
        UpdateDeckCount();
        return card;
    }

    public void ReturnCard(CardData card)
    {
        if (card == null)
            return;

        drawPile.Add(card);
        UpdateDeckCount();
    }

    private void UpdateDeckCount()
    {
        if (deckCountText != null)
            deckCountText.SetText("{0}", drawPile.Count);
    }
}
