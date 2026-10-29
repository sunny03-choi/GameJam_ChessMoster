using UnityEngine;
using UnityEngine.EventSystems;

public class CardHover :
    MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    private Vector3 originalScale;

    private RectTransform rect;

    private HandManager handManager;

    private void Start()
    {
        rect = GetComponent<RectTransform>();

        originalScale = transform.localScale;

        handManager =
            FindFirstObjectByType<HandManager>();
    }

    public void OnPointerEnter(
        PointerEventData eventData)
    {
        transform.SetAsLastSibling();

        transform.localScale =
            originalScale * 1.2f;

        rect.anchoredPosition +=
            Vector2.up * 220f;
    }

    public void OnPointerExit(
        PointerEventData eventData)
    {
        transform.localScale =
            originalScale;

        handManager.UpdateHand();
    }
}