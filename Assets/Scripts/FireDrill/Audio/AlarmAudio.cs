using UnityEngine;

namespace FireDrill
{
    /// <summary>Procedural audio generator for alternating alarm, fire crackle, and smoke cough.</summary>
    public class AlarmAudio : MonoBehaviour
    {
        const int SampleRate = 22050;

        AudioSource alarmSource;
        AudioSource crackleSource;
        AudioSource coughSource;
        float coughCooldown;

        void Awake()
        {
            alarmSource = gameObject.AddComponent<AudioSource>();
            alarmSource.clip = CreateAlarmClip();
            alarmSource.loop = true;
            alarmSource.playOnAwake = false;
            alarmSource.volume = 0.35f;

            crackleSource = gameObject.AddComponent<AudioSource>();
            crackleSource.clip = CreateCrackleClip();
            crackleSource.loop = true;
            crackleSource.playOnAwake = false;
            crackleSource.volume = 0.05f;

            coughSource = gameObject.AddComponent<AudioSource>();
            coughSource.clip = CreateCoughClip();
            coughSource.loop = false;
            coughSource.playOnAwake = false;
            coughSource.volume = 0.55f;
        }

        public void StartDrillAudio()
        {
            coughCooldown = 1.5f;
            if (!alarmSource.isPlaying) alarmSource.Play();
            if (!crackleSource.isPlaying) crackleSource.Play();
        }

        public void StopDrillAudio()
        {
            if (alarmSource != null && alarmSource.isPlaying) alarmSource.Stop();
            if (crackleSource != null && crackleSource.isPlaying) crackleSource.Stop();
        }

        public void UpdateDrillAudio(float distanceToFire, bool breathingSmoke, float dt)
        {
            if (crackleSource != null)
            {
                float proximity = Mathf.Clamp01(1f - (distanceToFire / 5.0f));
                crackleSource.volume = Mathf.Lerp(0.04f, 0.32f, proximity);
            }

            if (breathingSmoke)
            {
                coughCooldown -= dt;
                if (coughCooldown <= 0f)
                {
                    coughCooldown = 2.8f;
                    if (coughSource != null && coughSource.clip != null)
                    {
                        coughSource.PlayOneShot(coughSource.clip);
                    }
                }
            }
            else
            {
                coughCooldown = Mathf.Min(coughCooldown, 1.0f);
            }
        }

        static AudioClip CreateAlarmClip()
        {
            float halfDur = 0.4f;
            int halfSamples = Mathf.RoundToInt(SampleRate * halfDur);
            int totalSamples = halfSamples * 2;
            float[] data = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float freq = i < halfSamples ? 880f : 660f;
                float t = i / (float)SampleRate;
                int local = i % halfSamples;
                float env = Mathf.Min(1f, local / (SampleRate * 0.02f)) * Mathf.Min(1f, (halfSamples - local) / (SampleRate * 0.02f));
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.5f * env;
            }

            var clip = AudioClip.Create("ProceduralAlarm", totalSamples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static AudioClip CreateCrackleClip()
        {
            int samples = SampleRate * 2;
            float[] data = new float[samples];
            var rng = new System.Random(42);
            float lp = 0f;
            for (int i = 0; i < samples; i++)
            {
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp = lp * 0.85f + white * 0.15f;
                float pop = rng.NextDouble() < 0.004 ? 0.8f : 0.15f;
                data[i] = Mathf.Clamp(lp * pop, -1f, 1f);
            }

            var clip = AudioClip.Create("ProceduralCrackle", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static AudioClip CreateCoughClip()
        {
            int samples = Mathf.RoundToInt(SampleRate * 0.28f);
            float[] data = new float[samples];
            var rng = new System.Random(7);
            float lp = 0f;
            for (int i = 0; i < samples; i++)
            {
                float norm = i / (float)samples;
                float env = Mathf.Sin(Mathf.PI * norm);
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp = lp * 0.72f + white * 0.28f;
                data[i] = Mathf.Clamp(lp * env * 0.9f, -1f, 1f);
            }

            var clip = AudioClip.Create("ProceduralCough", samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
