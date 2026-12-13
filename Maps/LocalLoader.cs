using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Arcade.UI.SongSelect;
using BepInEx.Logging;
using Rhythm;
using UnityEngine;
using static Arcade.UI.SongSelect.ArcadeSongDatabase;

namespace UnbeatableWebsocket.Maps
{
    class LocalLoader
    {
        public static bool LoadBeatmapFromFile(string file, out BeatmapIndex.Song song)
        {
            if (!File.Exists(file))
            {
                Plugin.Logger.LogInfo( "Beatmap not found: " + file);
                song = null;
                return false;
            }

            // Read the beatmap file
            string contents = File.ReadAllText(file);


            Plugin.Logger.LogInfo("Check: " + contents.Substring(0, 20));

            Beatmap beatmap = ReadBeatmap(contents);

            Plugin.Logger.LogInfo("Parsed beatmap: " + beatmap.metadata.title);


            // Find audio file
            var basePath = Path.GetDirectoryName(file);
            var audioFilename = beatmap.general.audioFilename;
            var audioPath = FindAudioPath(basePath, audioFilename);
            
            beatmap.general.audioFilename = audioPath;
            
            // Find video (if any)
            string customVideoPath = null;
            customVideoPath = FindVideoPath(basePath);
            
            song = BeatmapIndex.Song.CreateCustomSong(beatmap, BeatmapIndex.defaultIndex.CategoriesByName["hidden"], file, null, customVideoPath);

            // Marker for IsScoreSaveable patch
            song.name += " (WebSocket)";
            
            string difficulty = "Star";
            // "filename" is only used for the difficulty fetching
            song.AddBeatmapToCustomSong(beatmap, file, difficulty);
            
            Plugin.Logger.LogInfo("Difficulties: " + string.Join(", ", song.Beatmaps.Select(b => b.Key + " (" + b.Value +  ")")));

            return true;
        }


        public static string FindAudioPath(string basePath, string audioFilename)
        {
            var audioPath = Path.Combine(basePath, audioFilename);
            // Check for audio file specified in metadata
            if (!File.Exists(audioPath))
            {
                // Check for audio file in the same directory as the beatmap
                audioFilename = Path.GetFileName(audioPath);
                audioPath = Path.Combine(basePath, audioFilename);
                if (!File.Exists(audioPath))
                {
                    // Check for potential audio.mp3 file
                    audioPath = Path.Combine(basePath, "audio.mp3");
                    if (!File.Exists(audioPath))
                    {
                        Plugin.Logger.LogInfo( "Audio file not found! Using EMPTY DIARY as fallback... :(");
                        audioPath = "EMPTY DIARY";
                    }
                }
            }

            return audioPath;
        }
        
        public static string FindVideoPath(string basePath)
        {
            string[] videoPaths = { "video.mp4", "video.webm" };

            foreach (var videoPath in videoPaths)
            {
                var fullVideoPath = Path.Combine(basePath, videoPath);
                if (File.Exists(fullVideoPath))
                {
                    return fullVideoPath;
                }
            }

            return null;
        }

        public static Beatmap ReadBeatmap(string contents)
        {
            Beatmap beatmap = ScriptableObject.CreateInstance<Beatmap>();
            BeatmapParserEngine beatmapParserEngine = new BeatmapParserEngine();
            beatmapParserEngine.ReadBeatmap(contents, ref beatmap);

            return beatmap;
        }
    }
}