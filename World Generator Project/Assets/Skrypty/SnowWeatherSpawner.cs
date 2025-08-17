using UnityEngine;

public class SnowWeatherSpawner : MonoBehaviour
{
    public GameObject snowPrefab;
    public float checkHeight = 50f;  // wysokość nad ziemią do spawnienia śniegu
    public float checkRadius = 10f;  // promień wokół pozycji, gdzie sprawdzamy biom
    public int samples = 5;  // ile próbek wokół pozycji sprawdzamy, by śnieg był bardziej rozłożony

    void Start()
    {
        SpawnSnowIfNeeded(transform.position);
    }

    void SpawnSnowIfNeeded(Vector3 centerPos)
    {
        for (int i = 0; i < samples; i++)
        {
            Vector3 samplePos = centerPos + new Vector3(
                Random.Range(-checkRadius, checkRadius),
                0,
                Random.Range(-checkRadius, checkRadius)
            );

            Color biomeColor = GetColorAtPosition(samplePos);

            if (IsSnowColor(biomeColor))
            {
                Vector3 spawnPos = samplePos + Vector3.up * checkHeight;
                Instantiate(snowPrefab, spawnPos, Quaternion.identity, transform);
            }
        }
    }

    Color GetBiomeColor(float temperature, float moisture)
    {
        if (temperature > 0.7f)
        {
            if (moisture > 0.6f) return new Color(0.1f, 0.5f, 0f);         // Tropikalny las
            else if (moisture > 0.3f) return new Color(0.9f, 0.8f, 0.3f);  // Sawanna
            else return new Color(0.95f, 0.85f, 0.4f);                     // Pustynia
        }
        else if (temperature > 0.4f)
        {
            if (moisture > 0.6f) return new Color(0.2f, 0.7f, 0.3f);       // Las umiarkowany
            else if (moisture > 0.3f) return new Color(0.6f, 0.8f, 0.4f);  // Trawy / stepy
            else return new Color(0.8f, 0.8f, 0.5f);                       // Półpustynia
        }
        else
        {
            if (moisture > 0.5f) return new Color(0.8f, 0.9f, 1f);         // Tundra
            else return new Color(1f, 1f, 1f);                             // Arktyczna pustynia (śnieg)
        }
    }

    float GetTemperature(Vector3 pos)
    {
        return Mathf.PerlinNoise(pos.x * 0.01f, pos.z * 0.01f);
    }

    float GetMoisture(Vector3 pos)
    {
        return Mathf.PerlinNoise((pos.x + 1000f) * 0.01f, (pos.z + 1000f) * 0.01f);
    }

    Color GetColorAtPosition(Vector3 pos)
    {
        float temp = GetTemperature(pos);
        float moisture = GetMoisture(pos);
        return GetBiomeColor(temp, moisture);
    }

    bool IsSnowColor(Color col)
    {
        return (col.r > 0.95f && col.g > 0.95f && col.b > 0.95f);
    }
}
