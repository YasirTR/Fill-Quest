using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Efect : MonoBehaviour
{
    public GameObject tups;
    public float speed;
    public int renk;
    void Start()
    {
        //StartCoroutine(damlamove());
    }

    // Update is called once per frame
    void Update()
    {
      
    }
    private void FixedUpdate()
    {
        transform.position = Vector2.MoveTowards(transform.position, tups.transform.position, speed * Time.fixedDeltaTime);
    }
  
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("tubs"))
        {
            gameObject.SetActive(false);
        }
    }
}
