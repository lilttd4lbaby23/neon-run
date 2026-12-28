using System;
using UnityEngine;

[Serializable]
public sealed class PrototypeCareerSave
{
    public int credits = 500;
    public int completedEvents;
    public int selectedEvent;
    public int selectedPaint;
    public int engineLevel;
    public int handlingLevel;
    public int boostLevel;
    public float[] bestTimes = { 0f, 0f, 0f };
}

public sealed class PrototypeCareer : MonoBehaviour
{
    private const string SaveKey = "NeonRun.Career";

    private static readonly string[] EventNames =
    {
        "Dockside Dash",
        "Vesper Circuit",
        "Nightline Run"
    };

    private static readonly string[] EventDescriptions =
    {
        "A clean run through the port district.",
        "A longer city loop for rising drivers.",
        "The fastest route across the waterfront."
    };

    private static readonly int[] EventUnlockCounts = { 0, 1, 3 };
    private static readonly int[] EventRewards = { 250, 400, 650 };
    private static readonly float[] EventTargetTimes = { 55f, 100f, 150f };
    private static readonly int[] EventLaps = { 1, 2, 3 };
    private static readonly float[] RivalSpeeds = { 24f, 27f, 30f };
    private static readonly Color[] PaintColors =
    {
        new Color(0.04f, 0.72f, 0.95f),
        new Color(0.95f, 0.18f, 0.24f),
        new Color(0.23f, 0.85f, 0.49f),
        new Color(0.96f, 0.67f, 0.12f),
        new Color(0.73f, 0.43f, 0.98f)
    };

    private PrototypeCareerSave save;

    public int Credits => save.credits;
    public int CompletedEvents => save.completedEvents;
    public int SelectedEvent => save.selectedEvent;
    public int EngineLevel => save.engineLevel;
    public int HandlingLevel => save.handlingLevel;
    public int BoostLevel => save.boostLevel;
    public int EventCount => EventNames.Length;
    public string CurrentEventName => EventNames[save.selectedEvent];
    public string CurrentEventDescription => EventDescriptions[save.selectedEvent];
    public int CurrentEventReward => EventRewards[save.selectedEvent];
    public float CurrentEventTargetTime => EventTargetTimes[save.selectedEvent];
    public int CurrentEventLaps => EventLaps[save.selectedEvent];
    public float CurrentRivalSpeed => RivalSpeeds[save.selectedEvent];
    public float CurrentBestTime => save.bestTimes[save.selectedEvent];
    public Color CurrentPaint => PaintColors[save.selectedPaint];

    public int GetUpgradeLevelForDisplay(UpgradeType type)
    {
        return GetUpgradeLevel(type);
    }

    private void Awake()
    {
        Load();
    }

    public bool IsEventUnlocked(int eventIndex)
    {
        return eventIndex >= 0 &&
               eventIndex < EventNames.Length &&
               save.completedEvents >= EventUnlockCounts[eventIndex];
    }

    public void SelectEvent(int direction)
    {
        int next = Mathf.Clamp(save.selectedEvent + direction, 0, EventNames.Length - 1);
        if (IsEventUnlocked(next))
        {
            save.selectedEvent = next;
            Save();
        }
    }

    public void CyclePaint(int direction)
    {
        save.selectedPaint = (save.selectedPaint + direction + PaintColors.Length) %
                             PaintColors.Length;
        Save();
    }

    public bool PurchaseUpgrade(UpgradeType type)
    {
        int level = GetUpgradeLevel(type);
        if (level >= 3)
        {
            return false;
        }

        int cost = UpgradeCost(level);
        if (save.credits < cost)
        {
            return false;
        }

        save.credits -= cost;
        SetUpgradeLevel(type, level + 1);
        Save();
        return true;
    }

    public int UpgradeCost(UpgradeType type)
    {
        int level = GetUpgradeLevel(type);
        return level >= 3 ? 0 : 250 + level * 250;
    }

    public int RecordRace(float raceTime)
    {
        if (raceTime <= 0f || save.selectedEvent < 0 ||
            save.selectedEvent >= EventNames.Length)
        {
            return 0;
        }

        save.completedEvents++;
        if (save.bestTimes[save.selectedEvent] <= 0f ||
            raceTime < save.bestTimes[save.selectedEvent])
        {
            save.bestTimes[save.selectedEvent] = raceTime;
        }

        int reward = EventRewards[save.selectedEvent];
        if (raceTime <= EventTargetTimes[save.selectedEvent])
        {
            reward += reward / 2;
        }

        save.credits += reward;
        Save();
        return reward;
    }

    private int GetUpgradeLevel(UpgradeType type)
    {
        switch (type)
        {
            case UpgradeType.Engine:
                return save.engineLevel;
            case UpgradeType.Handling:
                return save.handlingLevel;
            default:
                return save.boostLevel;
        }
    }

    private void SetUpgradeLevel(UpgradeType type, int level)
    {
        switch (type)
        {
            case UpgradeType.Engine:
                save.engineLevel = level;
                break;
            case UpgradeType.Handling:
                save.handlingLevel = level;
                break;
            default:
                save.boostLevel = level;
                break;
        }
    }

    private void Load()
    {
        string json = PlayerPrefs.GetString(SaveKey, string.Empty);
        save = string.IsNullOrEmpty(json)
            ? new PrototypeCareerSave()
            : JsonUtility.FromJson<PrototypeCareerSave>(json);

        if (save == null)
        {
            save = new PrototypeCareerSave();
        }

        if (save.bestTimes == null || save.bestTimes.Length != EventNames.Length)
        {
            save.bestTimes = new float[EventNames.Length];
        }

        save.credits = Mathf.Max(0, save.credits);
        save.completedEvents = Mathf.Max(0, save.completedEvents);
        save.selectedEvent = Mathf.Clamp(save.selectedEvent, 0, EventNames.Length - 1);
        save.selectedPaint = Mathf.Clamp(save.selectedPaint, 0, PaintColors.Length - 1);
        save.engineLevel = Mathf.Clamp(save.engineLevel, 0, 3);
        save.handlingLevel = Mathf.Clamp(save.handlingLevel, 0, 3);
        save.boostLevel = Mathf.Clamp(save.boostLevel, 0, 3);
    }

    private void Save()
    {
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(save));
        PlayerPrefs.Save();
    }
}

public enum UpgradeType
{
    Engine,
    Handling,
    Boost
}
