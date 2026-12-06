using UnityEngine;

public class Respawner : MonoBehaviour
{
    [SerializeField]
    public bool forceAttack = false;
    private void OnTriggerEnter(Collider other)
    {
        if (other != null && other.gameObject != null)
        {
            PlayerController pc = other.gameObject.GetComponent<PlayerController>();
            if (pc != null)
            {
                pc.RespawnPlayer(forceAttack);
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other != null && other.gameObject != null)
        {
            PlayerController pc = other.gameObject.GetComponent<PlayerController>();
            if (pc != null)
            {
                pc.RespawnPlayer(forceAttack);
            }
        }
    }
}
