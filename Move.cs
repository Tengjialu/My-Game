using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move : MonoBehaviour
{
    public Animator _anim;//动画器
    public CharacterController _cc;
    public static Move Instance;
    public float speed = 6f;
    public float horizontalInput; //水平方向输入
    public float verticalInput; //垂直方向输入
    public Vector3 inputDirection; //输入方向
    public float rotateSpeed = 10f;  // 转向速度（数值越大转向越快）
    
    //移动
    public bool isMoving = false; //是否移动

    //翻滚
    public bool canRoll = true; //是否可以翻滚
    public bool isRolling = false; //是否正在翻滚
    public float rollingTimer = 0; //翻滚定时器
    public float rollingTime = 0.4f; //一次翻滚动画的持续时间
    public float rollCollingTimer = 0; //冷却时间定时器
    public float rollCollingTime = 1f; //冷却时间
    
    //受伤
    public bool isHurting = false;//正在受伤中
    public float dontHurtTimer = 0;//不受伤定时器
    public float dontHurtTime = 1;//不受伤时间
    public float Hp = 100f;//当前生命值
    public float maxHp = 100f;//最大生命值
    //攻击
    public float attackPower = 30;
    public BoxCollider _attackTriggerBox;//攻击触发器
    public GameObject Bullet;  // 拖入子弹预制体
    public Transform FirePoint;      // 拖入一个空物体（位于玩家模型前方，作为子弹出生点）
    public float bulletAttackPower = 20f; // 子弹伤害

    //死亡
    public bool isDead = false;//是否死亡 

    private CharacterController controller;
    private Vector3 velocity;
    public Quaternion targetRotation;
   
    private void Awake()
    {
        Instance = this;
        
    }
    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>(); 
        _anim = GetComponent<Animator>(); 

    }

    // Update is called once per frame
    void Update()
    { 
    // 获取输入
       float h = Input.GetAxis("Horizontal");
       float v = Input.GetAxis("Vertical");
       Vector3 move = new Vector3(h,0,v).normalized;
       Vector3 horizontalMove = move * speed;

       //重力
        if (!controller.isGrounded)
        {
        velocity.y += Physics.gravity.y * Time.deltaTime;
  
        }
        else
        {
        if(velocity.y<0)
        velocity.y = -10f; // 保持贴地
        }

       //应用移动
        Vector3 finalMove = move * speed + velocity;
        controller.Move(finalMove * Time.deltaTime);

       bool isMoving = move.magnitude >0.01f;

      
        

        //方向转45度, 跟游戏方向保持一致
       // inputDirection = Quaternion.Euler(0, -45f, 0) * inputDirection;
        _anim.SetBool("isMoving", isMoving);
        
        //角色转向
       if(move.magnitude >0.1f)
       {
           Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation,targetRotation,Time.deltaTime *rotateSpeed);
       }

       if(_anim == null)
        {
            Debug.LogError("Animator 组件未找到！");
            return;
        }

        //按下空格, 开始翻滚
        if (Input.GetKeyDown(KeyCode.Space) && canRoll)
        {
            canRoll = false; //禁止再翻滚
            isRolling = true; //标记开始翻滚中
            _anim.SetTrigger("Roll"); //动画器触发事件
        }
        
        
        //判断正在翻滚时间
        if (isRolling)
        {
            rollingTimer += Time.deltaTime;
            if (rollingTimer >= rollingTime) //到达0.4秒 翻滚完成
            {
                isRolling = false; //结束翻滚
                rollingTimer = 0; 
            }
        }
        
        //判断冷却时间
        if (!canRoll)
        {
            rollCollingTimer += Time.deltaTime;
            if (rollCollingTimer >= rollCollingTime) //冷却定时器大于1秒
            {
                rollCollingTimer = 0; //定时器重置
                canRoll = true; //可以正常翻滚
            }  
        }
        // 射击
     if (Input.GetMouseButtonDown(0)) // 0 代表鼠标左键
     {
    Shoot();
     }
     
        
    }
    private void FixedUpdate()
    {
         if (isRolling)
        {
            velocity = transform.forward * speed * 2.5f; 

            return;
        }


        //死亡
        if (isDead)
        {
            velocity = Vector3.zero;
            return;
        }
       
     }

     private void Shoot()
    {
        Debug.Log($"Bullet 是否为 null：{Bullet == null}");
    // 生成子弹
    GameObject bullet = Instantiate(Bullet, FirePoint.position, FirePoint.rotation);
    // 获取子弹脚本并初始化方向（玩家正前方）和伤害
    Bullet bulletScript = bullet.GetComponent<Bullet>();
    if (bulletScript != null)
    {
        // 方向 = 玩家的前方向（世界空间）
        Vector3 shootDir = transform.forward;
        bulletScript.Init(shootDir, bulletAttackPower);
    }
    }
      public void Hurt(float damage)
    {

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
       _anim.SetTrigger("Dead");
    }
}
