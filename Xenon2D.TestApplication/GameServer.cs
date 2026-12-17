using SDL;
using System;
using System.Collections.Generic;
using System.Text;
using Xenon2D.Engine.Server;
using Xenon2D.Servers;
using static SDL.SDL3;
namespace Xenon2D.TestApplication
{
    public unsafe class GameServer : BackendServer
    {
        private RenderingServer pRenderingServer;
        public GameServer(RenderingServer lRenderingServer)
        {
            pRenderingServer = lRenderingServer;
        }
        public override string Get_ServerName()
        {
            return "game";
        }
        public override void ServerTick()
        {
            base.ServerTick();
            SDL_SetRenderDrawColor(pRenderingServer.renderer, 255, 0, 0, 255);
            SDL_RenderClear(pRenderingServer.renderer);

            SDL_RenderPresent(pRenderingServer.renderer);
        }
    }
}
