using SDL;
using System;
using System.Collections.Generic;
using System.Text;
using Xenon2D.Engine.Server;
using Xenon2D.Servers;
using static SDL.SDL3;

namespace Xenon2D.TestApplication
{
    public unsafe class AuxWindowServer : BackendServer
    {
        private RenderingServer pRenderingServer;
        public AuxWindowServer(RenderingServer lRenderingServer)
        {
            pRenderingServer = lRenderingServer;
        }
        public override string Get_ServerName()
        {
            return "auxwindow";
        }
        public override void ServerTick()
        {
            SDL_SetRenderDrawColor(pRenderingServer.renderer, 255, 0, 0, 255);
            SDL_RenderClear(pRenderingServer.renderer);

            SDL_RenderPresent(pRenderingServer.renderer);
        }
    }
}
