using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Missile : Element
{
    public bool running = false;
    public Transform target;
    public GameObject fxExpold;

    // Start is called before the first frame update
    // void Start()
    // {
        
    // }

    // // Update is called once per frame
    // void Update()
    // {
        
    // }
    public override void Onupdate()
    {
        if (!running)
        {
            return;
        }
        if (target != null)
        {
            Vector3 directionToTarget = (target.position - transform.position);
            if (directionToTarget.magnitude < 0.1f)
            {
                // Hit the target
                this.Explode();
            }
            this.transform.rotation = Quaternion.FromToRotation(Vector3.left, directionToTarget);
            this.transform.position += directionToTarget * speed * Time.deltaTime;
        }
    }

    public void Launch()
    {
        running = true;

    }
    public void Explode()
    {
        // Add explosion effects here
        Destroy(gameObject);
        GameObject explosion = Instantiate(fxExpold, transform.position, transform.rotation);
        // 调整特效的渲染层级
        ParticleSystemRenderer renderer = explosion.GetComponent<ParticleSystemRenderer>();
        if (renderer != null)
        {
            renderer.sortingLayerName = "Foreground";  // 设置到前景层
            renderer.sortingOrder = 100;               // 数字越大越靠前
        }

        if (target != null)
        {
            // Apply damage to the target
            Player player = target.GetComponent<Player>();
            player.Damage(power);
        }
    }
}
