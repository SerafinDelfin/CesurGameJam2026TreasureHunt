using UnityEngine;

public class GemComponent : MonoBehaviour
{
    public GameObject PlayAgainScreen;

    public void Explode()
    {
        GameObject screen = Instantiate(PlayAgainScreen);
        transform.localRotation = Quaternion.Euler(-90, 0f, 0f);
        screen.GetComponent<EndCanvasComponent>().ToFinish(true);
    }
}
