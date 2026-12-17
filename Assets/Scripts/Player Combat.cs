using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    [Header("Attack")]
    public Transform attackPoint; // empty child positioned in front of the player
    public LayerMask enemyLayer;
    public GameObject attackVisual; // the visual object that "flashes" during attack
    public float flashDuration; // how long the "flash" object is visible

    [Header("Combo")]
    public int[] comboDamage = {}; // damage per swing
    public float[] comboKnockback = {}; // finisher hits much harder
    public Vector2[] comboSize = { // hitbox size per swing (width, height)
        new Vector2(),
        new Vector2(),
        new Vector2()
    };
    public float attackInterval; // minimum time between swings
    public float comboWindow; // time after a swing to continue the combo
    public float comboEndCooldown; // short pause after the 3rd hit

    private int comboStep = 0; // which swing its on: 0, 1, 2
    private float lastAttackTime;
    private float nextAttackTime;
    private Coroutine flashRoutine;

    public void AttackInput(InputAction.CallbackContext context)
    {
        if (Time.timeScale == 0f) return;
        if (!context.performed) return; // fires once on key press
        if (Time.time < nextAttackTime) return; // too soon after the last swing

        Attack();
    }

    void Attack()
    {
        // if there's too much time after the last swing, the combo resets
        if (Time.time - lastAttackTime > comboWindow)
            comboStep = 0;

        int step = comboStep;
        Debug.Log("Combo hit " + (step + 1));

        float facing = Mathf.Sign(transform.localScale.x);
        Vector2 knockbackDir = new Vector2(facing, 0f);

        int damage = Mathf.RoundToInt(comboDamage[step] * (1f + GameManager.Bonus(StatType.Damage)));
        float cooldownMultiplier = 1f - GameManager.Bonus(StatType.Cooldown);
        //Debug.Log($"Damage: base {comboDamage[step]} -> {damage}, cooldown multiplier {cooldownMultiplier}");

        Collider2D[] hitEnemies = Physics2D.OverlapBoxAll(attackPoint.position, comboSize[step], 0f, enemyLayer);

        foreach (Collider2D enemy in hitEnemies)
        {
            Debug.Log("Hit: " + enemy.name);

            Health enemyHealth = enemy.GetComponent<Health>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeHit(damage, knockbackDir, comboKnockback[step]);
            }
        }

       
        // hitstop only when something was hit, longer on the finisher
        //if (hitEnemies.Length > 0 && HitStop.Instance != null)
            //HitStop.Instance.Freeze(step == comboDamage.Length - 1 ? 0f : 0);

        // restart the flash so rapid swings don't overlap
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashAttackVisual());

        // remember this swing and advance to the next step
        lastAttackTime = Time.time;
        comboStep++;

        if (comboStep >= comboDamage.Length)
        {
            comboStep = 0; // combo finished
            nextAttackTime = Time.time + comboEndCooldown * cooldownMultiplier; // pause after the finisher
        }
        else
        {
            nextAttackTime = Time.time + attackInterval * cooldownMultiplier;
        }
    }

    System.Collections.IEnumerator FlashAttackVisual()
    {
        attackVisual.SetActive(true);
        yield return new WaitForSeconds(flashDuration);
        attackVisual.SetActive(false);
    }

    // visualize all three hitboxes in the editor
    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null || comboSize == null) return;

        for (int i = 0; i < comboSize.Length; i++)
        {
            // yellow for the first swing, shifting to red for the finisher
            Gizmos.color = Color.Lerp(Color.yellow, Color.red, (float)i / Mathf.Max(1, comboSize.Length - 1));
            Gizmos.DrawWireCube(attackPoint.position, comboSize[i]);
        }
    }
}