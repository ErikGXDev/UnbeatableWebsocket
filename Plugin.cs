using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnbeatableWebsocket.Maps;

namespace UnbeatableWebsocket;

[BepInPlugin("erikg.unbeatable.ws", "Unbeatable Websocket", "0.5.0")]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;

    private void Awake()
    {
        // Plugin startup logic
        Logger = base.Logger;
        Logger.LogInfo($"Plugin UnbeatableWebsocket is loaded!");
        

        Harmony harmony = new Harmony("erikg.unbeatable.ws");

        harmony.PatchAll(typeof(LocalPlayerPatch));

        WebSocket.Server.Start();
    }

    private void OnDestroy()
    {
        WebSocket.Server.Stop();
    }
}