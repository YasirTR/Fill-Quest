using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticalSystemScript : MonoBehaviour
{
    
    public GameObject obj;
    public int length;
    public float againTime;
    private Queue<GameObject> Pool = new Queue<GameObject>();
    void Start()
    {
        for (int i = 0; i < length; i++)
        {
            GameObject a = Instantiate(obj);
            Pool.Enqueue(a);
            a.SetActive(false);
        }                          
    }

    public GameObject getPool(Color col)
    {
        if (Pool.Count>0)
        {
            GameObject b = Pool.Dequeue();
            var main = b.GetComponent<ParticleSystem>().main;
            main.startColor = col;          
            StartCoroutine(ReturnAfter(b));
            b.SetActive(true);
            return b;
        }
        else
        {
            GameObject a = Instantiate(obj);
            StartCoroutine(ReturnAfter(a));
            var main = a.GetComponent<ParticleSystem>().main;
            main.startColor = col;        
            return a;

            
        }
    }


    System.Collections.IEnumerator ReturnAfter(GameObject obj)
    {
        yield return new WaitForSeconds(againTime);

        ReturnToPool(obj);
    }

    public GameObject getPool2(Color col)
    {
        if (Pool.Count > 0)
        {
            GameObject b = Pool.Dequeue();
            var main = b.GetComponent<ParticleSystem>().main;
            main.startColor = col;
            StartCoroutine(ReturnAfter2(b));
            b.SetActive(true);
            b.transform.localScale = Vector3.one * 0.15f;
            return b;
        }
        else
        {
            GameObject a = Instantiate(obj);
            a.transform.localScale = Vector3.one * 0.15f;
            StartCoroutine(ReturnAfter2(a));
            var main = a.GetComponent<ParticleSystem>().main;
            main.startColor = col;
            return a;


        }
    }
    System.Collections.IEnumerator ReturnAfter2(GameObject obj)
    {
        yield return new WaitForSeconds(againTime);
        obj.transform.localScale= Vector3.one*0.095f;
        ReturnToPool(obj);
    }
    public void ReturnToPool(GameObject obj)
    {
        obj.SetActive(false);
        Pool.Enqueue(obj);
    }
   
}
