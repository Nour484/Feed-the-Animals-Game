using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{


       public float speed = 5f;
       public float inputH;



    public GameObject projectile;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

          inputH = Input.GetAxis("Horizontal");
           transform.Translate(Vector3.right *  speed * Time.deltaTime   * inputH);

         if (transform.position.x >  7) {


            transform.position = new Vector3(7, transform.position.y, transform.position.z); 
        }

         else  if (transform.position.x  < -7)
        {


            transform.position = new Vector3( -7, transform.position.y, transform.position.z);
        }

           if (Input.GetKeyDown(KeyCode.Space)) { 
            Instantiate(projectile, transform.position, projectile.transform.rotation);
        }







    } 


    
}
