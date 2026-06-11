using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class Player : Unit
{
    public float invincibleTime = 3f;
    private float timer =0 ;
    
    // public Rigidbody2D rigidbodyBird;
    // public Animator ani;
    // // public float Force = 200f;
    // public float speed = 20f;
    // public float fireRate = 5f;
    // // Start is called before the first frame update
    // private bool death = false;

    // public delegate void DeathNotify();
    //public event DeathNotify OnDeath;
    // private Vector3 initPos;

    // public UnityAction<int> OnScore;

    // public GameObject bulletTemplate;

    // public float HP = 10f;


    // void Start()
    // {
    //     // this.ani = GetComponent<Animator>();
    //     //this.Idle();
    // }

    public override void onStart()
    {
        
    }
    // public void Init()
    // {
    //     this.transform.position = initPos;
    //     this.Idle();
    //     this.death = false;
    //     this.HP = 10f;
    // }

    // float fireTimer = 0;


    // Update is called once per frame
    public override void onUpdate()
    {
        if(this.death)
        {
            return;
        }
        timer +=Time.deltaTime;
        // if (death)
        // {
        //     return;
        // }
        // if (Input.GetMouseButtonDown(0))
        // {
        //     rigidbodyBird.velocity = Vector2.zero;
        //     rigidbodyBird.AddForce(new Vector2(0, Force),ForceMode2D.Force);
        // }

        // fireTimer += Time.deltaTime;
        Vector2 pos = this.transform.position;

#if UNITY_EDITOR
        // 编辑器中始终用键盘
        pos.x += Input.GetAxis("Horizontal") * speed * Time.deltaTime;
        pos.y += Input.GetAxis("Vertical") * speed * Time.deltaTime;

        if (Input.GetButton("Fire1"))
        {
            this.Fire();
        }
#elif UNITY_ANDROID || UNITY_IOS
        // 手机端：使用虚拟摇杆
        if (MobileJoystick.Instance != null)
        {
            Vector2 joystickDir = MobileJoystick.Instance.Direction;
            pos.x += joystickDir.x * speed * Time.deltaTime;
            pos.y += joystickDir.y * speed * Time.deltaTime;
        }

        if (MobileFireButton.Instance != null && MobileFireButton.Instance.IsPressed)
        {
            this.Fire();
        }
#else
        // PC端：使用键盘
        pos.x += Input.GetAxis("Horizontal") * speed * Time.deltaTime;
        pos.y += Input.GetAxis("Vertical") * speed * Time.deltaTime;

        if (Input.GetButton("Fire1"))
        {
            this.Fire();
        }
#endif

        // 限制小鸟不能移动出屏幕
        Vector3 screenMin = Camera.main.ScreenToWorldPoint(new Vector3(0, 0, 0));
        Vector3 screenMax = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));
        float padding = 0.5f;
        pos.x = Mathf.Clamp(pos.x, screenMin.x + padding, screenMax.x - padding);
        pos.y = Mathf.Clamp(pos.y, screenMin.y + padding, screenMax.y - padding);

        this.transform.position = pos;

    }
    public void ReBirth()
    {
        StartCoroutine(ReBirthCoroutine());
    }
    IEnumerator ReBirthCoroutine()
    {
        yield return new WaitForSeconds(2f);
        timer = 0;
        this.Init();
        this.Fly();
    }

    public bool IsInvincible
    {
        get {return timer < invincibleTime;}
    }

    // public void Fire()
    // {
    //     if(fireTimer > 1f / fireRate)
    //     {
    //         GameObject go = Instantiate(bulletTemplate);
    //         go.transform.position = this.transform.position;
    //         fireTimer = 0;
    //     }
    // }

    // public void Idle()
    // {
    //     this.rigidbodyBird.simulated = false;
    //     this.ani.SetTrigger("Idle");
    // }

    // public void Fly()
    // {
    //     this.rigidbodyBird.simulated = true;
    //     this.ani.SetTrigger("Fly");
    // }

    // public void Die()
    // {
    //     this.death = true;
    //     if(this.OnDeath != null)
    //     {
    //         this.OnDeath();
    //     }
    // }

    void OnTriggerEnter2D(Collider2D other) {
        if(this.death)
        {
            return;
        }
        if(this.IsInvincible)
        {
            return;
        }
        Debug.Log("PLAYER:OnTriggerEnter2D:" + other.gameObject.name + " " + gameObject.name + " " + Time.time);
        // if (other.gameObject.name == "ScoreArea")
        // {
            
        // }
        //else this.Die(); 

        Item item = other.GetComponent<Item>();
        if (item != null)
        {
            item.Use(this);
        }



        Element bullet = other.gameObject.GetComponent<Element>();
        Enemy enemy = other.gameObject.GetComponent<Enemy>();
        if (bullet == null && enemy == null)
        {
            return;
        }
        if (bullet != null && enemy == null)
        {
            Debug.Log("PLAYER:OnTriggerEnter2D:bullet:" + other.gameObject.name + " " + gameObject.name + " " + Time.time);
            if (bullet.side == SIDE.ENEMY)
            {
                Debug.Log(this.HP);
                this.HP -= bullet.power;
                if (this.HP <= 0)
                {
                    this.Die();
                }
            }
        }
        if (bullet == null && enemy != null)
        {
            Debug.Log("PLAYER:OnTriggerEnter2D:enemy:" + other.gameObject.name + " " + gameObject.name + " " + Time.time);
            this.HP = 0;
            this.Die();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(this.death)
        {
            return;
        }
        if(this.IsInvincible)
        {
            return;
        }
        Debug.Log("PLAYER:OnTriggerExit2D:" + other.gameObject.name + " " + gameObject.name + " " + Time.time);
        if (other.gameObject.name == "ScoreArea")
        {
            if (this.OnScore != null)
            {
                this.OnScore(1);
            }
        }
    }
}
