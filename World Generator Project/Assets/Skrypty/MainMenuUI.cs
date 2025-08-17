using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    [Header("Domyślne ustawienia")]
    public int defaultChunksX = 50;
    public int defaultChunksZ = 50;
    public bool defaultGenerateTrees = true;
    public bool defaultGenerateRocks = true;
    public float defaultHeightMultiplier = 100f;
    public float defaultNoiseScale = 150f;
    public float defaultTemperatureScale = 500f;
    public float defaultMoistureScale = 500f;

    [Header("UI Elements")]
    public Button resetButton;
    public TMP_InputField chunksXInput;
    public TMP_InputField chunksZInput;
    public Toggle treeToggle;
    public Toggle rockToggle;
    public TMP_InputField heightMultiplierInput;
    public TMP_InputField noiseScaleInput;
    public TMP_InputField temperatureScaleInput;
    public TMP_InputField moistureScaleInput;

    void Start()
    {
        if (resetButton != null)
            resetButton.onClick.AddListener(ResetToDefaults);

        chunksXInput.text = PlayerPrefs.GetInt("ChunksX", defaultChunksX).ToString();
        chunksZInput.text = PlayerPrefs.GetInt("ChunksZ", defaultChunksZ).ToString();
        treeToggle.isOn = PlayerPrefs.GetInt("GenerateTrees", defaultGenerateTrees ? 1 : 0) == 1;
        rockToggle.isOn = PlayerPrefs.GetInt("GenerateRocks", defaultGenerateRocks ? 1 : 0) == 1;
        heightMultiplierInput.text = PlayerPrefs.GetFloat("HeightMultiplier", defaultHeightMultiplier).ToString();
        noiseScaleInput.text = PlayerPrefs.GetFloat("NoiseScale", defaultNoiseScale).ToString();
        temperatureScaleInput.text = PlayerPrefs.GetFloat("TemperatureScale", defaultTemperatureScale).ToString();
        moistureScaleInput.text = PlayerPrefs.GetFloat("MoistureScale", defaultMoistureScale).ToString();

        chunksXInput.onEndEdit.AddListener((val) => SaveInt("ChunksX", val, defaultChunksX, chunksXInput));
        chunksZInput.onEndEdit.AddListener((val) => SaveInt("ChunksZ", val, defaultChunksZ, chunksZInput));
        heightMultiplierInput.onEndEdit.AddListener((val) => SaveFloat("HeightMultiplier", val, defaultHeightMultiplier, heightMultiplierInput));
        noiseScaleInput.onEndEdit.AddListener((val) => SaveFloat("NoiseScale", val, defaultNoiseScale, noiseScaleInput));
        temperatureScaleInput.onEndEdit.AddListener((val) => SaveFloat("TemperatureScale", val, defaultTemperatureScale, temperatureScaleInput));
        moistureScaleInput.onEndEdit.AddListener((val) => SaveFloat("MoistureScale", val, defaultMoistureScale, moistureScaleInput));

        treeToggle.onValueChanged.AddListener((isOn) => { PlayerPrefs.SetInt("GenerateTrees", isOn ? 1 : 0); PlayerPrefs.Save(); });
        rockToggle.onValueChanged.AddListener((isOn) => { PlayerPrefs.SetInt("GenerateRocks", isOn ? 1 : 0); PlayerPrefs.Save(); });
    }

    void SaveInt(string key, string val, int def, TMP_InputField field)
    {
        if (int.TryParse(val, out int result))
        {
            PlayerPrefs.SetInt(key, Mathf.Max(1, result));
            PlayerPrefs.Save();
        }
        else
        {
            field.text = PlayerPrefs.GetInt(key, def).ToString();
        }
    }

    void SaveFloat(string key, string val, float def, TMP_InputField field)
    {
        if (float.TryParse(val, out float result))
        {
            PlayerPrefs.SetFloat(key, result);
            PlayerPrefs.Save();
        }
        else
        {
            field.text = PlayerPrefs.GetFloat(key, def).ToString();
        }
    }

    public void ResetToDefaults()
    {
        chunksXInput.text = defaultChunksX.ToString();
        chunksZInput.text = defaultChunksZ.ToString();
        SaveInt("ChunksX", defaultChunksX.ToString(), defaultChunksX, chunksXInput);
        SaveInt("ChunksZ", defaultChunksZ.ToString(), defaultChunksZ, chunksZInput);

        treeToggle.isOn = defaultGenerateTrees;
        rockToggle.isOn = defaultGenerateRocks;
        PlayerPrefs.SetInt("GenerateTrees", defaultGenerateTrees ? 1 : 0);
        PlayerPrefs.SetInt("GenerateRocks", defaultGenerateRocks ? 1 : 0);

        heightMultiplierInput.text = defaultHeightMultiplier.ToString();
        noiseScaleInput.text = defaultNoiseScale.ToString();
        temperatureScaleInput.text = defaultTemperatureScale.ToString();
        moistureScaleInput.text = defaultMoistureScale.ToString();

        SaveFloat("HeightMultiplier", defaultHeightMultiplier.ToString(), defaultHeightMultiplier, heightMultiplierInput);
        SaveFloat("NoiseScale", defaultNoiseScale.ToString(), defaultNoiseScale, noiseScaleInput);
        SaveFloat("TemperatureScale", defaultTemperatureScale.ToString(), defaultTemperatureScale, temperatureScaleInput);
        SaveFloat("MoistureScale", defaultMoistureScale.ToString(), defaultMoistureScale, moistureScaleInput);

        PlayerPrefs.Save();
    }
}
