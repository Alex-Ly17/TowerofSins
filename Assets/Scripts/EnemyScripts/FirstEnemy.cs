using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

[RequireComponent(typeof(NavMeshAgent))]
public class FirstEnemy : MonoBehaviour
{
    public enum AIState { Patrol, Alert, Flee, Investigate }

    [Header("References")]
    [SerializeField] private Transform player;

    [Header("Wander Settings")]
    [SerializeField] public float wanderRadius = 10f;
    [SerializeField] private float minWanderDistance = 4f;
    [SerializeField] public float wanderSpeed = 2f;
    [SerializeField] public float minWaitTime = 1f;
    [SerializeField] public float maxWaitTime = 5f;
    [SerializeField] private float arrivalTolerance = 0.5f;

    [Header("Flee Behavior")]
    [SerializeField] private float fleeSpeed = 3.5f;
    [SerializeField] private float fleeTriggerDistance = 10f;
    [SerializeField] private float fleeStepDistance = 8f;
    [SerializeField] private float repathInterval = 0.2f;

    [Header("Detection & Visual Telegraphing")]
    [SerializeField] private float visionRange = 10f;
    [SerializeField] private float fieldOfView = 60f;
    [SerializeField] private float closeDetectRange = 2.5f;
    [SerializeField] private Image stateIndicator;
    [SerializeField] private LineRenderer losLine;

    [SerializeField] private float wallClearance = 1.2f;

    private static readonly float[] FleeAngles = { 0f, 60f, -60f, 120f, -120f };

    private NavMeshAgent agent;
    private Animator animator;
    private AIState state;
    private float timer;
    private float nextRepathTime;
    private bool canSeePlayer;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

