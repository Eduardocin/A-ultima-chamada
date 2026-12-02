using System;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace UltimaChamada.Tests
{
    // UI11: levels of the final mix, read from the WAV files. Music and ambience import as PCM, so the file is what
    // plays; the click imports as Vorbis with the normalize flag on, so it is also checked after the import.
    public class Ui11MixTests
    {
        private const string Audio = "Assets/Audio/";
        private const int Rate = 44100;

        // Mono 16-bit 44.1 kHz, as generate_placeholder_sfx.py writes.
        private static float[] Samples(string path)
        {
            var bytes = File.ReadAllBytes(Audio + path + ".wav");
            for (var at = 12; at + 8 <= bytes.Length;)
            {
                var id = Encoding.ASCII.GetString(bytes, at, 4);
                var size = BitConverter.ToInt32(bytes, at + 4);
                if (id == "fmt ")
                {
                    Assert.That(BitConverter.ToInt16(bytes, at + 10), Is.EqualTo(1), "mono");
                    Assert.That(BitConverter.ToInt32(bytes, at + 12), Is.EqualTo(Rate));
                    Assert.That(BitConverter.ToInt16(bytes, at + 22), Is.EqualTo(16), "bits");
                }
                if (id == "data")
                    return Enumerable.Range(0, size / 2).Select(i => BitConverter.ToInt16(bytes, at + 8 + i * 2) / 32768f).ToArray();
                at += 8 + size + size % 2;
            }
            throw new InvalidDataException(path + " has no data chunk.");
        }

        private static float Peak(float[] samples) => samples.Max(Math.Abs);
        private static double Decibels(float[] samples)
            => 10 * Math.Log10(samples.Average(s => (double)s * s));

        [TestCase("Ambience/AMB_cafe", -23.7)]
        [TestCase("Ambience/AMB_cafe_recovered", -23.2)]
        public void TheCafeAmbienceIsLoudEnough(string path, double expected)
        {
            var samples = Samples(path);
            Assert.That(Decibels(samples), Is.EqualTo(expected).Within(0.3));
            Assert.That(Peak(samples), Is.LessThan(0.99f), "No clipping.");
        }

        // The two crossfade in place: the recovered room is the same room plus sparse crackle, so most samples nearly match.
        [Test]
        public void BothCafeAmbiencesShareTheSameGain()
        {
            var room = Samples("Ambience/AMB_cafe");
            var recovered = Samples("Ambience/AMB_cafe_recovered");
            Assert.That(recovered.Length, Is.EqualTo(room.Length));
            double cross = 0, power = 0;
            for (var i = 0; i < room.Length; i++)
            {
                cross += room[i] * recovered[i];
                power += room[i] * room[i];
            }
            Assert.That(cross / power, Is.EqualTo(1.0).Within(0.03), "Gain of the room inside the recovered ambience.");
        }

        [Test]
        public void TheInteractionClickStandsOutOverTheMusic()
            => Assert.That(Peak(Samples("SFX/SFX_interact")), Is.EqualTo(0.58f).Within(0.02f));

        [Test]
        public void TheImportKeepsTheClickLevel()
        {
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Audio + "SFX/SFX_interact.wav");
            Assert.That(clip.LoadAudioData(), Is.True);
            var samples = new float[clip.samples * clip.channels];
            Assert.That(clip.GetData(samples, 0), Is.True);
            Assert.That(Peak(samples), Is.EqualTo(0.58f).Within(0.06f), "Vorbis may move the peak a little.");
        }

        [Test]
        public void TheGramophoneLoopsWithoutAJump()
        {
            var samples = Samples("Music/MUS_cafe_gramophone");
            Assert.That(samples.Length, Is.EqualTo(15 * Rate));
            Assert.That(Peak(samples), Is.EqualTo(0.8f).Within(0.01f));
            Assert.That(Math.Abs(samples[0] - samples[samples.Length - 1]), Is.LessThanOrEqualTo(0.02f));
        }
    }
}
