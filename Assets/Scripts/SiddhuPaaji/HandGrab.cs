using UnityEngine;

public class HandGrab : MonoBehaviour
{
     /*private ChainArm owner;

     public void Init(ChainArm arm)
     {
         owner = arm;
     }

      void OnTriggerEnter2D(Collider2D collision)
      {
         if (collision.CompareTag("Player"))
         {
             Rigidbody2D rb = GetComponent<Rigidbody2D>();
             rb.linearVelocity = Vector2.zero;
             rb.bodyType = RigidbodyType2D.Kinematic;

             owner.OnGrab(collision.transform);
         }
         if(collision.CompareTag("Wall")){
             owner.Release(); 
         }
      }*/


    // This script is for grabbing and releasing the player;
    bool grab = true;
    bool playerGrabbed = false;
    PlayerMovement pm;
    Rigidbody2D rb2D;
    string targetTag;
    GameObject target;
     public void Init(string targetTag)
     {
          target = GameObject.FindGameObjectWithTag(targetTag);
          this.targetTag = targetTag;
     }

     void OnTriggerEnter2D(Collider2D collision)
     {
        if(!grab)return;
        if(collision.CompareTag(targetTag)){
            pm = collision.GetComponent<PlayerMovement>();
            pm.control = false;
            playerGrabbed = true;
            rb2D = collision.GetComponent<Rigidbody2D>();
            rb2D.bodyType = RigidbodyType2D.Kinematic;
          }
     }

     void Update()
     {
          if(playerGrabbed == true && target != null)
        {
            target.transform.position = transform.position;
        }
     }

     public bool IsPlayerGrabbed()
    {
        return playerGrabbed;

    }
     public void Release()
    {
        grab = false;
        if(pm != null)
        {
            pm.control = true;
            rb2D.bodyType = RigidbodyType2D.Dynamic;
        }
    }
}
