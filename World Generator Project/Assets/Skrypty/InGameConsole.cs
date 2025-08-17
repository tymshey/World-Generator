using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class InGameConsole : MonoBehaviour
{
    public GameObject consolePanel;
    public TMP_InputField inputField;
    public TMP_Text logText;
    public Transform playerTransform; // gracz do teleportu
    public ProceduralTerrain terrainGenerator; // generator mapy

    private bool isConsoleVisible = false;
    private List<string> logHistory = new List<string>();

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.BackQuote)) // `~`
        {
            ToggleConsole();
        }

        if (isConsoleVisible && Input.GetKeyDown(KeyCode.Return))
        {
            string command = inputField.text;
            ExecuteCommand(command);
            inputField.text = "";
            inputField.ActivateInputField();
        }
    }

    void ToggleConsole()
    {
        isConsoleVisible = !isConsoleVisible;
        consolePanel.SetActive(isConsoleVisible);

        if (isConsoleVisible)
        {
            inputField.ActivateInputField();
        }
    }

    void ExecuteCommand(string command)
    {
        if (string.IsNullOrWhiteSpace(command)) return;

        logHistory.Add("> " + command);

        string[] args = command.Trim().Split(' ');

        switch (args[0].ToLower())
        {
            case "help":
                logHistory.Add("Available commands:");
                logHistory.Add("- help: shows available commands");
                logHistory.Add("- time: shows time in-game");
                logHistory.Add("- teleport x y z: teleport player to coordinates");
                logHistory.Add("- regenmap: regenerate the map");
                break;

            case "time":
                logHistory.Add("Playtime: " + Time.time.ToString("F2") + "s");
                break;

            case "teleport":
                if (args.Length == 4 && playerTransform != null)
                {
                    if (float.TryParse(args[1], out float x) &&
                        float.TryParse(args[2], out float y) &&
                        float.TryParse(args[3], out float z))
                    {
                        playerTransform.position = new Vector3(x, y, z);
                        logHistory.Add($"Teleported to ({x}, {y}, {z})");
                    }
                    else
                    {
                        logHistory.Add("Invalid coordinates. Usage: teleport x y z");
                    }
                }
                else
                {
                    logHistory.Add("Usage: teleport x y z");
                }
                break;

            case "regenmap":
                if (terrainGenerator != null)
                {
                    terrainGenerator.RegenerateMap();
                    logHistory.Add("Regenerating map...");
                }
                else
                {
                    logHistory.Add("TerrainGenerator not assigned!");
                }
                break;

            default:
                logHistory.Add("Unknown command: " + command);
                break;
        }

        RefreshLog();
    }

    void RefreshLog()
    {
        logText.text = string.Join("\n", logHistory);
    }
}
