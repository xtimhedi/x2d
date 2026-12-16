using SDL;
using System;
using System.Collections.Generic;
using System.Text;
using Xenon2D.Engine.Server;
using Xenon2D.Windowing;
using Xenon2D.Servers;

namespace Xenon2D.Engine
{
    public unsafe class EngineInstance
    {
        public static ServerManager pServerManager = new();
        public static Window pMainWindow = new("Xenon", 800, 600);
        public void RunEngine()
        {
            pServerManager.AddServer(new RenderingServer());
            pMainWindow.thisRunning = true;
            while (pMainWindow.thisRunning)
            {
                SDL_Event e;
                while (SDL3.SDL_PollEvent(&e))
                {

                }
                pServerManager.TickAllServers();
            }
            pServerManager.CloseAllServers();
        }
    }
}
