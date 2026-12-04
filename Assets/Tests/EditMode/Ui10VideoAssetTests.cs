using NUnit.Framework;
using UnityEditor;
using UnityEngine.Video;

namespace UltimaChamada.Tests
{
    // UI10-CLIPS: the delivered videos import with their size, length and one sound track, under the same GUIDs.
    public class Ui10VideoAssetTests
    {
        [TestCase("VID_intro", "fd8a67aa95c624457ba3abb207c0532f", 59.3)]
        [TestCase("VID_memory_friendship", "87da1dd8da7b3447db7affcd57e30726", 20.1)]
        public void TheDeliveredVideoHasSoundAndItsFullLength(string name, string guid, double seconds)
        {
            var path = "Assets/Video/" + name + ".webm";
            var clip = AssetDatabase.LoadAssetAtPath<VideoClip>(path);
            Assert.That(clip, Is.Not.Null, path);
            Assert.That(AssetDatabase.AssetPathToGUID(path), Is.EqualTo(guid));
            Assert.That(clip.width, Is.EqualTo(1280u));
            Assert.That(clip.height, Is.EqualTo(720u));
            Assert.That(clip.length, Is.EqualTo(seconds).Within(0.2));
            Assert.That(clip.audioTrackCount, Is.EqualTo(1));
            Assert.That(clip.GetAudioChannelCount(0), Is.EqualTo(2));
        }
    }
}
