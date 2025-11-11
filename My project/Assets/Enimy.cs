using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enimy : MonoBehaviour
{
    public float maxSpeed = 2;
    public int damage = 1;
    public SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent <SpriteRenderer>();
    }
    public void Flip(){
        sr.flipX = !sr.flipX;
    }
    void OnTriggerEnter2D (Collider2D other ){
        if (other.tag == "Player"){
            FindObjectOfType <PlayerState>().TakeDamage(damage);
            Flip();
        }
        else if (other.tag == "Wall"){
            Flip();
        }
    }
    void Update()
    {
        
    }

    void FixedUpdate(){

        if(sr.flipX ==true){
            this.GetComponent<Rigidbody2D>().velocity= new Vector2(-maxSpeed, GetComponent<Rigidbody2D>().velocity.y); 
        }

else { this.GetComponent<Rigidbody2D>().velocity= new Vector2(maxSpeed, GetComponent<Rigidbody2D>().velocity.y); }

        }
    }

