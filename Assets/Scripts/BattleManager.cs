//<summary>
//멀티플레이어 환경에서 턴을 관리하기 위해 NETWORK MANAGER에게 턴 시작/종료,
//상대방의 카드 사용 여부 등을 전달하는 클래스
//</summary>

using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattleManager : MonoBehaviour
{
    [SerializeField] private TMP_Text turnText;
    [SerializeField] private Button turnEndButton;
    [SerializeField] private HandManager handManager;

    public bool IsTurnInProgress { get; private set; }
    public int TurnNumber { get; private set; }

    private void Awake()
    {
        turnEndButton.interactable = false;
    }

    private void Start()
    {
        StartTurn();
    }

    public void StartTurn()
    {
        if (IsTurnInProgress)
            return;

        if (handManager == null || !handManager.HasValidDeck)
        {
            Debug.LogError("시작 덱에 카드가 20장 필요합니다.", this);
            return;
        }

        TurnNumber++;
        IsTurnInProgress = true;
        handManager.DrawCards(1);
        turnText.text = TurnNumber.ToString();
        turnEndButton.interactable = true;
    }

    public void EndTurn()
    {
        if (!IsTurnInProgress)
            return;

        IsTurnInProgress = false;
        turnEndButton.interactable = false;
        handManager.ReturnUsedSkillsToDeck();
    }

    public void EndTurnAndStartNext()
    {
        if (!IsTurnInProgress)
            return;

        EndTurn();
        StartTurn();
    }
}
