using UnityEngine;

public sealed class PrototypeMenu : MonoBehaviour
{
    private const string VolumeKey = "NeonRun.Volume";
    private const string QualityKey = "NeonRun.Quality";

    private enum MenuScreen
    {
        Home,
        Events,
        Garage,
        Settings,
        Racing,
        Paused,
        Results
    }

    private PrototypeRaceManager raceManager;
    private PrototypeCareer career;
    private ArcadeCarController playerCar;
    private Renderer paintRenderer;
    private MenuScreen screen = MenuScreen.Home;
    private int selectedOption;
    private int menuOptionBeforeSettings;
    private float volume = 0.8f;
    private int qualityIndex;
    private int rewardEarned;
    private string garageMessage = string.Empty;
    private float previousVerticalAxis;
    private float previousHorizontalAxis;
    private bool leftPressed;
    private bool rightPressed;

    public void Initialize(
        PrototypeRaceManager manager,
        PrototypeCareer playerCareer,
        ArcadeCarController car,
        Renderer carPaintRenderer)
    {
        raceManager = manager;
        career = playerCareer;
        playerCar = car;
        paintRenderer = carPaintRenderer;
        volume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 0.8f));
        qualityIndex = Mathf.Clamp(
            PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel()),
            0,
            Mathf.Max(0, QualitySettings.names.Length - 1));
        ApplySettings();
        raceManager.StopRace();
    }

    private void Update()
    {
        if (raceManager == null || career == null)
        {
            return;
        }

        if (screen == MenuScreen.Racing && raceManager.IsFinished)
        {
            rewardEarned = career.RecordRace(raceManager.ElapsedTime);
            screen = MenuScreen.Results;
            selectedOption = 0;
        }

        bool backPressed = Input.GetKeyDown(KeyCode.Escape) ||
                           Input.GetKeyDown(KeyCode.JoystickButton7);
        bool cancelPressed = Input.GetKeyDown(KeyCode.Escape) ||
                             Input.GetKeyDown(KeyCode.Backspace) ||
                             Input.GetKeyDown(KeyCode.JoystickButton1);
        if (screen == MenuScreen.Settings && cancelPressed)
        {
            CloseSettings();
            return;
        }

        if (screen == MenuScreen.Racing && backPressed)
        {
            raceManager.SetPaused(true);
            screen = MenuScreen.Paused;
            selectedOption = 0;
            return;
        }

        if (screen == MenuScreen.Home && Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
            return;
        }

        if (screen == MenuScreen.Paused && backPressed)
        {
            ResumeRace();
            return;
        }

        if (cancelPressed)
        {
            switch (screen)
            {
                case MenuScreen.Events:
                case MenuScreen.Garage:
                    screen = MenuScreen.Home;
                    selectedOption = 0;
                    return;
                case MenuScreen.Results:
                    ReturnHome();
                    return;
                case MenuScreen.Paused:
                    ReturnHome();
                    return;
            }
        }

        UpdateNavigation();
        if (screen == MenuScreen.Settings)
        {
            UpdateSettings();
        }
        else if (screen == MenuScreen.Events)
        {
            if (leftPressed)
            {
                career.SelectEvent(-1);
            }
            else if (rightPressed)
            {
                career.SelectEvent(1);
            }
        }
        else if (screen == MenuScreen.Garage)
        {
            UpdateGarage();
        }

        bool confirmPressed = Input.GetKeyDown(KeyCode.Return) ||
                              Input.GetKeyDown(KeyCode.JoystickButton0);
        if (confirmPressed)
        {
            ActivateSelection();
        }
    }

    private void OnGUI()
    {
        if (raceManager == null || screen == MenuScreen.Racing)
        {
            return;
        }

        float width = Mathf.Min(900f, Screen.width * 0.82f);
        float height = Mathf.Min(650f, Screen.height * 0.84f);
        Rect panel = new Rect(
            (Screen.width - width) * 0.5f,
            (Screen.height - height) * 0.5f,
            width,
            height);

        GUI.Box(panel, string.Empty);
        DrawTitle(panel);

        switch (screen)
        {
            case MenuScreen.Home:
                DrawHome(panel);
                break;
            case MenuScreen.Events:
                DrawEvents(panel);
                break;
            case MenuScreen.Garage:
                DrawGarage(panel);
                break;
            case MenuScreen.Settings:
                DrawSettings(panel);
                break;
            case MenuScreen.Paused:
                DrawPaused(panel);
                break;
            case MenuScreen.Results:
                DrawResults(panel);
                break;
        }
    }

    private void DrawTitle(Rect panel)
    {
        GUIStyle title = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.height / 22, 32, 54),
            fontStyle = FontStyle.Bold
        };
        GUI.Label(
            new Rect(panel.x + 30f, panel.y + 24f, panel.width - 60f, 64f),
            "NEON RUN",
            title);
    }

    private void DrawHome(Rect panel)
    {
        DrawText(panel, $"VESPER BAY   |   {career.Credits} CR   |   {career.CompletedEvents} EVENTS",
            panel.y + 105f);
        DrawOption(panel, 0, "RACE EVENTS", panel.y + 170f);
        DrawOption(panel, 1, "GARAGE", panel.y + 238f);
        DrawOption(panel, 2, "SETTINGS", panel.y + 306f);
        DrawFooter(panel, "D-pad / arrows to choose    A / Enter to select");
    }

    private void DrawEvents(Rect panel)
    {
        DrawText(panel, $"EVENT {career.SelectedEvent + 1} / {career.EventCount}",
            panel.y + 105f);
        DrawText(panel, career.CurrentEventName, panel.y + 155f, 34);
        DrawText(panel, career.CurrentEventDescription, panel.y + 205f);
        DrawText(panel,
            $"{career.CurrentEventLaps} LAP(S)    REWARD {career.CurrentEventReward} CR    " +
            $"TARGET {FormatTime(career.CurrentEventTargetTime)}",
            panel.y + 250f);
        DrawText(panel,
            career.CurrentBestTime > 0f
                ? $"PERSONAL BEST   {FormatTime(career.CurrentBestTime)}"
                : "PERSONAL BEST   --:--.--",
            panel.y + 290f);
        DrawOption(panel, 0, "START EVENT", panel.y + 355f);
        DrawOption(panel, 1, "BACK", panel.y + 420f);
        DrawFooter(panel, "Left / right to browse events    A / Enter to select");
    }

    private void DrawGarage(Rect panel)
    {
        DrawText(panel, $"GARAGE   |   {career.Credits} CR", panel.y + 100f);
        DrawText(panel,
            $"{(selectedOption == 0 ? "> " : "  ")}PAINT   (LEFT / RIGHT)",
            panel.y + 150f);
        DrawOption(panel, 1, $"ENGINE   LV {career.EngineLevel}/3   {UpgradePrice(UpgradeType.Engine)} CR",
            panel.y + 205f);
        DrawOption(panel, 2,
            $"HANDLING   LV {career.HandlingLevel}/3   {UpgradePrice(UpgradeType.Handling)} CR",
            panel.y + 270f);
        DrawOption(panel, 3,
            $"BOOST   LV {career.BoostLevel}/3   {UpgradePrice(UpgradeType.Boost)} CR",
            panel.y + 335f);
        DrawOption(panel, 4, "BACK", panel.y + 400f);
        DrawText(panel, string.IsNullOrEmpty(garageMessage) ? "Select an upgrade to purchase." : garageMessage,
            panel.y + 462f, 20);
        DrawFooter(panel, "Up / down to select    A to buy    Left / right to change paint");
    }

    private void DrawSettings(Rect panel)
    {
        DrawText(panel, $"MASTER VOLUME   {Mathf.RoundToInt(volume * 100f)}%",
            panel.y + 140f, selectedOption == 0 ? 28 : 24);
        float adjustedVolume = GUI.HorizontalSlider(
            new Rect(panel.x + panel.width * 0.2f, panel.y + 188f,
                panel.width * 0.6f, 24f),
            volume,
            0f,
            1f);
        if (!Mathf.Approximately(adjustedVolume, volume))
        {
            volume = Mathf.Clamp01(adjustedVolume);
            ApplySettings();
        }
        string quality = QualitySettings.names.Length == 0
            ? "Default"
            : QualitySettings.names[qualityIndex];
        DrawOption(panel, 1, $"QUALITY   {quality}   (LEFT / RIGHT)",
            panel.y + 245f);
        DrawOption(panel, 2, "BACK", panel.y + 320f);
        DrawFooter(panel, "Up / down to select    Left / right to adjust");
    }

    private void DrawPaused(Rect panel)
    {
        DrawText(panel, "RACE PAUSED", panel.y + 120f, 32);
        DrawOption(panel, 0, "RESUME", panel.y + 205f);
        DrawOption(panel, 1, "RESTART EVENT", panel.y + 275f);
        DrawOption(panel, 2, "RETURN TO GARAGE", panel.y + 345f);
        DrawFooter(panel, "A / Enter to select    Esc / Menu to resume");
    }

    private void DrawResults(Rect panel)
    {
        DrawText(panel, "EVENT COMPLETE", panel.y + 115f, 34);
        DrawText(panel, career.CurrentEventName, panel.y + 170f);
        DrawText(panel, $"TIME   {FormatTime(raceManager.ElapsedTime)}",
            panel.y + 215f);
        DrawText(panel, $"REWARD   +{rewardEarned} CR    BALANCE   {career.Credits} CR",
            panel.y + 260f);
        DrawText(panel, $"PERSONAL BEST   {FormatTime(career.CurrentBestTime)}",
            panel.y + 305f);
        DrawText(panel,
            raceManager.ElapsedTime <= career.CurrentEventTargetTime
                ? "TARGET BEAT   +50% BONUS"
                : "TARGET TIME   " + FormatTime(career.CurrentEventTargetTime),
            panel.y + 345f, 20);
        DrawOption(panel, 0, "RACE AGAIN", panel.y + 395f);
        DrawOption(panel, 1, "MAIN MENU", panel.y + 460f);
        DrawFooter(panel, "A / Enter to select");
    }

    private void DrawOption(Rect panel, int option, string label, float y)
    {
        bool selected = selectedOption == option;
        GUIStyle style = new GUIStyle(GUI.skin.button)
        {
            fontSize = Mathf.Clamp(Screen.height / 48, 20, 30),
            fontStyle = selected ? FontStyle.Bold : FontStyle.Normal
        };
        if (GUI.Button(
                new Rect(panel.x + panel.width * 0.17f, y, panel.width * 0.66f, 50f),
                (selected ? ">   " : "     ") + label,
                style))
        {
            selectedOption = option;
            ActivateSelection();
        }
    }

    private void DrawText(Rect panel, string text, float y, int fontSize = 24)
    {
        GUIStyle style = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(fontSize, 18, 32),
            wordWrap = true
        };
        GUI.Label(
            new Rect(panel.x + 36f, y, panel.width - 72f, 42f),
            text,
            style);
    }

    private void DrawFooter(Rect panel, string text)
    {
        GUIStyle style = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.height / 65, 16, 22)
        };
        GUI.Label(
            new Rect(panel.x + 30f, panel.y + panel.height - 44f,
                panel.width - 60f, 30f),
            text,
            style);
    }

    private void UpdateNavigation()
    {
        bool navigationActive = screen != MenuScreen.Racing;
        if (!navigationActive)
        {
            previousVerticalAxis = 0f;
            previousHorizontalAxis = 0f;
            leftPressed = false;
            rightPressed = false;
            return;
        }

        float vertical = Input.GetAxisRaw("Vertical");
        float horizontal = Input.GetAxisRaw("Horizontal");
        bool upPressed = Input.GetKeyDown(KeyCode.UpArrow) ||
                         Input.GetKeyDown(KeyCode.JoystickButton12) ||
                         (vertical > 0.5f && previousVerticalAxis <= 0.5f);
        bool downPressed = Input.GetKeyDown(KeyCode.DownArrow) ||
                           Input.GetKeyDown(KeyCode.JoystickButton13) ||
                           (vertical < -0.5f && previousVerticalAxis >= -0.5f);
        leftPressed = Input.GetKeyDown(KeyCode.LeftArrow) ||
                      (horizontal < -0.5f && previousHorizontalAxis >= -0.5f);
        rightPressed = Input.GetKeyDown(KeyCode.RightArrow) ||
                       (horizontal > 0.5f && previousHorizontalAxis <= 0.5f);

        int optionCount = GetOptionCount();
        if (optionCount > 0)
        {
            if (downPressed)
            {
                selectedOption = (selectedOption + 1) % optionCount;
            }
            else if (upPressed)
            {
                selectedOption = (selectedOption - 1 + optionCount) % optionCount;
            }
        }

        previousVerticalAxis = vertical;
        previousHorizontalAxis = horizontal;
    }

    private int GetOptionCount()
    {
        switch (screen)
        {
            case MenuScreen.Home:
            case MenuScreen.Settings:
                return 3;
            case MenuScreen.Events:
            case MenuScreen.Results:
                return 2;
            case MenuScreen.Garage:
            case MenuScreen.Paused:
                return screen == MenuScreen.Garage ? 5 : 3;
            default:
                return 0;
        }
    }

    private void ActivateSelection()
    {
        switch (screen)
        {
            case MenuScreen.Home:
                if (selectedOption == 0)
                {
                    screen = MenuScreen.Events;
                    selectedOption = 0;
                }
                else if (selectedOption == 1)
                {
                    screen = MenuScreen.Garage;
                    selectedOption = 0;
                    garageMessage = string.Empty;
                }
                else
                {
                    menuOptionBeforeSettings = selectedOption;
                    selectedOption = 0;
                    screen = MenuScreen.Settings;
                }
                break;
            case MenuScreen.Events:
                if (selectedOption == 0)
                {
                    StartEvent();
                }
                else
                {
                    screen = MenuScreen.Home;
                    selectedOption = 0;
                }
                break;
            case MenuScreen.Garage:
                if (selectedOption == 4)
                {
                    screen = MenuScreen.Home;
                    selectedOption = 1;
                }
                else if (selectedOption > 0)
                {
                    PurchaseSelectedUpgrade();
                }
                break;
            case MenuScreen.Settings:
                if (selectedOption == 2)
                {
                    CloseSettings();
                }
                break;
            case MenuScreen.Paused:
                if (selectedOption == 0)
                {
                    ResumeRace();
                }
                else if (selectedOption == 1)
                {
                    StartEvent();
                }
                else
                {
                    ReturnToGarage();
                }
                break;
            case MenuScreen.Results:
                if (selectedOption == 0)
                {
                    screen = MenuScreen.Events;
                    selectedOption = 0;
                }
                else
                {
                    ReturnHome();
                }
                break;
        }
    }

    private void UpdateSettings()
    {
        if (selectedOption == 0 && leftPressed)
        {
            volume = Mathf.Clamp01(volume - 0.05f);
            ApplySettings();
        }
        else if (selectedOption == 0 && rightPressed)
        {
            volume = Mathf.Clamp01(volume + 0.05f);
            ApplySettings();
        }
        else if (selectedOption == 1 && leftPressed)
        {
            qualityIndex = Mathf.Max(0, qualityIndex - 1);
            ApplySettings();
        }
        else if (selectedOption == 1 && rightPressed)
        {
            qualityIndex = Mathf.Min(
                Mathf.Max(0, QualitySettings.names.Length - 1),
                qualityIndex + 1);
            ApplySettings();
        }
    }

    private void UpdateGarage()
    {
        if (selectedOption == 0 && (leftPressed || rightPressed))
        {
            career.CyclePaint(rightPressed ? 1 : -1);
            paintRenderer.sharedMaterial.color = career.CurrentPaint;
        }
    }

    private void PurchaseSelectedUpgrade()
    {
        UpgradeType type = selectedOption == 1
            ? UpgradeType.Engine
            : selectedOption == 2
                ? UpgradeType.Handling
                : UpgradeType.Boost;

        if (!career.PurchaseUpgrade(type))
        {
            garageMessage = career.GetUpgradeLevelForDisplay(type) >= 3
                ? "That upgrade is already at maximum level."
                : "Not enough credits for that upgrade.";
            return;
        }

        playerCar.SetUpgradeLevels(
            career.EngineLevel,
            career.HandlingLevel,
            career.BoostLevel);
        garageMessage = "Upgrade installed.";
    }

    private int UpgradePrice(UpgradeType type)
    {
        int level = type == UpgradeType.Engine
            ? career.EngineLevel
            : type == UpgradeType.Handling
                ? career.HandlingLevel
                : career.BoostLevel;
        return level >= 3 ? 0 : career.UpgradeCost(type);
    }

    private void StartEvent()
    {
        raceManager.StartRace();
        screen = MenuScreen.Racing;
    }

    private void ResumeRace()
    {
        raceManager.SetPaused(false);
        screen = MenuScreen.Racing;
    }

    private void ReturnHome()
    {
        raceManager.StopRace();
        screen = MenuScreen.Home;
        selectedOption = 0;
    }

    private void ReturnToGarage()
    {
        raceManager.StopRace();
        screen = MenuScreen.Garage;
        selectedOption = 0;
        garageMessage = string.Empty;
    }

    private void CloseSettings()
    {
        selectedOption = menuOptionBeforeSettings;
        screen = MenuScreen.Home;
    }

    private void ApplySettings()
    {
        AudioListener.volume = volume;
        if (QualitySettings.names.Length > 0)
        {
            qualityIndex = Mathf.Clamp(qualityIndex, 0, QualitySettings.names.Length - 1);
            QualitySettings.SetQualityLevel(qualityIndex, true);
        }

        PlayerPrefs.SetFloat(VolumeKey, volume);
        PlayerPrefs.SetInt(QualityKey, qualityIndex);
        PlayerPrefs.Save();
    }

    private static string FormatTime(float seconds)
    {
        return $"{seconds / 60f:00}:{seconds % 60f:00.00}";
    }
}
