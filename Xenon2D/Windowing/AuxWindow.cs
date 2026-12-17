using System;
using System.Collections.Generic;
using System.Text;
using Xenon2D.Engine.Server;

namespace Xenon2D.Windowing
{
    public class AuxWindow : Window
    {
        public ServerManager pWSM = new();
        public AuxWindow(string title, int w, int h) : base(title, w, h)
        {
        }
        public Action OnTick = () => { };
        public Action OnCreate = () => { };
        public Action OnDestroy = () => { };
    }
}
