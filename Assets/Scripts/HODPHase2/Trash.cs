using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trash : MonoBehaviour
{

    [SerializeField] float damage;

    Rigidbody2D rb2D;
    BoxCollider2D box;
    //Flag to tell tht trash has already damaged the player
    bool firedamage = false, fell = false;

    GameObject obj;

    List<Collider2D> cols;
    Vector2 po;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        po = new Vector2(0,0);
        box = GetComponent<BoxCollider2D>();
        obj = GameObject.FindWithTag("Ground");
        cols = new();
        //Destroy(gameObject, 300);
    }


     void OnCollisionEnter2D(Collision2D collision)
     {
        if(firedamage) return;
          if(collision.gameObject.tag == "Player")
        {
            float v = rb2D.linearVelocityY;
            collision.gameObject.GetComponent<HealthScript>().DealDamage(((v < 0)?  v : 0) * rb2D.mass * -1);
            firedamage = true;
        }
     }

     IEnumerator Pee()
    {
        Debug.Log("Touched");
        yield return new WaitForSecondsRealtime(0.5f);
        Destroy(gameObject);
    }
     // Update is called once per frame
     void Update()
    {
        if(fell) return;
        if(transform.position.y < obj.transform.position.y)
        {
            StopAllCoroutines();
            StartCoroutine(Die());
        }
        rb2D.GetContacts(cols);
        foreach(var collidr in cols)
        {
            if(collidr.gameObject.name  == "Conveyor")
            {
                rb2D.linearVelocityX = -10;
                Debug.Log("Trah is on conveyor");
                return;
            }
        }
    }

    IEnumerator Die()
    {
        fell = true;
        yield return new WaitForSecondsRealtime(5f);
        Destroy(gameObject);
    }
}
