using Unity.VisualScripting;
using UnityEngine;

public class Boombox : MonoBehaviour
{
    public AudioSource boombox;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter(Collider other)
    {

        if(boombox.isPlaying == false)
        {
            boombox.UnPause();
            return;
        }

        boombox.Pause();

        
    }
}
