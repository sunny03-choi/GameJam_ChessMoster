using UnityEngine;
using UnityEngine.EventSystems;

public class CardDrag :
    MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    private RectTransform rectTransform;
    private Canvas canvas;

    private Vector2 startPos;
    private HandManager handManager;

    [Header("Drop Area")]
    public RectTransform playArea;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        handManager = FindFirstObjectByType<HandManager>();

        // 자동 연결 (Inspector에 안 넣었을 경우)
        if (playArea == null)
        {
            GameObject area = GameObject.Find("PlayArea(UI)");

            if (area != null)
                playArea = area.GetComponent<RectTransform>();
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        startPos = rectTransform.anchoredPosition;

        // 다른 카드보다 위에 표시
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition +=
            eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (playArea == null)
        {
            Debug.LogWarning("PlayArea가 연결되지 않았습니다.");
            ReturnToHand();
            return;
        }

        bool isInPlayArea =
            RectTransformUtility.RectangleContainsScreenPoint(
                playArea,
                Input.mousePosition,
                canvas.worldCamera);

        if (isInPlayArea)
        {
            PlayCard();
        }
        else
        {
            ReturnToHand();
        }
    }

    private void ReturnToHand()
    {
        rectTransform.anchoredPosition = startPos;
    }

    private void PlayCard()
    {
        Debug.Log("카드 사용!");

        handManager.MoveCardToGraveyard(gameObject);
        //Destroy(gameObject);
        

        // 나중에는
        // BattleManager.Instance.UseCard(cardData);
        // transform.SetParent(discardPile);
        // 등으로 확장
    }
}