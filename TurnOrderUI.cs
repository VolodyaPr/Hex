using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; 

public class TurnOrderUI : MonoBehaviour
{
    [Header("Ссылки")]
    public TurnManager turnManager;
    public GameController gameController;
    public GridManager gridManager;

    [Header("UI")]
    public GameObject portraitPrefab;
    public Transform contentPanel;

    [Header("UI Дополнительно")]
    public TextMeshProUGUI roundText; 
    public Button endTurnButton;
    public UnitInfoUI unitInfoUI;

    void Start()
    {
        if (turnManager != null)
        {
            turnManager.OnTurnChanged += HandleTurnChanged;

            if (endTurnButton != null)
            {
                endTurnButton.onClick.AddListener(OnEndTurnClicked);
            }

            if (turnManager.ActiveUnit != null)
            {
                HandleTurnChanged(turnManager.ActiveUnit);
            }
        }

        if (gridManager != null && unitInfoUI != null)
        {
            gridManager.OnUnitSelected += unitInfoUI.ShowUnit;
        }
    }

    void OnDestroy()
    {
        if (turnManager != null)
        {
            turnManager.OnTurnChanged -= HandleTurnChanged;
        }

        if (gridManager != null && unitInfoUI != null)
        {
            gridManager.OnUnitSelected -= unitInfoUI.ShowUnit;
        }
    }

    private void HandleTurnChanged(UnitData activeUnit)
    {
        UpdateQueueUI();
        UpdateRoundTextAndButton(activeUnit);
    }

    private void UpdateQueueUI()
    {
        foreach (Transform child in contentPanel)
        {
            Destroy(child.gameObject);
        }

        List<UnitData> queue = turnManager.GetRemainingQueue();

        if (turnManager.ActiveUnit != null && turnManager.ActiveUnit.IsAlive)
        {
            queue.Insert(0, turnManager.ActiveUnit);
        }

        foreach (var unitData in queue)
        {
            if (unitData == null || !unitData.IsAlive) continue;

            GameObject portraitObj = Instantiate(portraitPrefab, contentPanel);

            Image bgImage = portraitObj.GetComponent<Image>();
            if (bgImage != null)
            {
                bgImage.color = unitData.Team == Team.Player ? new Color(0.2f, 0.6f, 1f) : new Color(1f, 0.2f, 0.2f);
            }

            string finalText = $"{unitData.DisplayName}\n<size=70%>{unitData.Initiative}</size>";

            TextMeshProUGUI tmpText = portraitObj.GetComponentInChildren<TextMeshProUGUI>();
            if (tmpText != null)
            {
                tmpText.text = finalText;
            }
            else
            {
                Text legacyText = portraitObj.GetComponentInChildren<Text>();
                if (legacyText != null)
                {
                    legacyText.text = $"{unitData.DisplayName}\n{unitData.Initiative}";
                }
                else
                {
                    Debug.LogWarning("На префабе портрета не найден ни Text, ни TextMeshProUGUI!");
                }
            }

            if (unitData == turnManager.ActiveUnit)
            {
                portraitObj.transform.localScale = Vector3.one * 1.1f;
            }

            Button btn = portraitObj.GetComponent<Button>();
            if (btn == null) btn = portraitObj.AddComponent<Button>();

            UnitData clickedData = unitData;
            btn.onClick.AddListener(() => OnPortraitClicked(clickedData));
        }
    }

    private void OnPortraitClicked(UnitData clickedUnit)
    {
        if (gameController != null && gameController.IsBusy) return;

        Unit unitObj = gameController.GetUnitObject(clickedUnit.Id);
        if (unitObj != null && unitObj.CurrentCell != null)
        {
            gridManager.ForceSelectCell(unitObj.CurrentCell);
        }
    }

    private void UpdateRoundTextAndButton(UnitData activeUnit)
    {
        if (turnManager != null && roundText != null)
        {
            roundText.text = $"Текущий ход: {turnManager.RoundCount}";
        }

        if (endTurnButton != null && activeUnit != null)
        {
            endTurnButton.interactable = (activeUnit.Team == Team.Player);
        }
    }

    private void OnEndTurnClicked()
    {
        if (gameController != null && gameController.IsBusy) return;

        if (turnManager != null && turnManager.ActiveUnit != null && turnManager.ActiveUnit.Team == Team.Player)
        {
            turnManager.EndPlayerTurn();
        }
    }
}