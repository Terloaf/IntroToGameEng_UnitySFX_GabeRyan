using UnityEngine;

public class ElevatorAudio : MonoBehaviour
{
    public AudioSource elevator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter(Collider other)
    {
        elevator.Play();
    }




}
