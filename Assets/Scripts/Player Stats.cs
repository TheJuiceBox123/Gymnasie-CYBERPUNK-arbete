using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    void Start()
    {
        Health health = GetComponent<Health>();
        health.SetMaxHP(Mathf.RoundToInt(health.maxHP * (1f + GameManager.Bonus(StatType.Health))));
        //Debug.Log("PlayerStats applied, max HP is now " + health.maxHP);
    }
}
