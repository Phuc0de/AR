using System;
using System.IO;
using UnityEngine;

namespace FireDrill
{
    [Serializable]
    public class TuningConfig
    {
        public float smokeStartFactor = 1.05f;
        public float smokeEndFactor = 0.70f;
        public float smokeDescentSeconds = 40.0f;
        public float airDepletionSeconds = 12.0f;
        public float airRefillRatio = 0.17f;
        public float fireRadiusStart = 1.0f;
        public float fireRadiusEnd = 1.8f;
        public float fireSpreadSeconds = 60.0f;
        public float fireCoreRadius = 0.5f;
        public float countdownSeconds = 3.0f;
        public float assemblyHoldSeconds = 3.0f;
        public float timeoutSeconds = 180.0f;
        public float passScore = 70.0f;
        public float star3Score = 90.0f;
        public float star2Score = 80.0f;
        public float star1Score = 70.0f;
        public float hazardRearmMargin = 0.15f;
        public float scoreBase = 100.0f;
        public float scoreHazardPenalty = 10.0f;
        public float scoreWrongActionPenalty = 10.0f;
        public float scoreTimePenaltyPerSecond = 0.5f;
        public float scoreTimeGraceSeconds = 90.0f;
        public float minRoomLength = 3.0f;
        public float maxRoomLength = 8.0f;
        public float minStandingHeight = 1.0f;
        public float maxStandingHeight = 2.0f;
        public float scaleReferenceLength = 5.0f;
        public float minRadiusScale = 0.7f;
        public float maxRadiusScale = 1.4f;
        public float pathSampleInterval = 0.25f;
    }

    [Serializable]
    public class ScenarioItemData
    {
        public string id;
        public string label;
        public string kind;
        public float u;
        public float v;
        public float extraForwardMeters;
        public float radius;
    }

    [Serializable]
    public class ScenarioDefinition
    {
        public string id;
        public string title;
        public string description;
        public bool enabled;
        public ScenarioItemData[] items;
    }

    [Serializable]
    public class DebriefQuestionData
    {
        public string question;
        public string[] options;
        public int correctIndex;
    }

    [Serializable]
    public class ScenarioDatabase
    {
        public TuningConfig tuning = new TuningConfig();
        public ScenarioDefinition[] scenarios = Array.Empty<ScenarioDefinition>();
        public DebriefQuestionData[] debriefQuestions = Array.Empty<DebriefQuestionData>();
    }

    /// <summary>Loads scenario definitions and tuning configuration from JSON.</summary>
    public static class ScenarioLoader
    {
        public static ScenarioDatabase LoadFromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return new ScenarioDatabase();
            }

            var db = JsonUtility.FromJson<ScenarioDatabase>(json);
            if (db == null)
            {
                return new ScenarioDatabase();
            }

            if (db.tuning == null) db.tuning = new TuningConfig();
            if (db.scenarios == null) db.scenarios = Array.Empty<ScenarioDefinition>();
            if (db.debriefQuestions == null) db.debriefQuestions = Array.Empty<DebriefQuestionData>();
            return db;
        }

        public static ScenarioDatabase Load(TextAsset jsonAsset, string fallbackPath = "Assets/Data/scenarios.json")
        {
            if (jsonAsset != null && !string.IsNullOrWhiteSpace(jsonAsset.text))
            {
                return LoadFromJson(jsonAsset.text);
            }

            if (!string.IsNullOrEmpty(fallbackPath) && File.Exists(fallbackPath))
            {
                return LoadFromJson(File.ReadAllText(fallbackPath));
            }

            return new ScenarioDatabase();
        }
    }
}
