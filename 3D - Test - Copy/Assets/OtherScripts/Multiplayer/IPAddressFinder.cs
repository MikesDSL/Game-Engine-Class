using System.Net;
using System.Net.NetworkInformation;
using UnityEngine;

public static class IPAddressFinder
{
    public static string GetLocalIPAddress()
    {
        if (!NetworkInterface.GetIsNetworkAvailable())
            return "No Network Available.";

        var host = Dns.GetHostEntry(Dns.GetHostName());

        foreach (var ip in host.AddressList)
        {
            if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                return ip.ToString();
        }

        return "Local IP Not Found.";
    }
}
