using UnityEngine;

public sealed class PrototypeRaceManager : MonoBehaviour
{
    private int checkpointCount;
    private int nextCheckpoint;
    private float elapsedTime;
    private bool finished;
    private bool raceActive;
    private bool racePaused;
    private ArcadeCarController playerCar;

    public bool IsRaceActive => raceActive;
    public bool IsRacePaused => racePaused;

    public void Initialize(ArcadeCarController car, int totalCheckpoints)
    {
        playerCar = car;
        checkpointCount = Mathf.Max(1, totalCheckpoints);
    }

    public void StartRace()
    {
        if (raceActive)
        {
            SetPaused(false);
            return;
        }

        elapsedTime = 0f;
        nextCheckpoint = 0;
        finished = false;
        raceActive = true;
        racePaused = false;
        if (playerCar != null)
        {
            playerCar.enabled = true;
        }
    }

    public void SetPaused(bool isPaused)
    {
        if (!raceActive)
        {
            return;
        }

        racePaused = isPaused;
        if (playerCar != null)
        {
            playerCar.enabled = !isPaused;
        }
    }

    public void StopRace()
    {
        raceActive = false;
        racePaused = false;
        if (playerCar != null)
        {
            playerCar.enabled = false;
        }
    }

    private void Update()
    {
        if (raceActive && !racePaused && !finished)
        {
            elapsedTime += Time.deltaTime;
        }
    }

    public void RegisterCheckpoint(int order)
    {
        if (!raceActive || racePaused || finished || order != nextCheckpoint)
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
        if (!raceActive || racePaused)
        {
            return;
        }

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
