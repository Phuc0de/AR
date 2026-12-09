using System;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace FireDrill
{
    /// <summary>Writes drill and debrief results to drill_log.csv using UTF-8 and invariant culture.</summary>
    public static class DrillLogger
    {
        const string Header = "time,scenario,result,seconds,score,hazard_contacts,min_air,stars,fps_avg,fps_min,quiz_correct,quiz_total";

        public static string DefaultLogPath => Path.Combine(Application.persistentDataPath, "drill_log.csv");

        public static void Append(
            string scenarioId,
            DrillResultData result,
            int quizCorrect,
            int quizTotal,
            string customPath = null)
        {
            string path = string.IsNullOrEmpty(customPath) ? DefaultLogPath : customPath;
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            bool writeHeader = !File.Exists(path);
            string timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
            string resultLabel = result.passed
                ? "pass"
                : "fail:" + SanitizeCsv(result.failReason);

            string line = string.Format(
                CultureInfo.InvariantCulture,
                "{0},{1},{2},{3:F2},{4:F1},{5},{6:F2},{7},{8:F1},{9:F1},{10},{11}",
                timestamp,
                SanitizeCsv(scenarioId),
                resultLabel,
                result.elapsedSeconds,
                result.score,
                result.hazardContacts,
                result.minAir,
                result.stars,
                result.fpsAvg,
                result.fpsMin,
                quizCorrect,
                quizTotal);

            using (var writer = new StreamWriter(path, true, new UTF8Encoding(false)))
            {
                if (writeHeader)
                {
                    writer.WriteLine(Header);
                }
                writer.WriteLine(line);
            }
        }

        static string SanitizeCsv(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Replace(",", ";").Replace("\r", " ").Replace("\n", " ");
        }
    }
}
