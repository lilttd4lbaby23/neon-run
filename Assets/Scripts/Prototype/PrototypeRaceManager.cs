using UnityEngine;

public sealed class PrototypeRaceManager : MonoBehaviour
{
    private int checkpointCount;
    private int nextCheckpoint;
    private float elapsedTime;
    private bool finished;
    private bool raceActive;
    private bool racePaused;
    private int lapCount = 1;
    private int currentLap = 1;
    private ArcadeCarController playerCar;
    private PrototypeCareer career;
    private PrototypeRival rival;
    private Vector3 playerStartPosition;
    private Quaternion playerStartRotation;

    public bool IsRaceActive => raceActive;
    public bool IsRacePaused => racePaused;
    public bool IsFinished => finished;
    public float ElapsedTime => elapsedTime;
    public int CurrentLap => currentLap;
    public int LapCount => lapCount;

    public void Initialize(
        ArcadeCarController car,
        int totalCheckpoints,
        PrototypeCareer playerCareer,
        PrototypeRival raceRival)
    {
        playerCar = car;
        checkpointCount = Mathf.Max(1, totalCheckpoints);
        career = playerCareer;
        rival = raceRival;
        if (playerCar != null)
        {
            playerStartPosition = playerCar.transform.position;
            playerStartRotation = playerCar.transform.rotation;
        }
    }

    public void StartRace()
    {
        elapsedTime = 0f;
        nextCheckpoint = 0;
        currentLap = 1;
        lapCount = career == null ? 1 : career.CurrentEventLaps;
        finished = false;
        raceActive = true;
        racePaused = false;
        if (rival != null)
        {
            rival.StartRacing(career == null ? 18f : career.CurrentRivalSpeed);
        }

        if (playerCar != null)
        {
            playerCar.ResetForRace(playerStartPosition, playerStartRotation);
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
        if (rival != null)
        {
            rival.SetRacing(!isPaused);
        }

        if (playerCar != null)
        {
            if (isPaused)
            {
                playerCar.PauseVehicle();
            }
            else
            {
                playerCar.ResumeVehicle();
            }
        }
    }

    public void StopRace()
    {
        raceActive = false;
        racePaused = false;
        if (rival != null)
        {
            rival.SetRacing(false);
        }

        if (playerCar != null)
        {
            playerCar.ParkVehicle();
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
            if (currentLap < lapCount)
            {
                currentLap++;
                nextCheckpoint = 0;
            }
            else
            {
                finished = true;
                if (playerCar != null)
                {
                    playerCar.ParkVehicle();
                }

                if (rival != null)
                {
                    rival.SetRacing(false);
                }
            }
        }
    }

    private void OnGUI()
    {
        if (!raceActive || racePaused)
        {
            return;
        }

        const int panelWidth = 340;
        const int panelHeight = 174;
        GUI.Box(new Rect(20, 20, panelWidth, panelHeight), "NEON RUN  |  PROTOTYPE");

        float speed = playerCar == null ? 0f : playerCar.SpeedKph;
        GUI.Label(new Rect(38, 48, 300, 24), $"SPEED   {speed:000} km/h");
        GUI.Label(
            new Rect(38, 73, 300, 24),
            finished
                ? "RACE COMPLETE"
            : $"LAP   {currentLap} / {lapCount}   CHECKPOINT   {Mathf.Min(nextCheckpoint + 1, checkpointCount)} / {checkpointCount}");
        GUI.Label(
            new Rect(38, 98, 300, 24),
            $"TIME   {elapsedTime / 60f:00}:{elapsedTime % 60f:00.00}");
        GUI.Label(new Rect(38, 123, 80, 24), "BOOST");
        GUI.HorizontalSlider(
            new Rect(120, 128, 200, 18),
            playerCar == null ? 0f : playerCar.BoostNormalized,
            0f,
            1f);

        if (finished)
        {
            GUI.Label(
                new Rect(20, Screen.height - 44, 420, 28),
                "Race complete. See the event results for your reward and best time.");
        }
    }
}
