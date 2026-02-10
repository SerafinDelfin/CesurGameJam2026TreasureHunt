using UnityEngine;

public class ChestComponent : MonoBehaviour
{
    [SerializeField]
    GameObject Bomb, Gem;

    public void Open()
    {
        transform.GetChild(1).localRotation = Quaternion.Euler(-165, -90, 90);
        if (CompareTag("BadChest"))
        {
            GameObject newBomb = Instantiate(Bomb, Vector3.up + transform.position, Quaternion.identity, transform);
            newBomb.GetComponent<BombComponent>().Explode();
        } else
        {
            GameObject newGem = Instantiate(Gem, Vector3.up + transform.position, Quaternion.identity, transform);
            newGem.GetComponent<GemComponent>().Explode();
        }
    }
}
