using UnityEngine;

public class PlaySound : MonoBehaviour
{
    public AudioClip clip;

    void OnMouseDown()
    {
        AudioSource.PlayClipAtPoint(clip, transform.position);
    }
}