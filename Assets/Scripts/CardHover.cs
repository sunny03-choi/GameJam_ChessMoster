using UnityEngine;
using UnityEngine.EventSystems;

public class CardHover :
    MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    [Header("마우스 올리기(호버링)시 카드 자세히 보기")]
    Vector3 originalScale;
    Vector2 originalPos;

    RectTransform rect;

    private void Start()
    {
        rect = GetComponent<RectTransform>();

        originalScale = transform.localScale;
        originalPos = rect.anchoredPosition;
    }

    public void OnPointerEnter(
        PointerEventData eventData)
    {
        transform.SetAsLastSibling();

        transform.localScale =
            originalScale * 1.2f;

        rect.anchoredPosition =
            originalPos + Vector2.up * 120f;
    }

    public void OnPointerExit(
        PointerEventData eventData)
    {
        transform.localScale =
            originalScale;

        rect.anchoredPosition =
            originalPos;
    }
}