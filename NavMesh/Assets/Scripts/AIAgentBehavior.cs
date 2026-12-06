using UnityEngine;

public class AIAgentBehavior : MonoBehaviour
{
    enum BehaviorState
    {
        Wander,
        Seek
    }
    enum PatrolType
    {
        Random,
        Range,
        Targetter,
    }
    public class WanderData
    {
        public float minUpdateTime = 10.0f;
        public float maxUpdateTime = 20.0f;
        public float moveRange = 30.0f;
        //update data
        public Waypoint currentWaypoint = null;
        public float updateTime = 0.0f;
        public Vector3 centerPoint = Vector3.zero;
        public Vector3 currentTarget = Vector3.zero;
    }
    public class SeekData
    {
        public float maxSearchTime = 10.0f;
        //update data
        public float searchTime = 20.0f;
        public Vector3 targetPosition = Vector3.zero;
    }
    [SerializeField]
    private PatrolType patrolType = PatrolType.Random;

    private AIAgent aiAgent = null;
    private AiAgentPerception aiPerception = null;
    private BehaviorState state = BehaviorState.Wander;
    private WanderData wanderData = new WanderData();
    private SeekData seekData = new SeekData();

    private void Awake()
    {
        aiAgent = GetComponent<AIAgent>();
        aiPerception = GetComponent<AiAgentPerception>();
    }
    private void Start()
    {
        if (patrolType == PatrolType.Targetter)
            StartSeekState();
        else
            StartWanderState();
    }
    void Update()
    {
        switch (state)
        {
            case BehaviorState.Wander:
                UpdateWanderState();
                break;
            case BehaviorState.Seek:
                UpdateSeekState();
                break;
            default:
                break;
        }
    }
    private void StartWanderState()
    {
        Waypoint waypoint = null;
        if (patrolType == PatrolType.Random || wanderData.currentWaypoint == null)
        {
            waypoint = WaypointManager.Instance.GetRandomInRange(transform.position, 20.0f);
        }
        else
        {
            waypoint = wanderData.currentWaypoint.GetNonRepeatingWaypoint(aiAgent.transform.forward);
            if (waypoint == null)
            {
                waypoint = WaypointManager.Instance.GetCloserWaypoint(transform.position);
            }
        }
        wanderData.currentWaypoint = waypoint;
        wanderData.currentTarget = waypoint.transform.position;
        wanderData.updateTime = Random.Range(wanderData.minUpdateTime, wanderData.maxUpdateTime);
        aiAgent.SetDestination(wanderData.currentTarget);
        state = BehaviorState.Wander;
    }
    private void UpdateWanderState()
    {
        if (aiPerception.CanSeeTarget() && patrolType == PatrolType.Range)
        {
            wanderData.currentWaypoint = null;
            StartSeekState();
            return;
        }
        wanderData.updateTime -= Time.deltaTime;
        if (wanderData.updateTime<= 0.0f || Vector3.SqrMagnitude(transform.position - wanderData.currentTarget) < 3.0f)
        {
            StartWanderState();
        }
    }
    private void StartSeekState()
    {
        seekData.targetPosition = aiPerception.GetTargetPosition();
        aiAgent.SetDestination(seekData.targetPosition);
        state = BehaviorState.Seek;
    }
    private void UpdateSeekState()
    {
        if (patrolType == PatrolType.Targetter)
        {
                aiAgent.SetDestination(aiPerception.GetExactTargetPosition());
            return;
        }

        if (!aiPerception.CanSeeTarget())
        {
            seekData.searchTime -= Time.deltaTime;
            if (seekData.searchTime <= 0.0f)
            {
                StartWanderState();
                return;
            }
        }
        else
        {
            seekData.searchTime = seekData.maxSearchTime;
            seekData.targetPosition = aiPerception.GetTargetPosition();
        }
        aiAgent.SetDestination(seekData.targetPosition);
    }
}
