using System.Collections;
using System.Runtime.CompilerServices;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Assertions.Must;

public class EnemyMovement : MonoBehaviour
{


    private Rigidbody2D rb;
    public float speed = 3f;
    public float DetectionRadius = 2f;

    public Transform Enemycentre;

    public LayerMask PlayerLayer;

    private Transform Player;

    private Animator animator;
    private Vector2 LastDir = Vector2.down;

    public float attackCooldown = 1f;

    public float attackRange = 1f;
    private float lastAttackTime = 0f;

    public float attackDamage = 10f;

    public float EnemyHealth = 40f;

    private Vector2 movement;

    private Vector2 DeathDir;

    private float deathX;

    private bool isKnockedBack = false;

    AudioManager audiomanager;

    AudioSource ZombieAudio;

    private Enemyspawner spawner;
    float distance;

    void Awake()
    {
        audiomanager = GameObject.FindGameObjectsWithTag("Audio")[0].GetComponent<AudioManager>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        ZombieAudio = GetComponent<AudioSource>();
        ZombieAudio.volume = 0.5f;
    }

    public void SetSpawner(Enemyspawner enemyspawner)
    {
        spawner = enemyspawner;
    }

    // Update is called once per frame
    void Update()
    {
      Collider2D[] player = Physics2D.OverlapCircleAll(Enemycentre.position , DetectionRadius , PlayerLayer);

    foreach (Collider2D playerCollider in player)
     {
        Vector2 direction = playerCollider.transform.position - transform.position;
         movement = direction.normalized ;
        LastDir = movement;
        rb.linearVelocity = movement * speed;
      distance = Vector2.Distance(playerCollider.transform.position, transform.position);
     }
      if(player.Length == 0 || distance<=attackRange)
        {
            rb.linearVelocity = Vector2.zero;
        }
        Animate();
        attackPlayer(player);
        if(isKnockedBack)
        {
            return; 
    }
    
    }

       
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(Enemycentre.position, DetectionRadius);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(Enemycentre.position, attackRange);

    }

    void Animate()
    {
          bool isMoving = rb.linearVelocity.magnitude > 0.1f;

        if(rb.linearVelocity.magnitude != 0f)
        {
            animator.SetBool("isMoving", true);
            
        }
        else
        {
            animator.SetBool("isMoving", false);
        }
        animator.SetFloat("X", LastDir.x);
        animator.SetFloat("Y", LastDir.y);

        if (isMoving && !ZombieAudio.isPlaying)
    {
        ZombieAudio.Play();
    }
    else if (!isMoving && ZombieAudio.isPlaying)
    {
        ZombieAudio.Stop();
    }

    }

   void attackPlayer(Collider2D[] players)
    {
        foreach (Collider2D playerCollider in players)
        {
            Player = playerCollider.transform;
            if (playerCollider != null)
            {
            float distanceToPlayer = Vector2.Distance(transform.position, playerCollider.transform.position);
            if (distanceToPlayer <= attackRange && Time.time >= lastAttackTime + attackCooldown)
            {
               // playerCollider.SendMessage("PlayerDamage", attackDamage,SendMessageOptions.DontRequireReceiver);
                 
                  PlayerMovement Player = playerCollider.GetComponentInParent<PlayerMovement>();
                  
    if (Player.PlayerHealth > 0)
      {
       Player.PlayerDamage(attackDamage);
       }
                    else
                    {
                        rb.linearVelocity = Vector2.zero;
                    }

                animator.SetTrigger("Attack");
                lastAttackTime = Time.time;
            }
            }
        }
    }


   public void EnemyTakeDamage(float damage)
    {
         DeathDir = (Player.position - transform.position).normalized;
            deathX = DeathDir.x >=0 ? 1f : -1f;

          animator.SetFloat("X", deathX);
          animator.SetFloat("Y", 0f);
           animator.SetTrigger("Hurt");
          
        EnemyHealth -= damage;
       Debug.Log("EnemyHealth: " + EnemyHealth);
        if(EnemyHealth <= 0)
        {
            spawner.EnemyDied();
            animator.SetFloat("X", deathX);
            animator.SetFloat("Y", 0f);
             ZombieAudio.enabled = false;
             audiomanager.PlaySFX(audiomanager.ZombieDie);

            animator.SetBool("isDead", true);

    
           Debug.Log("Enemy Died");       
            rb.linearVelocity = Vector2.zero;

           gameObject.GetComponent<BoxCollider2D>().enabled = false;

            this.enabled = false;
        }
    }

    public void SpecialEnemyDamage(float damage)
    {
        if(isKnockedBack)
            return;

         animator.SetFloat("X", deathX);
         animator.SetFloat("Y", 0f);
         animator.SetTrigger("Hurt");

        EnemyHealth -= damage;
        Debug.Log("Enemy took Special Damage");
        if(EnemyHealth > 0)
        {
        Debug.Log("Enemy Health: " + EnemyHealth);
        }

        Vector2  KnockDir = (Player.position - transform.position).normalized;
           StartCoroutine(KnockbackCoroutine(KnockDir));


        if(EnemyHealth <= 0)
        {
             spawner.EnemyDied();
            animator.SetFloat("X", deathX);
            animator.SetFloat("Y", 0f);
                ZombieAudio.enabled = false;
            audiomanager.PlaySFX(audiomanager.ZombieDie);
            animator.SetBool("isDead", true);
            
            Debug.Log("Enemy Died from Special Attack");
           
           rb.linearVelocity = Vector2.zero;
           gameObject.GetComponent<BoxCollider2D>().enabled = false;
            this.enabled = false;
        }
    }

    private IEnumerator KnockbackCoroutine(Vector2 knockDir)
    {
        isKnockedBack = true;

         rb.linearVelocity = Vector2 .zero;
         rb.AddForce(-knockDir * 50f, ForceMode2D.Impulse);
         yield return new WaitForSeconds(0.5f);
         isKnockedBack = false;
    }
    

}
