using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrystalTrigger : MonoBehaviour
{
    private Animator animator;


    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponentInChildren<Animator>();
    }


    void OnTriggerEnter(Collider c)
    {
        if (c.CompareTag("Player"))
        {
            animator.SetBool("isPlayerClose", true);
            Debug.Log("Hellow ~!~");
        } 
    }

    void OnTriggerExit(Collider c)
    {
        if (c.CompareTag("Player"))
        {
            animator.SetBool("isPlayerClose", false);
            Debug.Log("You're leaving~~~ ~!~");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
