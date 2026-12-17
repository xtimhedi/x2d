using Xenon2D;
using Xenon2D.Engine;
using Xenon2D.Engine.Server;
using Xenon2D.Servers;
using Xenon2D.TestApplication;
using Xenon2D.Windowing;

EngineInstance pMainEngine = new();

pMainEngine.InitServers();


GameServer pGameServer = new((RenderingServer)pMainEngine.pServerManager.GetServers()["rendering"]);
pMainEngine.pServerManager.AddServer(pGameServer);


pMainEngine.RunEngine();