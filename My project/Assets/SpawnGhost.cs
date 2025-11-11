using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnGhost : MonoBehaviour
{
    public Transform enemy;
    public Transform spawnPiont;
    void RespawnEnrmy(){
        Instantiate(enemy , spawnPiont.transform.position,spawnPiont.transform.rotation);
    }

    void Start()
    {
        
    }
void OnTriggerEnter2D (Collider2D other){
        if (other.tag=="Player")
        RespawnEnrmy();
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
