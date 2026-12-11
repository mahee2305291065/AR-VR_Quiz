using UnityEngine;

public sealed class EndObject : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) SectorSession.Active.ReachExit();
    }
}
