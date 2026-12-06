using TMPro;
using Unity.Netcode;
using UnityEngine;

public class HostUI : MonoBehaviour
{
    public TMP_Text ipAddress = null;

    bool isHostConnected = false;

    private void Update()
    {
        if (isHostConnected != NetworkManager.Singleton.IsHost)
        {
            isHostConnected = NetworkManager.Singleton.IsHost;
            if (isHostConnected)
                ipAddress.text = IPAddressFinder.GetLocalIPAddress();
            else
                ipAddress.text = "...";
        }
    }
}
