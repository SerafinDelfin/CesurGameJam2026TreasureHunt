using UnityEngine;

public class SensorComponent : MonoBehaviour
{
    public enum SensorState
    {
        None,
        GoodFound,
        BadFound,
        BothFound
    }

    private Renderer _renderer;

    private SensorState state;

    private int chestCount;

    private void Start()
    {
        _renderer = GetComponent<Renderer>();
    }

    private void OnTriggerEnter(Collider other)
    {
        SensorState newState = SensorState.None;
        if (other.CompareTag("GoodChest"))
        {
            newState = SensorState.GoodFound;
            chestCount++;
        }
        else if (other.CompareTag("BadChest"))
        {
            newState = SensorState.BadFound;
            chestCount++;
        }
        else return;

        if (newState != state)
        {
            state = (state == SensorState.None) ? newState : SensorState.BothFound;
        }
        ChangeColors();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("GoodChest") || other.CompareTag("BadChest")) chestCount--;
        if(chestCount == 0)
        {
            state = SensorState.None;
            ChangeColors();
        }
    }

    private void ChangeColors()
    {
        Color newColor = Color.white;
        switch (state)
        {
            case SensorState.GoodFound:
                newColor = Color.green;
                break;
            case SensorState.BadFound:
                newColor = Color.red;
                break;
            case SensorState.BothFound:
                newColor = Color.yellow;
                break;
            default:
                break;
        }
        _renderer.materials[1].color = newColor;
    }
}
