using UnityEngine;

public sealed class PrototypeRaceManager : MonoBehaviour
{
    private int checkpointCount;
    private int nextCheckpoint;
    private float elapsedTime;
    private bool finished;
    private ArcadeCarController playerCar;

    public void Initialize(ArcadeCarController car, int totalCheckpoints)
    {
        playerCar = car;
        checkpointCount = Mathf.Max(1, totalCheckpoints);
    }

    private void Update()
    {
        if (!finished)
        {
            elapsedTime += Time.deltaTime;
        }
    }

    public void RegisterCheckpoint(int order)
    {
        if (finished || order != nextCheckpoint)
        {
            return;
        }

        nextCheckpoint++;
        if (nextCheckpoint >= checkpointCount)
        {
            finished = true;
        }
    }

    private void OnGUI()
    {
        const int panelWidth = 340;
        const int panelHeight = 126;
        GUI.Box(new Rect(20, 20, panelWidth, panelHeight), "NEON RUN  |  PROTOTYPE");

        float speed = playerCar == null ? 0f : playerCar.SpeedKph;
        GUI.Label(new Rect(38, 48, 300, 24), $"SPEED   {speed:000} km/h");
        GUI.Label(
            new Rect(38, 73, 300, 24),
            finished
                ? "RACE COMPLETE"
                : $"CHECKPOINT   {Mathf.Min(nextCheckpoint + 1, checkpointCount)} / {checkpointCount}");
        GUI.Label(
            new Rect(38, 98, 300, 24),
            $"TIME   {elapsedTime / 60f:00}:{elapsedTime % 60f:00.00}");

        if (finished)
        {
            GUI.Label(
                new Rect(20, Screen.height - 44, 420, 28),
                "Prototype controls: drive another lap or stop Play mode to reset.");
        }
    }
}
