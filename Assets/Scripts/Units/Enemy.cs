using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class Enemy : Unit
{
    // public Rigidbody2D rigidbodyBird;
    // public Animator ani;
    // // public float Force = 200f;
    // public float speed = 30f;
    // public float fireRate = 5f;
    // // Start is called before the first frame update
    // private bool death = false;
    public float lifetime = 4f;

    // public delegate void DeathNotify();
    //public event DeathNotify OnDeath;
    // private Vector3 initPos;
    public ENEMY_TYPE enemyType;

    // public UnityAction<int> OnScore;

    // public GameObject bulletTemplate;
    
    public float minRange;
    public float maxRange;
    float initY = 0;
    public float swingFrequency = 2f; 
    public float swingAmplitude = 1.5f;

    // void Start()
    // {
    //     // // this.ani = GetComponent<Animator>();
    //     // this.Fly();
    //     // Destroy(this.gameObject, lifetime);
    //     // initY = Random.Range(minRange, maxRange); // Example range for random Y position
    //     // this.transform.localPosition = new Vector3(0, initY, 0);
    // }
    public override void onStart()
    {
        // this.ani = GetComponent<Animator>();
        this.Fly();
        Destroy(this.gameObject, lifetime);
        initY = Random.Range(minRange, maxRange); // Example range for random Y position
        this.transform.localPosition = new Vector3(0, initY, 0);
    }
    // public void Init()
    // {
    //     this.transform.position = initPos;
    //     this.Fly();
    //     this.death = false;
    // }

    //float fireTimer = 0;
    // Update is called once per frame
    // public void Update()
    // {
    //     // if (death)
    //     // {
    //     //     return;
    //     // }
    //     // if (Input.GetMouseButtonDown(0))
    //     // {
    //     //     rigidbodyBird.velocity = Vector2.zero;
    //     //     rigidbodyBird.AddForce(new Vector2(0, Force),ForceMode2D.Force);
    //     // }

    // }
    public override void onUpdate()
    {
        float y = 0;
        if(enemyType == ENEMY_TYPE.SWING_ENEMY)
        {
            y = Mathf.Sin(Time.timeSinceLevelLoad * swingFrequency) * swingAmplitude;
        }
        this.transform.position = new Vector3(this.transform.position.x-1* speed * Time.deltaTime, y+initY, 0) ;
        
        this.Fire();
    }

    // public void Fire()
    // {
    //     if(fireTimer > 1f / fireRate)
    //     {
    //         GameObject go = Instantiate(bulletTemplate);
    //         go.transform.position = this.transform.position;
    //         go.GetComponent<Element>().direction = -1;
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
    // public override void Die()
    // {
    //     this.death = true;
    //     this.ani.SetTrigger("Die");
    //     if(this.OnDeath != null)
    //     {
    //         this.OnDeath();
    //     }
    //     Destroy(this.gameObject,0.2f);
    // }

    void OnTriggerEnter2D(Collider2D other) {
        // Debug.Log("OnTriggerEnter2D:" + other.gameObject.name + " " + gameObject.name + " " + Time.time);
        // if (other.gameObject.name == "ScoreArea")
        // {

        // }
        //else this.Die();
        Element bullet = other.gameObject.GetComponent<Element>();
        if (bullet != null)
        {
            Debug.Log("ENEMY:OnTriggerEnter2D:bullet:" + other.gameObject.name + " " + gameObject.name + " " + Time.time);
            if (bullet.side == SIDE.PLAYER)
            {
                OnHitByPlayerBullet(bullet);
            }
        }

    }

    protected virtual void OnHitByPlayerBullet(Element bullet)
    {
        this.Die();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Debug.Log("OnTriggerExit2D:" + other.gameObject.name + " " + gameObject.name + " " + Time.time);
        if (other.gameObject.name == "ScoreArea")
        {
            if (this.OnScore != null)
            {
                this.OnScore(1);
            }
        }
    }
}
