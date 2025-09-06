using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class PlayerMovement : NetworkBehaviour
{
    public GameObject bullet;
    private Animator anim;
    [SyncVar(hook="mudarVidaUI")] public float vida = 100;

    void Start()
    {

        anim = GetComponent<Animator>();
        if (isLocalPlayer == false)
        {

            transform.Find("Main Camera").gameObject.active = false;
        }
    }

    void mudarVidaUI(float vida)
    {

        transform.Find("Canvas").transform.Find("Image").GetComponent<RectTransform>().sizeDelta = new Vector2(vida,10);
    }

    void Update()
    {
        if (isLocalPlayer) {
            //float horizontal = Input.GetAxis("Horizontal");
            //float vertical = Input.GetAxis("Vertical");

            if (Input.GetKey("up") || Input.GetKey("w"))
            {
                anim.Play("walking");
                transform.position += transform.forward * 0.3f;
            }
            else if (Input.GetKey("down") || Input.GetKey("s"))
            {
                anim.Play("walking");
                transform.position -= transform.forward * 0.3f;
            }
            else
            {
                anim.Play("assault_combat_idle");
            }

            if (Input.GetKey("left") || Input.GetKey("a"))
            {
                transform.Rotate(0, -1, 0);
            }else if (Input.GetKey("right") || Input.GetKey("d"))
            {
                transform.Rotate(0, 1, 0);
            }

            if (Input.GetKeyUp("space"))
            {
                CmdShoot();
            }

        }
    }

    [Command]
    void CmdShoot()
    {
        GameObject bulletObj = Instantiate(bullet, transform.position + new Vector3(0,1f,0) + (transform.forward*2f), Quaternion.identity);
        bulletObj.GetComponent<bullet>().direction = transform.forward;
        NetworkServer.Spawn(bulletObj);
    }
}
