using System;
using System.Collections.Generic;

namespace Xenon2D.Engine.Server
{
    public class ServerManager
    {
        private readonly Dictionary<string, BackendServer> _servers = new();

        public bool AddServer(BackendServer server)
        {
            if (server == null) throw new ArgumentNullException(nameof(server));

            string serverName = server.Get_ServerName();
            if (_servers.ContainsKey(serverName))
            {
                Console.WriteLine("[ERROR] The AddServer(BackendServer server) overload is only used if you want one instance of a server.\nFor multiple, use the AddServer(BackendServer server, string name) overload");
                return false;
            }

            server.ServerInit();
            _servers.Add(serverName, server);
            return true;
        }
        public bool AddServer(BackendServer server, string name)
        {
            if (server == null) throw new ArgumentNullException(nameof(server));
            server.ServerInit();
            _servers.Add(name, server);
            return true;
        }

        public bool RemoveServer(string serverId)
        {
            if (_servers.Remove(serverId, out BackendServer? instanceToRemove))
            {
                instanceToRemove.ServerClose();
                return true;
            }
            return false;
        }

        public void TickServer(string serverId)
        {
            if (_servers.TryGetValue(serverId, out BackendServer? server))
            {
                server.ServerTick();
            }
        }

        public void TickAllServers()
        {
            foreach (BackendServer server in new List<BackendServer>(_servers.Values))
            {
                server.ServerTick();
            }
        }

        public void CloseAllServers()
        {
            foreach (BackendServer server in _servers.Values)
            {
                server.ServerClose();
            }
            _servers.Clear();
        }

        public IReadOnlyDictionary<string, BackendServer> GetServers() => _servers;
    }
}