        // Disable jumping (no Off-Mesh Links and exclude the Jump NavMesh area)
        agent.autoTraverseOffMeshLink = false;
        int jumpArea = NavMesh.GetAreaFromName("Jump");
        if (jumpArea >= 0) agent.areaMask &= ~(1 << jumpArea);

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }

        if (losLine == null) losLine = GetComponent<LineRenderer>();
        if (losLine != null)
        {
            losLine.useWorldSpace = true;
            losLine.positionCount = 2;
            losLine.enabled = false;
        }

        SetState(AIState.Patrol);
    }

    private void Update()
    {
        if (!agent.isOnNavMesh) return;

        canSeePlayer = CanSeePlayer();

        switch (state)
        {
            case AIState.Patrol: Patrol(); break;
            case AIState.Alert: Alert(); break;
            case AIState.Flee: Flee(); break;
            case AIState.Investigate: Investigate(); break;
        }
    }

    // Call from EnemyHealthManager when the NPC takes damage
    public void OnAttacked()
    {
        if (state == AIState.Flee)
        {
            timer = 0f;
            nextRepathTime = 0f;
        }
        else
        {
            SetState(AIState.Flee);
        }
    }

    private void SetState(AIState next)
    {
        state = next;
        timer = 0f;
        nextRepathTime = 0f;

        agent.isStopped = (state == AIState.Alert || state == AIState.Investigate);
        agent.speed = (state == AIState.Flee) ? fleeSpeed : wanderSpeed;

        if (animator != null) animator.SetBool("isRunning", state == AIState.Flee);

        if (state == AIState.Patrol)
        {
            PickWanderDestination();
            timer = Random.Range(minWaitTime, maxWaitTime);
        }
        else if (state == AIState.Flee)
        {
            PickFleeDestination();
        }
        else
        {
            agent.ResetPath();
        }

        UpdateStateColor();
    }

    private void Patrol()
    {
        if (canSeePlayer)
        {
            SetState(AIState.Alert);
            return;
        }

        float stopDist = Mathf.Max(agent.stoppingDistance, arrivalTolerance);
        bool arrived = !agent.pathPending && (!agent.hasPath || agent.remainingDistance <= stopDist);
        bool blockedPath = !agent.pathPending && agent.pathStatus != NavMeshPathStatus.PathComplete;

        if (arrived || blockedPath)
        {
            if (agent.hasPath) agent.ResetPath();

            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                PickWanderDestination();
                timer = Random.Range(minWaitTime, maxWaitTime);
            }
        }
    }

    private void Alert()
    {
        if (!canSeePlayer || player == null) { SetState(AIState.Patrol); return; }

        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 6f * Time.deltaTime);
    }

    private void Flee()
    {
        if (player == null) { SetState(AIState.Patrol); return; }

        timer += Time.deltaTime;
        float escapeDist = Mathf.Max(fleeTriggerDistance, visionRange + 1f);

        if (timer >= 2f && Vector3.Distance(transform.position, player.position) > escapeDist && !canSeePlayer)
        {
            SetState(AIState.Investigate);
            return;
        }

        if (Time.time >= nextRepathTime)
        {
            PickFleeDestination();
            nextRepathTime = Time.time + repathInterval;
        }
    }

    private void Investigate()
    {
        timer += Time.deltaTime;
        transform.Rotate(0f, Mathf.Sin(timer * 3f) * 90f * Time.deltaTime, 0f);
        if (canSeePlayer) { SetState(AIState.Flee); return; }
        if (timer >= 3f) SetState(AIState.Patrol);
    }

    private bool IsClearOfWalls(Vector3 point)
    {
        return !NavMesh.FindClosestEdge(point, out NavMeshHit edge, agent.areaMask)
               || edge.distance >= wallClearance;
    }

    private void PickWanderDestination()
    {
        float minDist = Mathf.Min(minWanderDistance, wanderRadius);
        Vector3 fallback = transform.position;
        bool hasFallback = false;

        for (int i = 0; i < 10; i++)
        {
            Vector2 dir = Random.insideUnitCircle.normalized;
            if (dir == Vector2.zero) dir = Vector2.right;

            Vector3 candidate = transform.position + new Vector3(dir.x, 0f, dir.y) * Random.Range(minDist, wanderRadius);
            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 2f, agent.areaMask))
            {
                if (IsClearOfWalls(hit.position))
                {
                    agent.SetDestination(hit.position);
                    return;
                }

                fallback = hit.position;
                hasFallback = true;
            }
        }

        if (hasFallback) agent.SetDestination(fallback);
    }

    private void PickFleeDestination()
    {
        Vector3 away = transform.position - player.position;
        away.y = 0f;
        away = away.sqrMagnitude > 0.001f ? away.normalized : transform.forward;

        Vector3 bestFallback = transform.position;
        float bestDist = -1f;

        foreach (float angle in FleeAngles)
        {
            Vector3 target = transform.position + Quaternion.Euler(0f, angle, 0f) * away * fleeStepDistance;
            if (!NavMesh.SamplePosition(target, out NavMeshHit hit, 2f, agent.areaMask)) continue;

            float distFromNpc = Vector3.Distance(transform.position, hit.position);
            float distFromPlayer = Vector3.Distance(hit.position, player.position);
            bool clearPath = !NavMesh.Raycast(transform.position, hit.position, out _, agent.areaMask);

            if (distFromNpc > 2f && clearPath && IsClearOfWalls(hit.position))
            {
                agent.SetDestination(hit.position);
                return;
            }

            if (distFromPlayer > bestDist)
            {
                bestDist = distFromPlayer;
                bestFallback = hit.position;
            }
        }

        if (bestDist > 0f) agent.SetDestination(bestFallback);
    }

    private bool CanSeePlayer()
    {
        if (player == null)
        {
            HideLosLine();
            return false;
        }

        Vector3 origin = transform.position + Vector3.up * 1.5f;
        Vector3 target = player.position + Vector3.up * 1.0f;
        Vector3 toPlayer = target - origin;
        float dist = toPlayer.magnitude;

        if (dist > visionRange)
        {
            HideLosLine();
            return false;
        }

        if (dist > closeDetectRange)
        {
            Vector3 flatDir = new Vector3(toPlayer.x, 0f, toPlayer.z);
            if (Vector3.Angle(transform.forward, flatDir) > fieldOfView * 0.5f)
            {
                HideLosLine();
                return false;
            }
        }

        Vector3 dir = toPlayer / Mathf.Max(dist, 0.001f);
        RaycastHit[] hits = Physics.RaycastAll(origin, dir, dist, ~0, QueryTriggerInteraction.Ignore);
        float closestDist = float.MaxValue;
        Transform closestHit = null;
        Vector3 hitPoint = target;

        for (int i = 0; i < hits.Length; i++)
        {
            Transform hitTransform = hits[i].transform;
            if (hitTransform == transform || hitTransform.IsChildOf(transform)) continue;

            if (hits[i].distance < closestDist)
            {
                closestDist = hits[i].distance;
                closestHit = hitTransform;
                hitPoint = hits[i].point;
            }
        }

        bool canSee = closestHit == null || closestHit == player || closestHit.IsChildOf(player);
        ShowLosLine(origin, hitPoint, canSee);
        return canSee;
    }

    private void ShowLosLine(Vector3 start, Vector3 end, bool canSee)
    {
        if (losLine == null) return;

        losLine.enabled = true;
        losLine.SetPosition(0, start);
        losLine.SetPosition(1, end);

        Color lineColor = canSee ? Color.green : Color.red;
        losLine.startColor = lineColor;
        losLine.endColor = lineColor;
    }

    private void HideLosLine()
    {
        if (losLine != null) losLine.enabled = false;
    }

    private Color GetStateColor()
    {
        return state switch
        {
            AIState.Patrol => Color.green,
            AIState.Alert => Color.yellow,
            AIState.Investigate => new Color(1f, 0.5f, 0f),
            AIState.Flee => Color.red,
            _ => Color.white
        };
    }

    private void UpdateStateColor()
    {
        if (stateIndicator != null)
        {
            stateIndicator.color = GetStateColor();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 origin = transform.position + Vector3.up * 1.5f;

        Gizmos.color = canSeePlayer ? Color.red : Color.cyan;
        Gizmos.DrawRay(origin, Quaternion.Euler(0f, -fieldOfView * 0.5f, 0f) * transform.forward * visionRange);
        Gizmos.DrawRay(origin, Quaternion.Euler(0f, fieldOfView * 0.5f, 0f) * transform.forward * visionRange);

        Gizmos.color = new Color(1f, 1f, 0f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, closeDetectRange);

        Gizmos.color = GetStateColor();
        Gizmos.DrawSphere(transform.position + Vector3.up * 2.4f, 0.2f);

        if (player != null)
        {
            Gizmos.color = canSeePlayer ? Color.green : Color.red;
            Gizmos.DrawLine(origin, player.position + Vector3.up * 1.0f);
        }
    }
}