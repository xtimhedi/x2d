using SDL;
using System;
using System.Collections.Generic;
using System.Text;
using Xenon2D.Engine;
using Xenon2D.Engine.Server;

namespace Xenon2D.Servers
{
    public unsafe class RenderingServer : BackendServer
    {
        public SDL_Renderer* renderer;
        public override string Get_ServerName()
        {
            return "rendering";
        }
        public override void ServerInit()
        {
            base.ServerInit();
            renderer = SDL3.SDL_CreateRenderer(EngineInstance.pMainWindow.GM_Window, "");
        }
    }
}
