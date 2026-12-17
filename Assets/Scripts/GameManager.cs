using UnityEngine;
using UnityEngine.SceneManagement;

public enum StatType { Damage, Health, Cooldown }

[System.Serializable]
public class UpgradeInfo
{
    public string displayName;
    public int baseCost = 100;
    public int costPerLevel = 75; // cost = baseCost + level*costPerLevel
    public int maxLevel = 5;
    public float bonusPerLevel = 0.1f;

}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance {  get; private set; }

    public UpgradeInfo[] upgrades =
    {
        new UpgradeInfo { displayName = "Damage", bonusPerLevel = 0.15f },
        new UpgradeInfo { displayName = "Health", bonusPerLevel = 0.2f },
        new UpgradeInfo { displayName = "Cooldown", bonusPerLevel = 0.08f }
    };

    private int[] statLevels = new int[3]; // one level per stat type

    public int GetLevel(StatType stat) => statLevels[(int)stat];
    public bool IsMaxed(StatType stat) => GetLevel(stat) >= upgrades[(int)stat].maxLevel;

    public int GetCost(StatType stat)
    {
        UpgradeInfo info = upgrades[(int)stat];
        return info.baseCost + GetLevel(stat) * info.costPerLevel;
    }

    public float GetBonus(StatType stat) => GetLevel(stat) * upgrades[(int)stat].bonusPerLevel;

    public static float Bonus(StatType stat) => Instance != null ? Instance.GetBonus(stat) : 0f;

    public bool TryBuyUpgrade(StatType stat)
    {
        if (IsMaxed(stat)) return false;

        int cost = GetCost(stat);
        if (money < cost) return false;

        money -= cost;
        statLevels[(int)stat]++;
        //Debug.Log($"Bought {stat}: now level {statLevels[(int)stat]}, money left {money}");
        return true;
    }

    public int money;
    private int pendingReward; // Reward of missions

    void Awake()
    {
        // Destroys duplicates of this script
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // Makes it survive scene changes
    }

    public void Startmission(string sceneName, int reward)
    {
        pendingReward = reward;
        Time.timeScale = 1f; // Unpause so the new scene isnt frozen
        SceneManager.LoadScene(sceneName);
    }

    public void CompleteMission(string returnScene)
    {
        money += pendingReward;
        pendingReward = 0;
        SceneManager.LoadScene(returnScene);
    }
}
