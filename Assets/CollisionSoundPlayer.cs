using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionSoundPlayer : MonoBehaviour
{
    public AudioSource audioSource; // Reference to the AudioSource component
    private void OnCollisionEnter(Collision collision)
    {
        // Play the sound when a collision occurs
        audioSource.Play();
    }
}
