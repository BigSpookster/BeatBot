using UnityEngine;
using FMODUnity;
using System;
using NUnit.Framework;
using UnityEngine.Events;

public class BossEnemy : GroundEnemy
{
    // Boss enemy has its own sound effect variables
    [SerializeField] private EventReference swordAttackSound;
    [SerializeField] private EventReference swordAttackWindup;
    [SerializeField] private EventReference chargeAttackSound;
    [SerializeField] private EventReference chargeAttackWindup;
    [SerializeField] private EventReference projectileAttackSound;
    [SerializeField] private EventReference projectileAttackWindup;
    [SerializeField] private EventReference fireAttackSound;
    [SerializeField] private EventReference fireAttackWindup;

    private CapsuleCollider2D swordCollider = null;
    private SpriteRenderer swordSprite = null;

    private CapsuleCollider2D upAttackCollider = null;
    private SpriteRenderer upAttackSprite = null;

    [SerializeField] private float ChargeSpeed = 3f;
    [SerializeField] private float JumpSpeed = 3f;

    // Types of possible attacks
    private bool swordAttack = false;
    private bool chargeAttack = false;
    private bool projectileAttack = false;
    private bool fireAttack = false;

    [SerializeField] private int fireFloorLength = 5;
    private int fireFloorCount = 0;

    // To check if it is time to choose an attack
    private bool hasChosenAttack = false;

    // Boss's projectile
    [SerializeField] private GameObject projectile1;
    [SerializeField] private GameObject projectile2;
    [SerializeField] private Transform projectilePos1;
    [SerializeField] private Transform projectilePos2;


    [SerializeField] private float minAngle = 60f;

    protected override void Awake()
    {
        base.Awake();
        
        // Finding the correct child
        Transform checkChildTranform = transform.Find("Sword");

        // If it exists, get the sword's collider and sprite
        if (checkChildTranform != null)
        {
            swordCollider = checkChildTranform.GetComponent<CapsuleCollider2D>();
            swordSprite = checkChildTranform.GetComponent<SpriteRenderer>();

        }

        // Otherwise, there might be an error
        else
            Debug.Log("Error: sword child was not found...");

        // Finding the UpAttack child
        checkChildTranform = transform.Find("UpAttack");

        // If it exists, get the sword's collider and sprite
        if (checkChildTranform != null)
        {
            upAttackCollider = checkChildTranform.GetComponent<CapsuleCollider2D>();
            upAttackSprite = checkChildTranform.GetComponent<SpriteRenderer>();

        }

        // Otherwise, there might be an error
        else
            Debug.Log("Error: UpAttack child was not found...");

    }

    protected override void Start()
    {
        base.Start();

        // Play the more intense music
        MusicManager.Instance.SetMusicParameter("BossFight", 1);

    }

    private void ChooseAttack()
    {
        // Make sure both are set to false to start
        swordAttack = false;
        chargeAttack = false;

        int choice = UnityEngine.Random.Range(0, 2);

        // Choose sword attack
        if (choice == 0)
            swordAttack = true;

        // Choose charge attack
        if (choice == 1)
            chargeAttack = true;

    }

    private void ChooseRangedAttack()
    {
        // Make sure both are set to false to start
        projectileAttack = false;
        fireAttack = false;

        int choice = UnityEngine.Random.Range(0, 2);

        // Choose projectile attack
        if (choice == 0)
            projectileAttack = true;

        // Choose fire attack
        if (choice == 1)
            fireAttack = true;

    }

