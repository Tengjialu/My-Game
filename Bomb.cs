using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    public GameObject explosionPrefab;
    public float explosionRadius = 3f;
    // Start is called before the first frame update
    void Start()
    {
       
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bullet")) // 假设你的子弹有 "Bullet" 标签
        {
            Debug.Log($"触发炸弹的物体：{other.name}，标签：{other.tag}");
            Debug.Log("子弹击中炸弹");
            Explode(); // 临时：直接销毁炸弹
        }
    }
    private void Explode()
    {
     Debug.Log("炸弹爆炸！");  
     // 特效
     if(explosionPrefab !=null)
     {
     GameObject effect = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
     }

     // 伤害周围的敌人
     Collider[] hitColliders = Physics.OverlapSphere(transform.position, explosionRadius);
      foreach (Collider hit in hitColliders)
      {
        // 如果是慢怪（Enemy1）
        Enemy1 slow = hit.GetComponent<Enemy1>();
        if (slow != null)
        {
            slow.Hurt(slow.maxHp * 0.5f); // 半血
            Debug.Log("炸弹打掉了慢怪半血");
            continue;
        }

        // 如果是慢怪（Enemy2）
        Enemy2 fast = hit.GetComponent<Enemy2>();
        if (fast != null)
        {
            fast.Hurt(999); // 一击必杀
            Debug.Log("炸弹秒杀了快怪");
           
        }
      }
        Destroy(gameObject);
    }
}