using UnityEngine;
using System.Collections.Generic;

public class DeckManager : MonoBehaviour
{
    public static DeckManager Instance;

    public List<CardData> deck = new();

    private void Awake()
    {
        Instance = this;
    }

    public CardData DrawCard()
    {
        if (deck.Count == 0)
            return null;

        CardData card = deck[0];

        deck.RemoveAt(0);

        return card;
    }

    public void shuffleDeck()
    {
        /*
        for (int i = 0; i < deck.Count; i++)
        {
            CardData temp = deck[i];
            int randomIndex = Random.Range(i, deck.Count);
            deck[i] = deck[randomIndex];
            deck[randomIndex] = temp;
        }
        */
    }

    public void AddCardTurn(CardData card)
    {
        /*
        deck.Add(card);
        */
    }
}