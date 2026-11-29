using UnityEngine;
using TMPro;

public class UnitInfoUI : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI attackText;
    public TextMeshProUGUI rangeText;
    public GameObject panelRoot; 

    public void ShowUnit(UnitData unit)
    {
        if (panelRoot == null) return;

        if (unit == null)
        {
            panelRoot.SetActive(false); 
            return;
        }

        panelRoot.SetActive(true); 

        panelRoot.SetActive(true);
        nameText.text = unit.DisplayName;
        healthText.text = $"HP: {unit.Health} / {unit.MaxHealth}";
        attackText.text = $"Урон: {unit.AttackDamage}";
        rangeText.text = $"Радиус атаки: {unit.AttackRange}";

        nameText.color = unit.Team == Team.Player ? Color.cyan : Color.red;
    }
}
