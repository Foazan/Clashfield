using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardUI : MonoBehaviour
{
    public Image artImage;
    public TextMeshProUGUI costText;

    private ScriptableObject cardData;
    private int handIndex;

    public void UpdateCardVisuals(ScriptableObject data, int index)
    {
        this.cardData = data;
        this.handIndex = index;

        if (data is UnitData)
        {
            UnitData unitData = (UnitData)data;
            artImage.sprite = unitData.unitSprite;
            costText.text = unitData.energyCost.ToString();
        }
        else if (data is SpellData)
        {
            SpellData spellData = (SpellData)data;
            artImage.sprite = spellData.spellIcon;
            costText.text = spellData.energyCost.ToString();
        }
    }

    public void OnCardClicked()
    {
        PlacementManager.Instance.SelectCard(handIndex);
    }
}