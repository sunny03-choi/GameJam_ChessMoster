using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardView : MonoBehaviour
{
    [Header("공통(UI)")]
    public TMP_Text cardNameText;
    public TMP_Text descriptionText;

    [Header("유닛 스탯")]
    public TMP_Text attackText;
    public TMP_Text healthText;
    public TMP_Text rangeText;
    public TMP_Text distanceText;
    public TMP_Text starText;

    public CardData cardData;

    private void Start()
    {
        Refresh();
    }

    public void SetCard(CardData data)
    {
        cardData = data;

        Refresh();
    }

    public void Refresh()
    {
        /*
        Debug.Log($"{name} Refresh 호출");
        Debug.Log($"attackText = {attackText}");
        Debug.Log($"healthText = {healthText}");
        Debug.Log($"rangeText = {rangeText}");
        Debug.Log($"distanceText = {distanceText}");
        */
        
        if (cardData == null)
        return;

        // 이름
        cardNameText.text = cardData.cardName;

        // 설명
        descriptionText.text =
            cardData.description;

        // 유닛일 경우
        if (cardData is UnitCardData unit)
        {
            attackText.text =
                unit.attack.ToString();

            healthText.text =
                unit.health.ToString();

            rangeText.text =
                unit.range.ToString();

            distanceText.text =
                unit.distance.ToString();
            /*
            starText.text =
                unit.star.ToString(); //TODO: 별 갯수 UI 구현 필요
            Debug.Log($"starText = {starText}");
            */
        
        }
        

    }
}


