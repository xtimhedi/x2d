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
        public ServerManager pServerManager = new();
        public AuxWindowManager pAuxWindowManager = new();
        public Window pMainWindow = new("Xenon", 800, 600);
        public void InitServers()
        {
            pServerManager.AddServer(new RenderingServer(pMainWindow));
        }
        public void RunEngine()
        {
            pMainWindow.thisRunning = true;
            while (pMainWindow.thisRunning)
            {
                SDL_Event e;
                while (SDL3.SDL_PollEvent(&e))
                {

                }
                pServerManager.TickAllServers();
                pAuxWindowManager.TickAllWindows();
            }
            pServerManager.CloseAllServers();
        }
    }
}
