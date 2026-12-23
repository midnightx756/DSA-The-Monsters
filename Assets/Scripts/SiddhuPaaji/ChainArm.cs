using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.WindowsMR.Input;

public class ChainArm : MonoBehaviour
{
    [SerializeField] GameObject hand;
    [SerializeField] float handgrabSpeed;

    [SerializeField] float angularVelocity;
    [SerializeField] float yankdmg;
    [SerializeField] int yankTimes;
    [SerializeField] float yankWait;

    [SerializeField] AudioClip SmashHit;
    [SerializeField] [Range(0f, 1f)] float smashvol;

    GameObject player;
    HandGrab handGrab;
    CapsuleCollider2D yankCollider;
    Vector3 util1;
    Transform shootPoint;

    List<Collider2D> col;
    ContactFilter2D filterc;
     void Awake()
     {
          player = GameObject.FindWithTag("Player");
          shootPoint = transform.GetChild(0);
          yankCollider = player.GetComponent<CapsuleCollider2D>();
          util1 = new();
          filterc = new ContactFilter2D();
          col = new();
          filterc.SetLayerMask(LayerMask.GetMask("Ground"));
     }

     public void Yank()
    {
        StartCoroutine(YankHim(player));
    }

    IEnumerator YankHim(GameObject player)
    {

        yield return new WaitForSecondsRealtime(5f);
          Vector3 rotFactor = new()
          {
               z = Mathf.Atan2(Mathf.Abs(player.transform.position.x - transform.position.x), transform.position.y - player.transform.position.y)
          };
          rotFactor.z *= Mathf.Rad2Deg * -Mathf.Sign(transform.localScale.x);
          transform.eulerAngles =rotFactor;
        float dist = Vector3.Distance(player.transform.position, transform.position);

        yield return new WaitForSecondsRealtime(2f);
        GameObject handinst = Instantiate(hand, shootPoint);
        handGrab = handinst.GetComponent<HandGrab>();
        handGrab.Init("Player");
        Rigidbody2D xx = handinst.GetComponent<Rigidbody2D>();
        xx.linearVelocityX = handgrabSpeed * Mathf.Sin(rotFactor.z * Mathf.Deg2Rad);
        Debug.Log("" + transform.eulerAngles.z + " "+Mathf.Sin(transform.eulerAngles.z * Mathf.Deg2Rad) + " And velocity " + xx.linearVelocityX);
        xx.linearVelocityY = -handgrabSpeed * Mathf.Cos(transform.eulerAngles.z* Mathf.Deg2Rad);

        yield return new WaitForSecondsRealtime(dist/handgrabSpeed);

        if (!handGrab.IsPlayerGrabbed())
        {
            Debug.Log("Player Wasn't touched");
            handGrab.Release();
            Destroy(handinst);
            transform.rotation = Quaternion.identity;
            yield break;

        }

        xx.linearVelocity = Vector2.zero;
        for(int i = 1; i<= yankTimes; i++)
        {
           yankCollider.GetContacts(col);
           if(HasItemInList("Ground"))
                yield return StartCoroutine(RotateArm("Roof", -1));
            else 
                yield return StartCoroutine(RotateArm("Ground", 1));
            player.GetComponent<HealthScript>().DealDamage(yankdmg);
            yield return new WaitForSecondsRealtime(yankWait);
            AudioSource.PlayClipAtPoint(SmashHit, Camera.main.transform.position, smashvol);
        }

        transform.rotation = Quaternion.identity;
        yield return new WaitForEndOfFrame();
        handGrab.Release();
        Destroy(handinst);
    }

    IEnumerator RotateArm(string colliderObjectName, int dir)
    {
        while (!HasItemInList(colliderObjectName))
        {
            col.Clear();
            util1.z += dir;
            transform.eulerAngles = util1;
            yield return new WaitForSecondsRealtime(1f/angularVelocity);
            yankCollider.GetContacts(col);
        }
    }

    bool HasItemInList(string objectName)
    {
        foreach(var collider in col)
        {
            if(collider.gameObject.name == objectName)
                return true;
        }
        return false;
    }
}
