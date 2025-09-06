using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class bullet : NetworkBehaviour
{
    public Vector3 direction;
    public float speed = 0.5f;

    void Update()
    {
        transform.position += (direction * speed);
    }

    void OnCollisionEnter(Collision col)
    {
        if (isServer)
        {
            if (col.gameObject.tag == "Player")
            {
                col.gameObject.GetComponent<PlayerMovement>().vida--;
            }
        }
        CmdDestroyBullet(gameObject);
    }

    [Command]
    void CmdDestroyBullet(GameObject obj)
    {
        Debug.Log("destruido");
        NetworkServer.Destroy(obj);
    }
}
