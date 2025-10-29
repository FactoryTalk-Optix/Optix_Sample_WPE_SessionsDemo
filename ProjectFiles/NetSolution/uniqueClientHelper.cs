#region Using directives
using System.Collections.Generic;
using FTOptix.HMIProject;
using FTOptix.NetLogic;
using UAManagedCore;
#endregion

public class uniqueClientHelper : BaseNetLogic
{
    public override void Start()
    {
        // Insert code to be executed when the user-defined logic is started
    }

    public override void Stop()
    {
        // Insert code to be executed when the user-defined logic is stopped
    }

    [ExportMethod]
    public void addClientsIP()
    {
        const int MaxClients = 3;

        var wpe = Project.Current.Get("UI/WebPresentationEngine");
        if(wpe == null) return;

        var wpeSessions = wpe.Get("Sessions");
        if(wpeSessions == null) return;


        for(int k = 1; k <= MaxClients; k++)
        {
            Project.Current.GetVariable($"Model/SessionOrganization/webClientsOrganization/keys/webClient{k}").Value = $"emptySlot{k}";
        }

        var ipAddresses = new List<string>();

        foreach(var wpeSession in wpeSessions.Children)
        {
            var wpeIPAddress = wpeSession.GetVariable("IpAddress");
            if(wpeIPAddress == null) continue;

            if(wpeIPAddress?.Value?.Value is string ipAddress && !string.IsNullOrWhiteSpace(ipAddress))
            {

                if(!ipAddresses.Contains(ipAddress))
                    ipAddresses.Add(ipAddress);

                if(ipAddresses.Count == MaxClients) break;

            }
        }

        for(int i = 0; i < ipAddresses.Count && i < MaxClients; i++)
        {
            var slot = Project.Current.GetVariable($"Model/SessionOrganization/webClientsOrganization/keys/webClient{i + 1}");
            if(slot != null)
                slot.Value = ipAddresses[i];
        }

    }
}
