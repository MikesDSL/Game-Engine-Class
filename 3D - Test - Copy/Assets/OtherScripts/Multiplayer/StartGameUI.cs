using System.Linq;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public class StartGameUI : MonoBehaviour
{
    public TMP_InputField hostIPAddress;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void OnStart()
    {
        if (hostIPAddress == null)
            return;

        if (hostIPAddress.text == "")
            OnStartHost();
        else
            OnStartClient();

        gameObject.SetActive(false);
    }

    void OnStartHost()
    {
        NetworkManager.Singleton.StartHost();
    }

    void OnStartClient()
    {
        UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        transport.ConnectionData.Address = hostIPAddress.text;
        NetworkManager.Singleton.StartClient();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
