using System.Linq;
using NUnit.Framework;
using UltimaChamada.Investigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Video;

namespace UltimaChamada.Tests
{
    // UI14-CLIPS and UI14-WIRE: Theo's Música and final videos import with sound and their full length,
    // and the Cafeteria and the Tower each present their memory with their own video.
    public class Ui14VideoTests
    {
        [TearDown]
        public void CloseScene() => EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        [TestCase("VID_memory_music", 20.29)]
        [TestCase("VID_memory_final", 28.58)]
        public void TheDeliveredVideoHasSoundAndItsFullLength(string name, double seconds)
        {
            var path = "Assets/Video/" + name + ".webm";
            var clip = AssetDatabase.LoadAssetAtPath<VideoClip>(path);
            Assert.That(clip, Is.Not.Null, path);
            Assert.That(clip.width, Is.EqualTo(1280u));
            Assert.That(clip.height, Is.EqualTo(720u));
            Assert.That(clip.length, Is.EqualTo(seconds).Within(0.2));
            Assert.That(clip.audioTrackCount, Is.EqualTo(1));
            Assert.That(clip.GetAudioChannelCount(0), Is.EqualTo(2));
        }

        [TestCase("Assets/Scenes/Cafeteria.unity", "music", "VID_memory_music")]
        [TestCase("Assets/Scenes/Tower.unity", "memory_tower", "VID_memory_final")]
        public void TheSceneShowsItsMemoryWithItsVideo(string scenePath, string memoryId, string video)
        {
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            var flows = Object.FindObjectsByType<MemoryPresentation>(FindObjectsInactive.Include);
            Assert.That(flows.Length, Is.EqualTo(1), scenePath);
            var settings = new SerializedObject(flows[0]);
            Assert.That(((MemoryData)settings.FindProperty("memory").objectReferenceValue).Id, Is.EqualTo(memoryId));
            var clip = settings.FindProperty("video").objectReferenceValue;
            Assert.That(clip, Is.Not.Null, "No video on " + scenePath);
            Assert.That(clip.name, Is.EqualTo(video));
        }
    }
}
