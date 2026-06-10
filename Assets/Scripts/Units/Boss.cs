using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Boss : Enemy
{
    public GameObject missleTemplate;
    //public Transform firePoint1;
    public Transform firePoint2;
    public Transform firePoint3;
    public Transform battery;
    public Unit target;
    public float fireTimer2;
    public float fireTimer3;
    public float UltCD = 10f;
    Missile missile = null;
    public override void onStart()
    {
        this.Fly();
        StartCoroutine(Enter());
        //StartCoroutine(FireMissiles());
        //StartCoroutine(FireGun());
    }
    IEnumerator Enter()
    {
        this.transform.position = new Vector3(15,0,0);
        yield return MoveTo(new Vector3(5, 0, 0));
        yield return Attack();
    }
    IEnumerator MoveTo(Vector3 targetPos)
    {
        while (true)
        {
            Vector3 dir = (targetPos - this.transform.position);
            if(dir.magnitude < 0.1f)
            {
                break;
            }
            this.transform.position += dir.normalized * Time.deltaTime * speed;
            yield return null;
        }
    }

    IEnumerator Attack()
    {
        while (true)
        {
            fireTimer2 += Time.deltaTime;
            Fire();
            FireGun();
            fireTimer3 += Time.deltaTime;
            if (fireTimer3 > UltCD)
            {
                fireTimer3 = 0;
                yield return UltaAttcak();

            }
            yield return null;
        }
    }
    IEnumerator UltaAttcak()
    {
        yield return MoveTo(new Vector3(5, 5, 0));
        yield return FireMissiles();
        yield return MoveTo(new Vector3(5, 0, 0));
    }


    IEnumerator FireMissiles()
    {
        yield return new WaitForSeconds(5f);
        ani.SetTrigger("Skill");
        Debug.Log("Boss is firing missiles!");
    }
    // IEnumerator FireGun()
    // {
    //     yield return new WaitForSeconds(5f);
    //     while (true)  // 添加无限循环
    //     {
    //         yield return new WaitForSeconds(1f);
    //         GameObject go1 = Instantiate(bulletTemplate, firePoint2.position, battery.rotation);
    //         Element bullet = go1.GetComponent<Element>();
    //         bullet.direction = (target.transform.position - firePoint2.position).normalized;
    //     }
    // }
    void FireGun()
    {
        if (target == null) return;
        if(fireTimer2 > 1f / fireRate)// 添加无限循环
        {
            GameObject go1 = Instantiate(bulletTemplate, firePoint2.position, battery.rotation);
            Element bullet = go1.GetComponent<Element>();
            bullet.direction = (target.transform.position - firePoint2.position).normalized;
            fireTimer2 = 0;
        }
    }



    public override void onUpdate()
    {
        if (target != null)
        {
            Vector3 directionToTarget = (target.transform.position - battery.transform.position).normalized;
            battery.transform.rotation = Quaternion.FromToRotation(Vector3.left, directionToTarget);
        }
    }

    // Start is called before the first frame update
    // void Start()
    // {
        
    // }
    // // Update is called once per frame
    // void Update()
    // {
        
    // }

    public void OnMissileLoad()
    {
        if (target == null) return;
        Debug.Log("Missiles loaded!");
        GameObject go = Instantiate(missleTemplate, firePoint3);
        missile = go.GetComponent<Missile>();
        missile.target = this.target.transform;
    }
    public void OnMissileLaunch()
    {
        if (missile == null)
        {
            return;
        }
        missile.transform.parent = null;
        missile.Launch();
        Debug.Log("Missiles launched!");
    }

    void OnTriggerEnter2D(Collider2D other) {
        // Debug.Log("OnTriggerEnter2D:" + other.gameObject.name + " " + gameObject.name + " " + Time.time);
        // if (other.gameObject.name == "ScoreArea")
        // {
            
        // }
        //else this.Die(); 
        Element bullet = other.gameObject.GetComponent<Element>();
        if(bullet == null)
        {
            return;
        }
        if(bullet.side == SIDE.PLAYER)
        {
            this.Damage(bullet.power);
        }

    }

}
