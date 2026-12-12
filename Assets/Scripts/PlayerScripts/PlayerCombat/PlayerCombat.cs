using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using static EnemyHealthManager;

public class PlayerCombat : MonoBehaviour
{
    // Reference to movement controller + animator
    private ThirdPersonController thirdPersonController;
    private Animator animator;

    // List of Attack Objects
    public List<PlayerAttack> combo;

    // Input Tracking
    float lastAttackTime;
    float lastComboEnd;
    int comboCounter;

    // audio
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hitSfx;

    void Start()
    {
        // Connect references
        thirdPersonController = GetComponent<ThirdPersonController>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        ExitAttack();
    }

    // Connects melee input value to player input system
    private void OnMeleeAttack(InputValue inputValue)
    {
        MeleeAttack();
    }

    // Do melee attack
    private void MeleeAttack()
    {
        // Check if more then 0.5f has passed, and if combo does not exceed number of attacks
        if (Time.time - lastComboEnd > 0.5f && comboCounter < combo.Count)
        {
            CancelInvoke("EndCombo");

            // 0.2f cooldown between attack
            if(Time.time - lastAttackTime >= 0.75f && !thirdPersonController.inAction)
            {
                thirdPersonController.inAction = true;

                // play animation
                animator.runtimeAnimatorController = combo[comboCounter].animatorOV;
                animator.Play("Attack", 0, 0);

                // do damage
                ApplyDamageInSphere(combo[comboCounter].damage);

                // increaes combo count and set last attack time
                comboCounter++;
                lastAttackTime = Time.time;

                // reset combo count if at max
                if(comboCounter >= combo.Count)
                {
                    EndCombo();
                }

                thirdPersonController.inAction = false;
            }
        }
    }

    // apply damage in radius
    private void ApplyDamageInSphere(float damageAmount)
    {
        Collider[] detected = Physics.OverlapSphere(transform.position, 1);
        bool landedHit = false;

        foreach (Collider hit in detected)
        {
            EnemyHealthManager enemyHealth = hit.GetComponentInParent<EnemyHealthManager>();
            if (enemyHealth != null)
            {
                enemyHealth.EnemyTakeDamage(damageAmount);
                landedHit = true;
            }
        }

        if (landedHit)
        {
            audioSource.pitch = Random.Range(0.92f, 1.08f);
            audioSource.PlayOneShot(hitSfx);
        }
    }

    // end combo if too long between attacks
    void ExitAttack()
    {
        if(animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.9 && animator.GetCurrentAnimatorStateInfo(0).IsTag("Attack"))
        {
            Invoke("EndCombo", 1);
        }
    }

    // end combo
    void EndCombo()
    {
        comboCounter = 0;
        lastComboEnd = Time.time;
    }

}

