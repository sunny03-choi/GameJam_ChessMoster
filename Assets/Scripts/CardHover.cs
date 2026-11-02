using UnityEngine;
using UnityEngine.EventSystems;

public class CardHover :
    MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    private const float HoverLift = 80f;
    private Vector3 originalScale;
    private Vector2 originalPosition;
    private bool isHovered;

    private RectTransform rect;

    private HandManager handManager;

    private void Start()
    {
        rect = GetComponent<RectTransform>();

        originalScale = transform.localScale;
        originalPosition = rect.anchoredPosition;

        handManager =
            FindFirstObjectByType<HandManager>();
    }

    public void OnPointerEnter(
        PointerEventData eventData)
    {
        if (isHovered)
            return;

        isHovered = true;
        transform.SetAsLastSibling();

        transform.localScale =
            originalScale * 1.2f;

        rect.anchoredPosition +=
            Vector2.up * HoverLift;
    }

    public void OnPointerExit(
        PointerEventData eventData)
    {
        if (!isHovered)
            return;

        isHovered = false;
        transform.localScale =
            originalScale;

        if (IsManagedByHand())
        {
            handManager.UpdateHand();
        }
        else
        {
            rect.anchoredPosition = originalPosition;
        }
    }

    private bool IsManagedByHand()
    {
        if (handManager == null)
            return false;

        foreach (GameObject card in handManager.Cards)
        {
            if (card == gameObject)
                return true;
        }

        return false;
    }
}