    protected override void Attack()
    {
        base.Attack();

        // If the fire floor is activated, keep counting down
        if (fireFloorCount > 0)
            fireFloorCount--;

        // Disable the fire floor
        if (fireFloorCount == 0)
            DisableFireFloor();

        // Time to choose an attack
        if (isAttacking && !hasChosenAttack)
        {
            ChooseAttack();
            hasChosenAttack = true;

        }

        if (isAttacking && hasChosenAttack)
        {
            // Sword attack
            if (swordAttack)
            {
                switch (attackStage)
                {
                    // Get ready to swing!
                    case 0:
                        MusicManager.Instance.PlayOneShotSound(swordAttackWindup, this.transform.position);
                        FreezeInPlace();
                        break;

                    // Skip 1 beat, then initiate the attack
                    case 2:
                        MusicManager.Instance.PlayOneShotSound(swordAttackSound, this.transform.position);
                        InitiateSwing();
                        break;

                    // Finish the attack
                    case 3:
                        DisableSword();
                        break;

                    // Jump away
                    case 4:
                        JumpAway();
                        break;

                    // Get ready for followup attack
                    case 5:
                        animator.SetBool("isJumping", false);
                        ChooseRangedAttack();

                        FreezeInPlace();


                        // Projectile Attack
                        if (projectileAttack)
                        {
                            animator.SetBool("isShooting", true);
                            MusicManager.Instance.PlayOneShotSound(projectileAttackWindup, this.transform.position);

                        }

                        // Fire attack
                        if (fireAttack)
                        {
                            animator.SetBool("isJumping", true);
                            MusicManager.Instance.PlayOneShotSound(fireAttackWindup, this.transform.position);

                        }

                        break;

                    // Do followup attack
                    case 6:

                        // Projectile Attack
                        if (projectileAttack)
                        {
                            MusicManager.Instance.PlayOneShotSound(projectileAttackSound, this.transform.position);
                            ShootProjectile();

                        }

                        // Fire attack
                        if (fireAttack)
                        {
                            MusicManager.Instance.PlayOneShotSound(fireAttackSound, this.transform.position);
                            TriggerFireFloor();

                            // Reset the fire floor count
                            fireFloorCount = fireFloorLength;

                        }

                        break;

                    // Done attacking
                    case 7:
                        animator.SetBool("isShooting", false);
                        animator.SetBool("isJumping", false);
                        isAttacking = false;
                        attackStage = 0;
                        break;

                }

            }

            // Charge Attack
            else if (chargeAttack)
            {
                switch(attackStage)
                {
                    case 0:
                        MusicManager.Instance.PlayOneShotSound(chargeAttackWindup, this.transform.position);
                        FreezeInPlace();
                        break;

                    // Skip 1 beat, then initiate the attack
                    case 2:
                        MusicManager.Instance.PlayOneShotSound(chargeAttackSound, this.transform.position);
                        charge();
                        break;

                    // Finish the attack by freezing again
                    case 3:
                        animator.SetBool("isCharging", false);
                        FreezeInPlace();
                        break;

                    // Jump away
                    case 4:
                        JumpAway();
                        break;

                    // Get ready for followup attack
                    case 5:
                        animator.SetBool("isJumping", false);
                        ChooseRangedAttack();

                        FreezeInPlace();


                        // Projectile Attack
                        if (projectileAttack)
                        {
                            animator.SetBool("isShooting", true);
                            MusicManager.Instance.PlayOneShotSound(projectileAttackWindup, this.transform.position);

                        }

                        // Fire attack
                        if (fireAttack)
                        {
                            animator.SetBool("isJumping", true);
                            MusicManager.Instance.PlayOneShotSound(fireAttackWindup, this.transform.position);

                        }

                        break;

                    // Do followup attack
                    case 6:

                        // Projectile Attack
                        if (projectileAttack)
                        {
                            MusicManager.Instance.PlayOneShotSound(projectileAttackSound, this.transform.position);
                            ShootProjectile();

                        }

                        // Fire attack
                        if (fireAttack)
                        {
                            MusicManager.Instance.PlayOneShotSound(fireAttackSound, this.transform.position);
                            TriggerFireFloor();

                            // Reset the fire floor count
                            fireFloorCount = fireFloorLength;

                        }

                        break;

                    // Done attacking
                    case 7:
                        animator.SetBool("isShooting", false);
                        animator.SetBool("isJumping", false);
                        isAttacking = false;
                        attackStage = 0;
                        break;

                }
            }

            // If the attack is over, set the next attack
            if (!isAttacking)
            {
                nextAttack = attackInterval - 1;
                hasChosenAttack = false;

            }
                

            else
                attackStage++;

        }

    }

    private void JumpAway()
    {
        Vector2 directionOfPlayer = (playerTransform.position - this.transform.position).normalized;
        animator.SetBool("isJumping", true);

        // Move away from player
        MoveEnemy(-directionOfPlayer, JumpSpeed);

    }

    private void ShootProjectile()
    {
        Instantiate(projectile1, projectilePos1.position, Quaternion.identity);
        Instantiate(projectile2, projectilePos2.position, Quaternion.identity);

    }

    private void TriggerFireFloor()
    {
        GameObject[] allFires = GameObject.FindGameObjectsWithTag("FireFloor");

        int len = allFires.Length;
        for (int i = 0; i < len; i++)
        {
            BoxCollider2D curCollider = allFires[i].GetComponent<BoxCollider2D>();
            SpriteRenderer curSprite = allFires[i].GetComponent<SpriteRenderer>();

            curCollider.enabled = true;
            curSprite.enabled = true;

        }

    }

    private void DisableFireFloor()
    {
        GameObject[] allFires = GameObject.FindGameObjectsWithTag("FireFloor");

        int len = allFires.Length;
        for (int i = 0; i < len; i++)
        {
            BoxCollider2D curCollider = allFires[i].GetComponent<BoxCollider2D>();
            SpriteRenderer curSprite = allFires[i].GetComponent<SpriteRenderer>();

            curCollider.enabled = false;
            curSprite.enabled = false;

        }

    }

    private void charge()
    {
        Vector2 directionOfPlayer = (playerTransform.position - this.transform.position).normalized;
        animator.SetBool("isCharging", true);
        MoveEnemy(directionOfPlayer, ChargeSpeed);

    }

    private void InitiateSwing()
    {
        // Make sure the attack faces the player
        Vector2 directionOfPlayer = (playerTransform.position - this.transform.position).normalized;

        // Check if the player is above the sword enemy
        float angle = Mathf.Atan2(directionOfPlayer.y, directionOfPlayer.x) * Mathf.Rad2Deg;
        if (angle >= minAngle && angle <= 180 - minAngle)
            EnableUpAttack();

        else
        {
            CheckForLeftOrRightFacing(directionOfPlayer);
            
            EnableSword();

        }
        
    }

    private void EnableUpAttack()
    {
        animator.SetBool("isSwinging", true);
        upAttackCollider.enabled = true;
        upAttackSprite.enabled = true;

    }

    // Enables the sword's sprite and collider
    private void EnableSword()
    {
        animator.SetBool("isSwinging", true);
        swordCollider.enabled = true;
        swordSprite.enabled = true;

    }

    // Disables the sword's sprite and collider, even for UpAttacks
    private void DisableSword()
    {
        swordCollider.enabled = false;
        swordSprite.enabled = false;
        animator.SetBool("isSwinging", false);

        upAttackCollider.enabled = false;
        upAttackSprite.enabled = false;

    }

}
