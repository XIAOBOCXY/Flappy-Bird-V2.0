using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class Unit : MonoBehaviour
{
    public int life = 3;
    private int initialLife;
    public SIDE side;
    public Rigidbody2D rigidbodyBird;
    public Animator ani;
    // public float Force = 200f;
    public float speed = 30f;
    public float fireRate = 5f;
    // Start is called before the first frame update
    protected bool death = false;
    // Start is called before the first frame update

    public delegate void DeathNotify(Unit sender);
    public event DeathNotify OnDeath;
    protected Vector3 initPos;
    public UnityAction<int> OnScore;
    public GameObject bulletTemplate;
    public Transform firePoint;
    public float HP = 10f;  
    public float maxHP = 10f;
    public bool isFlying = false;
    public float Attack;

    void Start()
    {
        //this.ani = this.GetComponent<Animator>();
        this.Idle();
        initPos = this.transform.position;
        this.initialLife = this.life;
        this.Init();
        onStart();
    }

    public virtual void onStart()
    {

    }

    public void Init()
    {
        this.transform.position = initPos;
        this.Idle();
        this.death = false;
        this.HP =  this.maxHP;
    }

    public void ResetLife()
    {
        this.life = this.initialLife;
    }

     float fireTimer = 0;
    // Update is called once per frame
    public void Update()
    {
        if (death)
        {
            return;
        }
        if (!isFlying)
        {
            return;
        }
        fireTimer += Time.deltaTime; 
        onUpdate();
    }

    public virtual void onUpdate()
    {
           
    }

    public void Fire()
    {
        if(fireTimer > 1f / fireRate)
        {
            GameObject go = Instantiate(bulletTemplate);
            //go.transform.position = this.transform.position;
            go.transform.position = firePoint.transform.position;
            //go.GetComponent<Element>().direction = this.side == SIDE.PLAYER ? 1 : -1;
            go.GetComponent<Element>().direction = this.side == SIDE.PLAYER ? Vector3.right : Vector3.left;
            //go.GetComponent<Element>().direction = -1;
            fireTimer = 0;
        }
    }

    public void Idle()
    {
        this.rigidbodyBird.simulated = false;
        this.ani.SetTrigger("Idle");
        this.isFlying = false;
    }

    public void Fly()
    {
        this.rigidbodyBird.simulated = true;
        this.ani.SetTrigger("Fly");
        this.isFlying = true;
    }

    public virtual void Die()
    {
        if (this.death)
        {
            return;
        }
        this.life--;
        this.HP = 0;
        this.death = true; 
        this.ani.SetTrigger("Die");
        if(this.OnDeath != null)
        {
            this.OnDeath(this);
        }
        if (this.side != SIDE.PLAYER)
        {
            if (this.OnScore != null)
            {
                this.OnScore(1);
            }
        }
        //this.ani.SetTrigger("Die");
        //Destroy(this.gameObject,0.2f);
    }
    public void Damage(float power)
    {
        this.HP -= power;
        if (this.HP <= 0)
        {
            this.Die();
        }
    }
    public void AddHp(int hp)
    {
        this.HP  += hp;
        if(this.HP > maxHP)
        {
            this.HP = maxHP;
        }
    }
}
