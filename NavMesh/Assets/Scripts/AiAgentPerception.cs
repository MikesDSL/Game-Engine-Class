using UnityEngine;

public class AiAgentPerception : MonoBehaviour
{
    [SerializeField]
    private GameObject target = null;
    [SerializeField]
    private float viewDistance = 30.0f;
    [SerializeField]
    private float scanRate = 0.25f;

    private float nextScanTime = 0.0f;
    private bool canSeeTarget = false;
    private bool targetHidden = false;
    private Vector3 lastSeenPosition = Vector3.zero;

    private void Update()
    {
        if (target != null)
        {
            nextScanTime += Time.deltaTime;
            if (nextScanTime > scanRate) { return; }
            nextScanTime = 0.0f;
            canSeeTarget = false;
            Vector3 startPos = transform.position;
            Vector3 targetPos = target.transform.position;
            startPos.y += 0.5f;
            Vector3 dir = Vector3.Normalize(targetPos - startPos);
            startPos += dir * 1.0f;
            RaycastHit hitInfo;
            if (Physics.Raycast(startPos, dir, out hitInfo, viewDistance))
            {
                targetHidden = !target.GetComponent<CapsuleCollider>().enabled;
                if (hitInfo.collider != null && hitInfo.collider.gameObject == target && Vector3.Dot(dir, transform.forward) > 0.0f)
                {
                    canSeeTarget = true;
                    lastSeenPosition = target.transform.position;
                    Debug.DrawLine(startPos, hitInfo.point, Color.green, 1.0f);
                }
                else
                {
                    Debug.DrawLine(transform.position, hitInfo.point, Color.red, 1.0f);
                }
            }
            else
            {
                Debug.DrawLine(startPos, startPos + dir * viewDistance, Color.red, 1.0f);
            }
        }
    }
    public bool CanSeeTarget()
    {
        return canSeeTarget;
    }
    public Vector3 GetTargetPosition()
    {
        return lastSeenPosition;
    }
    public Vector3 GetExactTargetPosition()
    {
        return target.transform.position;
    }
    public bool IsTargetHidden()
    {
        return targetHidden;
    }
}
