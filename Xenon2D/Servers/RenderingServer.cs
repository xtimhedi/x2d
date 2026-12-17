using SDL;
using System;
using System.Collections.Generic;
using System.Text;
using Xenon2D.Engine;
using Xenon2D.Engine.Server;
using Xenon2D.Windowing;

namespace Xenon2D.Servers
{
    public unsafe class RenderingServer : BackendServer
    {
        public SDL_Renderer* renderer;
        private Window pMainWindow;
        public RenderingServer(Window lMainWindow)
        {
            pMainWindow = lMainWindow;
        }
        public override string Get_ServerName()
        {
            return "rendering";
        }
        public override void ServerInit()
        {
            base.ServerInit();
            renderer = SDL3.SDL_CreateRenderer(pMainWindow.GM_Window, "");
        }
    }
}
