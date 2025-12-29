using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{


    public GameObject  [] animalsPrefabs;

    public int index; 

    public float spawnRangeX = 10;


    void spawnAnimals()
    {

        index = Random.Range(0, animalsPrefabs.Length);
        spawnRangeX = Random.Range(-7, 7);

        
            Instantiate(animalsPrefabs[index], new Vector3(spawnRangeX, 0, animalsPrefabs[index].transform.position.z), animalsPrefabs[index].transform.rotation);
        
    }
    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("spawnAnimals", 2, 1.5f);
    }

    // Update is called once per frame
    void Update()
    {  

          


        
    }

   



}
