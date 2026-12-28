using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public sealed class RaceCheckpoint : MonoBehaviour
{
    [SerializeField] private int order;
    [SerializeField] private PrototypeRaceManager raceManager;

    public int Order => order;

    public void Initialize(int checkpointOrder, PrototypeRaceManager manager)
    {
        order = checkpointOrder;
        raceManager = manager;
    }

    private void OnTriggerEnter(Collider other)
    {
        ArcadeCarController car = other.GetComponentInParent<ArcadeCarController>();
        if (car != null && raceManager != null)
        {
            raceManager.RegisterCheckpoint(order);
        }
    }
}
