using System;
using UnityEngine;

public class Enemyspawner : MonoBehaviour
{
 public GameObject ItemPrefab;

 public GameObject Lever;

 public float SpawnRadius;

 int Enemies;

 float SpawnTime =2f;

 float LastTime = 0f;

 float EnemiesDead =0f;

 bool playerInrange = false;
 
 
 void Update()
    {
        if(!playerInrange)
        {
            return;
        }
        
        if(Time.time >= LastTime + SpawnTime)
        {
            SpawnEnemyatRandom();
            LastTime = Time.time;
        }
    }


 void SpawnEnemyatRandom()
    {
        if(Enemies < 7)
        {
        Vector3 RandomPos = UnityEngine.Random.insideUnitCircle * SpawnRadius;
        Vector3 SpawnPos = transform.position + RandomPos ;
      GameObject enemy =  Instantiate(ItemPrefab, SpawnPos, Quaternion.identity);
        enemy.GetComponent<EnemyMovement>().SetSpawner(this);
          Enemies++;
        }
    }

    public void EnemyDied()
    {
        EnemiesDead++;
        Debug.Log("EnemiesDead" + EnemiesDead);
        if(EnemiesDead == 7)
        {
            Lever.SetActive(true);
        }
    }
   
   void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.CompareTag("Player"))
        {
            playerInrange = true;
        }
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(this.transform.position, SpawnRadius);
    }

}
