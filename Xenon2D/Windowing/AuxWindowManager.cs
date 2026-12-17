using System;
using System.Collections.Generic;
using System.Text;

namespace Xenon2D.Windowing
{
    public class AuxWindowManager
    {
        public List<AuxWindow> pAuxWindows = new();
        public void TickAllWindows()
        {
            foreach (AuxWindow lAuxWindow in pAuxWindows)
            {
                if (lAuxWindow.thisRunning)
                {
                    lAuxWindow?.OnTick?.Invoke();
                    lAuxWindow?.pWSM?.TickAllServers();
                }
            }
        }
        public void AddWindow(AuxWindow lAuxWindow)
        {
            pAuxWindows.Add(lAuxWindow);
            lAuxWindow?.OnCreate?.Invoke();
        }
        public void RemoveWindow(AuxWindow lAuxWindow)
        {
            pAuxWindows.Remove(lAuxWindow);
            lAuxWindow?.OnDestroy?.Invoke();
        }
    }
}
