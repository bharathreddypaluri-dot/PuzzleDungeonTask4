using UnityEngine;

public class Spikes : MonoBehaviour
{
    public PlayerMovement Player;

    public Sprite AttackSprite;

    private SpriteRenderer spriterenderer;
    
    private float LastTime = 0f;
    private float cooldowntime = 1f;

    public LayerMask PlayerLayer;

    public float attackrange =1f;

    Animator anim;

    void Awake()
    {
        anim = GetComponent<Animator>();
        spriterenderer = GetComponent<SpriteRenderer>();

    }
    void Update()
    {
        CheckForNearbyColliders();
    }

  /*  void OnTriggerEnter2D(Collider2D collision)
    {
        if( collision.CompareTag("Player") && spriterenderer.sprite == AttackSprite)
        {
            Player.PlayerDamage(5f);
        }
    }
    */
    void CheckForNearbyColliders()
    {
        Collider2D[] hit = Physics2D.OverlapCircleAll(transform.position, attackrange, PlayerLayer);

        foreach (Collider2D player in hit)
        {
            if(Time.time >= LastTime + cooldowntime && spriterenderer.sprite == AttackSprite)
            {
                Player.PlayerDamage(5f);
                LastTime = Time.time;
            }
        }
    }

    void OnDrawGizmosSelected()
    {
       Gizmos.color = Color.red;
       Gizmos.DrawWireSphere(transform.position , attackrange); 
    }
}
