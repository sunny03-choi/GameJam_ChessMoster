using UnityEngine;
using UnityEngine.UI;
using TMPro;



public class BattleManager : MonoBehaviour
{
    [SerializeField] private TMP_Text turnText;
    [SerializeField] private Button turnEndButton;

    private bool InProgress = false;
    private int countTurn = 0;

    private void Awake()
    {
        turnEndButton.interactable = false;
    }
    
    

    public void StartTurn()
    {   
        // 이미 턴 진행 중이면 중복 시작하지 않기
        // 턴 번호 1 증가
        // 덱 셔플
        // 손패에 카드 한 장 추가
        // 턴 상태를 진행 중으로 변경
        if (InProgress)
            return;

        countTurn++;
        turnText.text = $"{countTurn}";
        DeckManager.Instance.shuffleDeck();
        //DeckManager.Instance.AddCardTurn(); //CardData호출하여 데이터 건네 받아야됨.
        InProgress = true;
        turnEndButton.interactable = true;
        Debug.Log($"Turn {countTurn} started.");
    }


    
    public void EndTurn()
    {
        // 진행 중이 아닐 때는 종료 처리하지 않기
        // 턴 상태를 종료로 변경
        if (!InProgress)
            return;

        InProgress = false;
        turnEndButton.interactable = false;
        Debug.Log($"Turn {countTurn} ended.");
        // 다음턴 시작을 위해 NetworkManager/gameManager에 턴 종료 신호 보내기
    }

    private void Start()
    {
        StartTurn();
    }
}
