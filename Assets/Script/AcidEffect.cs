using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AcidEffect : MonoBehaviour
{
    private void Start()
    {
        Destroy(gameObject,5);
    }
    private void Update()
    {
        transform.Translate(Vector2.right* 3 * Time.deltaTime);

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player") 
        {
            Destroy(gameObject);
        }

    }
}
