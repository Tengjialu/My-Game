using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Enemy1 : EnemyBase
{
    public Transform targetPlayer;//目标玩家
    public NavMeshAgent _nav;//导航代理
    public BoxCollider _attackTriggerBox;//攻击触发器
    public float attackRange = 2f;
    public float attackCooldown = 1.5f;
    private bool hasDamagedThisAttack = false; 



    private void  Awake() 
    {
      _nav = GetComponent<UnityEngine.AI.NavMeshAgent>();
      _anim = GetComponent<Animator>();
    }
    // Start is called before the first frame update
    void Start()
    {
       //targetPlayer = Player.Instance.transform;
       attackPower = 20f;//攻击力20
       _attackTriggerBox = transform.Find
       ("DamageCaster").GetComponent<BoxCollider>();
       // 自动查找玩家物体
       GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
       if (playerObj != null)
      {
        targetPlayer = playerObj.transform;
      }
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead)
        {
            return;
        }
        //如果速度大于0
        if(_nav.speed > 0)
        {
            isMoving = true;
        }
        else
        {
            isMoving = false;
        }
        //计算攻击间隔
        if (isAttacking)
        {
          attackTimer -= Time.deltaTime;

          //经过2.3秒，一次攻击完成
          if(attackTimer <= (attackInterval-attackConsumerTime))
            {
             isAttacking = false;
             //此时attackTimer = 2.7秒   
            }  
        }

        //攻击后的冷却 冷却2.7秒
        if (!canAttack && !isAttacking)
        {
          attackTimer -= Time.deltaTime;
          //5秒全部结束
          if(attackTimer <= 0)
            {
                attackTimer = 0;
                canAttack = true;
            }  
        }
       CalculateEnemyMovement(); 
    }
    //计算敌人移动
    private void CalculateEnemyMovement()
    {
        //如果正在攻击中，确定攻击位置
        if (isAttacking)
        {
            return;
        }
        //求出玩家和敌人的距离
        float distance = Vector3.Distance(
            targetPlayer.position,transform.position);

        //求出敌人到玩家的向量
            Vector3 direction = targetPlayer.position - transform.position;
        //让敌人看向向量    
            Quaternion TargetRotation = Quaternion.LookRotation(direction);

        //平滑转身
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                TargetRotation,
                Time.deltaTime * rotationSpeed
            );

        //距离小于2 进入攻击范围
        if (distance < 2)
        { 
            _nav.SetDestination(targetPlayer.position);//设置目标
            _nav.speed = 0f;//设置速度为0
            _anim.SetFloat("speed",_nav.speed);

            //判断是否可以攻击
            if (canAttack)
            {
                Attack();
            }
        }
        //超出视觉范围 追逐玩家
            else
        {
            _nav.speed = 2f;//设置速度
            _nav.SetDestination(targetPlayer.position);//设置目标
            _anim.SetFloat("speed",_nav.speed);//设置速度

        }
    }
    //发动一次攻击
     private void Attack()
    {
      _anim.SetTrigger("Attack");//攻击事件
      canAttack = false;//不能攻击
      isAttacking = true;//正在攻击中  
      attackTimer = attackInterval;//开始计时 

      // 直接检测距离并扣血
    if (targetPlayer != null)
    {
        float distance = Vector3.Distance(transform.position, targetPlayer.position);
        if (distance < 2f)  // 攻击范围
        {
            Move playerMove = targetPlayer.GetComponent<Move>();
            if (playerMove != null)
            {
                playerMove.Hurt(attackPower);
                Debug.Log($"攻击命中，伤害：{attackPower}");
            }
        }
        else
        {
            Debug.Log("距离太远，未命中");
        }
    }
}

    //打开攻击检测触发器
    public void OpenAttackTrigger_A()
    {
        _attackTriggerBox.enabled = true;
        hasDamagedThisAttack = false;
        Debug.Log("打开碰撞器");
    }
    public void CloseAttackTrigger_B()
    {
        _attackTriggerBox.enabled = false;
        Debug.Log("关闭碰撞器");
    }

     private void OnTriggerEnter(Collider other) 
     {
        //如果检测到玩家
        if(!hasDamagedThisAttack && other.CompareTag("Player"))
        {
            //玩家受伤
            hasDamagedThisAttack = true;
            Debug.Log($"攻击力={attackPower}");
            Move.Instance.Hurt(attackPower); 
           
        }
     }
}
          