using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerCombat : MonoBehaviour
{
    [Header("Stats")]
    public PlayerStats combatStats = new PlayerStats();
    
    [Header("Scaling")]
    public float heavyScaleMultiplier = 1.5f;

    private CombatSystem combatSystem;
    private bool isAttacking = false;
    private CharMove charMove;
    private EnemyTarget targeting;
    private Animator anim;
    private ManaSystem manaSystem;

    private const string light = "Light";
    private const string heavy = "Heavy";
    private const string special = "Special";
    public float specialMultiplier = 6.0f;

    private float regenerationTimer = 0f;
    
    void Start()
    {
        anim = GetComponent<Animator>();
        charMove = GetComponent<CharMove>();
        targeting = GetComponent<EnemyTarget>();
        combatSystem = GetComponentInChildren<CombatSystem>();

        manaSystem = GetComponent<ManaSystem>();
    }

    void Update()
    {
        HandleInput();
        ApplyRegeneration();
    }

    void HandleInput()
    {
        if (!isAttacking)
        {
            bool inputLight = (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                              || (Gamepad.current != null && Gamepad.current.rightShoulder.wasPressedThisFrame);

            bool inputHeavy = (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
                              || (Gamepad.current != null && Gamepad.current.rightTrigger.wasPressedThisFrame);

            bool inputSpecial = (Gamepad.current != null && Gamepad.current.leftTrigger.wasPressedThisFrame)
                            || (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame);

            AnimatorStateInfo currentState = anim.GetCurrentAnimatorStateInfo(0);
            bool isInLightLockedCombo = currentState.IsTag("LightLocked");
            bool isInHeavyLockedCombo = currentState.IsTag("HeavyLocked");
            bool isInSpecialLockedCombo = currentState.IsTag("SpecialLocked");
            

            if (inputLight && !isInLightLockedCombo)
            {
                PerformCombo(light);
            }
            else if (inputHeavy && !isInHeavyLockedCombo)
            {
                PerformCombo(heavy);
            }
            else if (inputSpecial && !isInSpecialLockedCombo)
            {
                if (manaSystem != null)
                {
                    if (manaSystem.TryConsumeManaForSpecial())
                    {
                        PerformCombo(special);
                    }
                    else
                    {
                        Debug.Log("Pas assez de mana pour lancer l'attaque spéciale !");
                    }
                }
                else
                {
                    PerformCombo(special);
                }
            }
        }
    }

    void PerformCombo(string currentCombo)
    {
        isAttacking = true;
        if (charMove != null) charMove.canMove = false;
        
        FaceTarget();

        int currentDamage = combatStats.baseDamage;

        if (currentCombo == heavy)
        {
            currentDamage = Mathf.RoundToInt(combatStats.baseDamage * combatStats.heavyMultiplier);
        }

        else if (currentCombo == special)
        {
            currentDamage = Mathf.RoundToInt(combatStats.baseDamage * specialMultiplier);
        }


        if (combatSystem != null)
        {
            combatSystem.setcurrentDamage(currentDamage);
            combatSystem.setHeavy(currentCombo);
        }
        
        anim.SetTrigger(currentCombo);
    }
    
    void FaceTarget()
    {
        if (targeting != null && targeting.currentTarget != null)
        {
            Vector3 directionToEnemy = (targeting.currentTarget.position - transform.position).normalized;
            directionToEnemy.y = 0;
            if (directionToEnemy != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(directionToEnemy);
        }
    }
    
    void ApplyRegeneration()
    {
        if (combatStats.regenerationRate > 0)
        {
            Health playerHealth = GetComponent<Health>();
            if (playerHealth != null)
            {
                regenerationTimer += Time.deltaTime;
                if (regenerationTimer >= 1f)
                {
                    playerHealth.Heal(combatStats.regenerationRate);
                    regenerationTimer = 0f;
                }
            }
        }
    }
    public void OnSpecialVFXCall()
    {
        if (combatSystem != null) combatSystem.TriggerSpecial();
    }

    public void OnAttackAnimationEnd()
    {
        isAttacking = false;
    }
    
    public void OnAttackVFXCall()
    {
        if(combatSystem != null) combatSystem.TriggerSlash();
    }

    public void OnAnimationEnd()
    {
        if (charMove != null && !isAttacking) charMove.canMove = true;
    }
}