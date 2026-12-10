using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeMenu : MonoBehaviour
{
    public GameObject panel;
    public Button[] upgradeButtons; // damage, health, cooldown
    public TMP_Text[] upgradeLabels;
    public TMP_Text moneyText;

    void Start()
    {
        for (int i = 0; i < upgradeButtons.Length; i++)
        {
            int index = i;
            upgradeButtons[i].onClick.AddListener(() => Buy(index));
        }
        panel.SetActive(false);
    }

    public void Open()
    {
        Refresh();
        panel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Close()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
    }

    void Buy(int index)
    {
        GameManager.Instance.TryBuyUpgrade((StatType)index);
        Refresh();
    }

    void Refresh()
    {
        GameManager gm = GameManager.Instance;
        moneyText.text = "Money: $" + gm.money;

        for (int i = 0; i < upgradeButtons.Length; i++)
        {
            StatType stat = (StatType)i;
            UpgradeInfo info = gm.upgrades[i];
            string header = $"{info.displayName}  Lv {gm.GetLevel(stat)}/{info.maxLevel}";

            if (gm.IsMaxed(stat))
            {
                upgradeLabels[i].text = header + "/nMAX";
                upgradeButtons[i].interactable = false;
            }
            else
            {
                upgradeLabels[i].text = header + "/nCost: $" + gm.GetCost(stat);    
                upgradeButtons[i].interactable = gm.money >= gm.GetCost(stat);
            }
        }
    }
}
