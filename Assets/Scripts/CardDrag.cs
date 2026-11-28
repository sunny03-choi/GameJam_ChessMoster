// <summary>
// 카드 드래그 앤 드롭을 처리하는 스크립트
// </summary>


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

    private HandManager handManager;
    private BattleManager battleManager;
    private CardHover hover;
    private int dragTurn;

    [Header("Drop Area")]
    public RectTransform playArea;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        hover = GetComponent<CardHover>();

        // 자동 연결 (Inspector에 안 넣었을 경우)
        if (playArea == null)
        {
            GameObject area = GameObject.Find("PlayArea(UI)");

            if (area != null)
                playArea = area.GetComponent<RectTransform>();
        }
    }

    public void Bind(HandManager hand, BattleManager battle)
    {
        handManager = hand;
        battleManager = battle;
        if (hover != null)
            hover.Bind(hand);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (battleManager == null || !battleManager.IsTurnInProgress ||
            handManager == null || canvas == null)
            return;

        dragTurn = battleManager.TurnNumber;
        if (hover != null)
        {
            hover.OnPointerExit(eventData);
            hover.enabled = false;
        }

        // 다른 카드보다 위에 표시
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (dragTurn == 0)
            return;

        rectTransform.anchoredPosition +=
            eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (dragTurn == 0)
            return;

        bool canPlay = battleManager.IsTurnInProgress &&
            dragTurn == battleManager.TurnNumber &&
            playArea != null &&
            RectTransformUtility.RectangleContainsScreenPoint(
                playArea, eventData.position, eventData.pressEventCamera);

        dragTurn = 0;
        if (canPlay)
            RequestCardUse();

        if (hover != null)
            hover.enabled = true;

        handManager.UpdateHand();
    }

    private void RequestCardUse()
    {
        // 소환 또는 발동 시스템에 카드 사용을 요청할 자리.
    }

}
