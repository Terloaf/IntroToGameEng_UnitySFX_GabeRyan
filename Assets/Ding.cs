using UnityEngine;

public class Ding : MonoBehaviour
{
    public AudioSource ding;

    private void OnTriggerEnter(Collider other)
    {
        ding.Play();
    }
    private void OnTriggerExit(Collider other)
    {
        ding.Pause();
    }


}
