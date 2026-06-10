using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Element : MonoBehaviour
{
    public float speed;
    //public int direction = 1;
    public Vector3 direction = Vector3.right;   
    // Start is called before the first frame update

    public SIDE side;
    
    public float power = 1f; 
    public float lifetime = 3f;
    void Start()
    {
        Destroy(this.gameObject, lifetime);
    }

    // Update is called once per frame
    void Update()
    {
        Onupdate();
    }
    public virtual void Onupdate()
    {
        //this.transform.position += new Vector3(1, 0, 0) * Time.deltaTime * speed * direction;
        this.transform.position += direction * Time.deltaTime * speed;
        if (GameUTIL.Instance.InScreen(this.transform.position) == false)
        {
            Destroy(this.gameObject, 1f);
        }
        // if (Screen.safeArea.Contains(Camera.main.WorldToScreenPoint(this.transform.position)) == false)
        // {
        //     Destroy(this.gameObject, 1f);
        // }
    }
}
