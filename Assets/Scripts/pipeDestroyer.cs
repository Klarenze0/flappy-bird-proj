using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pipeDestroyer : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Pipe"))
        {
            Destroy(collision.gameObject);
            Debug.Log("touched the border");
        }
    }
}
