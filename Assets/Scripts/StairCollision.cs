using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StairCollision : MonoBehaviour
{
    public CapsuleCollider colider;
    public CharacterController character;

    // Start is called before the first frame update
    void Start()
    {
    }

    void Update()
    {
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider == character)
        {
            Debug.Log("Colision con escalera");
        }
     }

    private void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger == colider)
        {
            //character.transform.position = gameObject.transform.position;
            Debug.Log("Trigger con escalera" + gameObject.name);
            //Debug.Log("Pos escalera: " + gameObject.name);
            //Debug.Log("Pos character: " + character.transform.position);
            //Debug.Log("Pos colider" + colider.transform.position);
            //colider.center = gameObject.transform.position;
            if (gameObject.transform.position.y > character.transform.position.y) {
                Debug.Log(character.height);
            } else if (gameObject.transform.position.y > character.transform.position.y) {
                Debug.Log(gameObject.transform.position.y - character.transform.position.y + character.height);            
            }
            
        }
    }

}
