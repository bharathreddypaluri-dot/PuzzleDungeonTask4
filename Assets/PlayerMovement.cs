using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed = 5f;
    private Animator animator;

   private Vector2 LastDir = Vector2.down;
    private bool isMoving;

    public float PlayerHealth = 100f;

    public float attackRange = 1f;
    public float attackDamage = 20f;

    public LayerMask EnemyLayer;

    private Vector2 DeathDir;

    private float specitalAttackCooldown = 5f;

    private float lastSpecialAttackTime = 0f;

    [SerializeField] private ParticleSystem DustEffect;

    private ParticleSystem dustInstance;

    [SerializeField]public Transform DustSpawnPoint;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        dustInstance = Instantiate(DustEffect, DustSpawnPoint.position, Quaternion.identity, DustSpawnPoint);
        
         dustInstance.Stop();
        
    }

    // Update is called once per frame
    void Update()
    {
        float X = Input.GetAxisRaw("Horizontal");
        float Y = Input.GetAxisRaw("Vertical");

         if(Input.GetMouseButtonDown(0))    
        {
            Attack();
        }

        if(Input.GetKeyDown(KeyCode.Space) && Time.time >= lastSpecialAttackTime + specitalAttackCooldown)
        {
            SpecialAttack();
            lastSpecialAttackTime = Time.time;
        }

        
        UpdateAnimationState();
    }
   void FixedUpdate()
   {
        float X = Input.GetAxisRaw("Horizontal");
        float Y = Input.GetAxisRaw("Vertical");

        Vector2 movement = new Vector2(X, Y);
        rb.linearVelocity = movement * speed;
        
    }
private void UpdateAnimationState()
{
    if (rb.linearVelocity.magnitude >= 0.1f)
    {
        LastDir = rb.linearVelocity.normalized;
        animator.SetBool("isMoving", true);
      
      if(!dustInstance.isPlaying)
            {
                dustInstance.Play();
            }
        
    
    }
    else
    {
        animator.SetBool("isMoving", false);

            if (dustInstance.isPlaying)
            {
                dustInstance.Stop();
            }
        
    }

        animator.SetFloat("X", LastDir.x);
        animator.SetFloat("Y", LastDir.y);
}


void Attack()
    {
        EnemyMovement enemy = FindFirstObjectByType<EnemyMovement>();

        animator.SetTrigger("Attack");

        if (enemy != null)
        {
            Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, attackRange, EnemyLayer);
            foreach (Collider2D enemyCollider in enemies)
            {
                enemyCollider.SendMessage("EnemyTakeDamage", attackDamage);
            }
        }
    }

    void SpecialAttack()
    {
        EnemyMovement enemy = FindFirstObjectByType<EnemyMovement>();

        animator.SetTrigger("Attack");

        if (enemy != null)
        {
            Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, attackRange, EnemyLayer);
            foreach (Collider2D enemyCollider in enemies)
            {
               EnemyMovement Enemy = enemyCollider.GetComponent<EnemyMovement>();
               if (Enemy != null)
               {
                   Enemy.SpecialEnemyDamage(attackDamage * 2);
            }
        }
    }

    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }



    public void PlayerDamage(float damage)
    {

          DeathDir = (FindFirstObjectByType<EnemyMovement>().transform.position - transform.position).normalized;

          float deathX = DeathDir.x >=0 ? 1f : -1f;

          animator.SetFloat("X", deathX);
          animator.SetFloat("Y", 0f);
          animator.SetTrigger("Hurt");

        PlayerHealth -= damage;
        Debug.Log("Player Health: " + PlayerHealth);

        if (PlayerHealth <= 0)
        {

            animator.SetFloat("X", deathX);
            animator.SetFloat("Y", 0f);
            animator.SetBool("isDead", true);
        
        Debug.Log("Player Died");

            rb.linearVelocity = Vector2.zero;
            gameObject.GetComponent<BoxCollider2D>().enabled = false;
            this.enabled = false;
        }
    }
}
