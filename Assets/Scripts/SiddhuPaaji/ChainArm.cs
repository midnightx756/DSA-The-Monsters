using System.Collections;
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

    GameObject player;
    HandGrab handGrab;
    PolygonCollider2D yankCollider;
    int[] dirr = {-1,1};
    Vector3 util1;
    Transform shootPoint;

    ContactFilter2D filterc;
     void Awake()
     {
          shootPoint = transform.GetChild(0);
          yankCollider = GetComponent<PolygonCollider2D>();
          util1 = new();
          filterc = new ContactFilter2D();
          filterc.SetLayerMask(LayerMask.GetMask("Ground"));
     }

     public void Yank()
    {
        player = GameObject.FindWithTag("Player");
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
            yield return null;
        }

        int dir = dirr[Random.Range(0, 2)];
        for(int i = 1; i<= yankTimes; i++)
        {
            while (yankCollider.OverlapCollider(filterc))
            {
                util1.z += angularVelocity*dir;
                transform.eulerAngles = util1;
                yield return new WaitForEndOfFrame ();
            }
            player.GetComponent<HealthScript>().DealDamage(yankdmg);
            yield return new WaitForSecondsRealtime(yankWait);
            dir*=-1;
        }

        yield return new WaitForEndOfFrame();
        handGrab.Release();
        Destroy(hand);
    }
}
