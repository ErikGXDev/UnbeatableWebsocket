using System.Collections.Generic;
using System.IO;
using Arcade.UI;
using Arcade.UI.SongSelect;
using BepInEx.Logging;
using Rhythm;
using static Arcade.UI.SongSelect.ArcadeSongDatabase;
using static Rhythm.BeatmapIndex;

namespace UnbeatableWebsocket.Maps
{
    public class LocalPlayer
    {
        
        // Main Entrypoint from command
        public static void PlayBeatmapFromFile(string filePath = "C:\\Users\\Anwender\\Downloads\\testmap.txt")
        {
             
            if (!LocalLoader.LoadBeatmapFromFile(filePath, out Song song))
            {
                Plugin.Logger.LogInfo("Beatmap not found: " + filePath);
                return;
            }

            LevelManager.LoadCustomArcadeLevel(song, "Star");

        }

    }
}
