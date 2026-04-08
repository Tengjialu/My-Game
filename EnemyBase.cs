using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//敌人父类
public enum EnemyCategory
{
    Fast,
    Slow
}
public class EnemyBase : MonoBehaviour
{
    public EnemyCategory category;
    public Animator _anim;//动画器
     //攻击相关
    public float attackTimer = 0;//攻击计时器
    public float attackInterval = 5f;//两次攻击间隔
    public float attackConsumerTime = 2.3f;//单次攻击耗时
    public bool isAttacking = false;//是否正在攻击
    public bool canAttack = true;//是否能够攻击
    public float attackPower;//攻击力

    //移动相关
    public float rotationSpeed = 3f;//转身速度
    public bool isMoving = false;//是否正在移动
    public float Hp = 100f;//敌人血量
    public float maxHp = 100f;//最大血量
    public bool isDead = false;//是否死亡

     //受伤函数 由敌人攻击调用
    public void Hurt(float damage)
    {
        if (isDead)
        {
            return;
        }

        Hp = Mathf.Max(0,Hp - damage);//剩余血量
        _anim.SetTrigger("Hurt");

        //判断死亡
        if (Hp <= 0)
        {
           Dead(); 
        }
    }
    
    //死亡
    public void Dead()
    {
        isDead = true;
        _anim.SetBool("isDead",isDead);
        float deathAnimLength = GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).length;
        Invoke(nameof(DisableColliderAndSnapToGround), deathAnimLength);

        
        //记录死亡
        Spawner.Instance.remainEnemies -= 1;

        //杀死敌人获得50金币
      // Player.Instance.AddCoin(50);
    }
    private void DisableColliderAndSnapToGround()
      {
       GetComponent<Collider>().enabled = false;
       RaycastHit hit;
       if (Physics.Raycast(transform.position, Vector3.down, out hit, 2f))
      {
        transform.position = new Vector3(transform.position.x, hit.point.y, transform.position.z);
      }
    }
}
