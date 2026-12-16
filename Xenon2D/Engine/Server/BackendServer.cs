using System;
using System.Collections.Generic;
using System.Text;

namespace Xenon2D.Engine.Server
{
    public class BackendServer
    {
        public virtual string Get_ServerName() => "null";
        public virtual string Get_ServerVersion() => "0.0.0";
        public virtual void ServerInit() { }
        public virtual void ServerClose() { }
        public virtual void ServerTick() { }
    }
}
