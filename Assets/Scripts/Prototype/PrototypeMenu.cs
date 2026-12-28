using UnityEngine;

public sealed class PrototypeMenu : MonoBehaviour
{
    private const string VolumeKey = "NeonRun.Volume";
    private const string QualityKey = "NeonRun.Quality";

    private PrototypeRaceManager raceManager;
    private int selectedOption;
    private int menuOptionBeforeSettings;
    private bool settingsOpen;
    private bool paused;
    private float volume = 0.8f;
    private int qualityIndex;
    private float previousVerticalAxis;
    private float previousHorizontalAxis;
    private bool leftPressed;
    private bool rightPressed;

    public void Initialize(PrototypeRaceManager manager)
    {
        raceManager = manager;
        volume = PlayerPrefs.GetFloat(VolumeKey, 0.8f);
        qualityIndex = Mathf.Clamp(
            PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel()),
            0,
            Mathf.Max(0, QualitySettings.names.Length - 1));
        ApplySettings();
        raceManager.StopRace();
    }

    private void Update()
    {
        bool backPressed = Input.GetKeyDown(KeyCode.Escape) ||
                           Input.GetKeyDown(KeyCode.JoystickButton7);
        if (settingsOpen &&
            (backPressed || Input.GetKeyDown(KeyCode.Backspace) ||
             Input.GetKeyDown(KeyCode.JoystickButton1)))
        {
            CloseSettings();
            return;
        }

        if (backPressed)
        {
            if (raceManager != null && raceManager.IsRaceActive)
            {
                paused = !paused;
                raceManager.SetPaused(paused);
                return;
            }
        }

        if (raceManager == null)
        {
            return;
        }

        UpdateMenuNavigation();
        if (settingsOpen)
        {
            UpdateSettingsNavigation();
        }

        bool confirmPressed = Input.GetKeyDown(KeyCode.Return) ||
                              Input.GetKeyDown(KeyCode.JoystickButton0) ||
                              Input.GetKeyDown(KeyCode.JoystickButton7);
        if (settingsOpen)
        {
            if (confirmPressed && selectedOption == 2)
            {
                CloseSettings();
            }
            return;
        }

        if (paused && selectedOption == 0 && confirmPressed)
        {
            raceManager.StartRace();
            paused = false;
            return;
        }

        if (paused || !confirmPressed)
        {
            return;
        }

        if (selectedOption == 0)
        {
            raceManager.StartRace();
            paused = false;
        }
        else if (selectedOption == 1)
        {
            OpenSettings();
        }
    }

    private void OnGUI()
    {
        if (raceManager == null ||
            (raceManager.IsRaceActive && !paused && !settingsOpen))
        {
            return;
        }

        float width = Mathf.Min(700f, Screen.width * 0.8f);
        float height = settingsOpen ? 400f : 360f;
        Rect panel = new Rect(
            (Screen.width - width) * 0.5f,
            (Screen.height - height) * 0.5f,
            width,
            height);

        GUI.Box(panel, string.Empty);
        GUIStyle title = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.height / 24, 28, 48),
            fontStyle = FontStyle.Bold
        };
        GUI.Label(
            new Rect(panel.x + 24f, panel.y + 24f, panel.width - 48f, 64f),
            "NEON RUN",
            title);

        if (settingsOpen)
        {
            DrawSettings(panel);
            return;
        }

        GUIStyle detail = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.height / 60, 16, 24),
            wordWrap = true
        };
        GUI.Label(
            new Rect(panel.x + 40f, panel.y + 92f, panel.width - 80f, 56f),
            paused ? "RACE PAUSED" : "VESPER BAY  |  ARCADE RACE",
            detail);

        string primaryLabel = paused ? "RESUME RACE" : "START RACE";
        DrawOption(panel, 0, primaryLabel, panel.y + 174f);
        DrawOption(panel, 1, "SETTINGS", panel.y + 238f);

        GUI.Label(
            new Rect(panel.x + 35f, panel.y + panel.height - 44f, panel.width - 70f, 28f),
            "D-pad / arrows to choose    A / Enter to select    Esc / Menu to pause",
            detail);
    }

    private void DrawOption(Rect panel, int option, string label, float y)
    {
        bool selected = selectedOption == option;
        GUIStyle style = new GUIStyle(GUI.skin.button)
        {
            fontSize = Mathf.Clamp(Screen.height / 45, 18, 30),
            fontStyle = selected ? FontStyle.Bold : FontStyle.Normal
        };
        if (GUI.Button(
                new Rect(panel.x + panel.width * 0.2f, y, panel.width * 0.6f, 52f),
                (selected ? ">  " : "    ") + label,
                style))
        {
            selectedOption = option;
            if (option == 0)
            {
                raceManager.StartRace();
                paused = false;
            }
            else
            {
                OpenSettings();
            }
        }
    }

    private void DrawSettings(Rect panel)
    {
        GUIStyle text = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.Clamp(Screen.height / 48, 18, 28),
            alignment = TextAnchor.MiddleLeft
        };
        float left = panel.x + panel.width * 0.16f;
        float rowWidth = panel.width * 0.68f;
        float y = panel.y + 120f;

        GUI.Label(
            new Rect(left, y, rowWidth, 42f),
            $"{(selectedOption == 0 ? "> " : "  ")}MASTER VOLUME   {Mathf.RoundToInt(volume * 100f)}%",
            text);
        float newVolume = GUI.HorizontalSlider(
            new Rect(left, y + 48f, rowWidth, 28f),
            volume,
            0f,
            1f);
        if (!Mathf.Approximately(newVolume, volume))
        {
            volume = newVolume;
            ApplySettings();
        }

        y += 102f;
        string quality = QualitySettings.names.Length == 0
            ? "Default"
            : QualitySettings.names[qualityIndex];
        GUI.Label(
            new Rect(left, y, rowWidth, 42f),
            $"{(selectedOption == 1 ? "> " : "  ")}QUALITY   {quality}   (LEFT / RIGHT)",
            text);
        if (GUI.Button(
                new Rect(left, panel.y + panel.height - 82f, rowWidth, 52f),
                $"{(selectedOption == 2 ? "> " : "  ")}BACK"))
        {
            CloseSettings();
        }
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

    private void UpdateMenuNavigation()
    {
        bool menuVisible = settingsOpen || paused || !raceManager.IsRaceActive;
        if (!menuVisible)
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

        if (settingsOpen)
        {
            if (downPressed)
            {
                selectedOption = Mathf.Min(2, selectedOption + 1);
            }
            else if (upPressed)
            {
                selectedOption = Mathf.Max(0, selectedOption - 1);
            }
        }
        else if (downPressed || upPressed)
        {
            selectedOption = 1 - selectedOption;
        }

        previousVerticalAxis = vertical;
        previousHorizontalAxis = horizontal;
    }

    private void UpdateSettingsNavigation()
    {
        if (selectedOption == 0 && leftPressed)
        {
            volume = Mathf.Max(0f, volume - 0.05f);
            ApplySettings();
        }
        else if (selectedOption == 0 && rightPressed)
        {
            volume = Mathf.Min(1f, volume + 0.05f);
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

    private void OpenSettings()
    {
        menuOptionBeforeSettings = Mathf.Clamp(selectedOption, 0, 1);
        selectedOption = 1;
        settingsOpen = true;
    }

    private void CloseSettings()
    {
        selectedOption = menuOptionBeforeSettings;
        settingsOpen = false;
    }
}
