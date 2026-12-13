using System;
using System.IO;
using System.Linq;
using System.Threading;
using UnbeatableWebsocket.Maps;
using WebSocketSharp;
using WebSocketSharp.Server;

namespace UnbeatableWebsocket.WebSocket
{
    public class ServerBehaviour : WebSocketBehavior
    {
        protected override void OnMessage(MessageEventArgs e)
        {
            Plugin.Logger.LogInfo("WebSocket message received: " + e.Data);
            var command = e.Data.Split(' ');
            if (command.Length == 0) {
                Send("ERROR Nothing sent");
                return;
            }
            switch (command[0]) {
                case "ping":
                    Send("pong");
                    break;
                case "play":
                    if (command.Length < 2)
                    {
                        Send("ERROR No song specified");
                        return;
                    }

                    var file = String.Join(" ", command.Skip(1));
                    Plugin.Logger.LogInfo("Command play: " + file);

                    if (!File.Exists(file))
                    {
                        Send("ERROR File not found");
                        return;
                    }

                    LocalPlayer.PlayBeatmapFromFile(file);

                    break;
                case "play_beatball":
                    if (command.Length < 2)
                    {
                        Send("ERROR No song specified");
                        return;
                    }

                    var file1 = String.Join(" ", command.Skip(1));
                    Plugin.Logger.LogInfo("Command play: " + file1);

                    if (!File.Exists(file1))
                    {
                        Send("ERROR File not found");
                        return;
                    }

                    //LocalBeatballPlayer.PlayBeatballFromFile(file1);

                    break;
            }

            Send("OK");
        }

    }

    public class Server
    {
        private static WebSocketServer _ws;
        private static Thread _serverThread;

        public static void Start()
        {
            _serverThread = new Thread(() =>
            {
                try
                {
                    _ws = new WebSocketServer(5080);
                    _ws.AddWebSocketService<ServerBehaviour>("/");
                    _ws.Start();

                    Plugin.Logger.LogInfo("WebSocket server started on ws://localhost:5080");

                    while (_ws.IsListening)
                    {
                        Thread.Sleep(1000);
                    }
                }
                catch (Exception e)
                {
                    Plugin.Logger.LogError("WebSocket server failed: " + e.Message);
                }
            })
            {
                IsBackground = true,
                Name = "UnbeatableWebsocketServer"
            };
            _serverThread.Start();
        }

        public static void Stop()
        {
            _ws?.Stop();
            if (_serverThread != null && _serverThread.IsAlive)
            {
                _serverThread.Join(5000);
            }
        }
    }
}
