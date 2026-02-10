using System.Collections;
using UnityEngine;

public class BombComponent : MonoBehaviour
{
    public GameObject PlayAgainScreen;
    public void Explode()
    {
        GetComponentInChildren<ParticleSystem>().Play();
        GameObject screen = Instantiate(PlayAgainScreen);
        screen.GetComponent<EndCanvasComponent>().ToFinish(false);
    }
}
