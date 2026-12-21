using System.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace NPCFSM
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class NPCController : MonoBehaviour
    {
        [Header("Referencias")]
        [SerializeField] private Transform player;
        [SerializeField] private Transform[] patrolPoints;
        [SerializeField] private LayerMask obstacleMask;

        [Header("Detección")]
        [SerializeField, Min(0.1f)] private float detectionRadius = 5f;
        [SerializeField, Min(0.1f)] private float loseSightRadius = 7f;
        [SerializeField, Min(0.05f)] private float perceptionInterval = 0.15f;

        [Header("Movimiento")]
        [SerializeField, Min(0.1f)] private float patrolSpeed = 2f;
        [SerializeField, Min(0.1f)] private float chaseSpeed = 3.5f;
        [SerializeField, Min(0.1f)] private float returnSpeed = 2.5f;
        [SerializeField, Min(0.05f)] private float waypointTolerance = 0.2f;
        [SerializeField, Min(0f)] private float waitAtWaypoint = 0.5f;

        [Header("Búsqueda")]
        [SerializeField, Min(0.1f)] private float searchDuration = 4f;
        [SerializeField, Min(0.1f)] private float searchMoveSpeed = 2f;

        private NavMeshAgent agent;
        private Coroutine stateRoutine;
        private int patrolIndex;
        private Vector3 lastKnownPlayerPosition;
        private NPCState currentState = NPCState.Patrol;

        public NPCState CurrentState => currentState;
        public Transform Player => player;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();

            // Configuración necesaria para navegación sobre un NavMesh 2D.
            agent.updateRotation = false;
            agent.updateUpAxis = false;
            agent.speed = patrolSpeed;
            agent.stoppingDistance = waypointTolerance;
        }

        private void Start()
        {
            if (player == null)
            {
                GameObject foundPlayer = GameObject.FindGameObjectWithTag("Player");
                if (foundPlayer != null) player = foundPlayer.transform;
            }

            if (patrolPoints == null || patrolPoints.Length == 0)
                Debug.LogWarning("NPC: asigna al menos un punto de patrulla en el Inspector.", this);

            if (player == null)
                Debug.LogWarning("NPC: asigna el jugador o utiliza la etiqueta Player.", this);

            ChangeState(NPCState.Patrol);
        }

        public void ChangeState(NPCState newState)
        {
            if (currentState == newState && stateRoutine != null) return;

            if (stateRoutine != null)
                StopCoroutine(stateRoutine);

            currentState = newState;
            stateRoutine = StartCoroutine(RunState(newState));
        }

        private IEnumerator RunState(NPCState state)
        {
            switch (state)
            {
                case NPCState.Patrol:
                    yield return PatrolRoutine();
                    break;
                case NPCState.Chase:
                    yield return ChaseRoutine();
                    break;
                case NPCState.Search:
                    yield return SearchRoutine();
                    break;
                case NPCState.Return:
                    yield return ReturnRoutine();
                    break;
            }
        }

        private IEnumerator PatrolRoutine()
        {
            agent.speed = patrolSpeed;

            while (currentState == NPCState.Patrol)
            {
                if (CanSeePlayer(detectionRadius))
                {
                    lastKnownPlayerPosition = player.position;
                    ChangeState(NPCState.Chase);
                    yield break;
                }

                if (patrolPoints == null || patrolPoints.Length == 0)
                {
                    yield return new WaitForSeconds(perceptionInterval);
                    continue;
                }

                Transform target = patrolPoints[patrolIndex];
                if (target == null)
                {
                    patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
                    yield return null;
                    continue;
                }

                SetDestination(target.position);

                while (currentState == NPCState.Patrol &&
                       !HasReachedDestination() &&
                       !CanSeePlayer(detectionRadius))
                {
                    yield return new WaitForSeconds(perceptionInterval);
                }

                if (currentState != NPCState.Patrol) yield break;

                if (CanSeePlayer(detectionRadius))
                {
                    lastKnownPlayerPosition = player.position;
                    ChangeState(NPCState.Chase);
                    yield break;
                }

                yield return new WaitForSeconds(waitAtWaypoint);
                patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
            }
        }

        private IEnumerator ChaseRoutine()
        {
            agent.speed = chaseSpeed;

            while (currentState == NPCState.Chase)
            {
                if (player == null)
                {
                    ChangeState(NPCState.Search);
                    yield break;
                }

                if (CanSeePlayer(loseSightRadius))
                {
                    lastKnownPlayerPosition = player.position;
                    SetDestination(lastKnownPlayerPosition);
                }
                else
                {
                    lastKnownPlayerPosition = player.position;
                    ChangeState(NPCState.Search);
                    yield break;
                }

                yield return new WaitForSeconds(perceptionInterval);
            }
        }

        private IEnumerator SearchRoutine()
        {
            agent.speed = searchMoveSpeed;
            SetDestination(lastKnownPlayerPosition);

            // Primero alcanza la última posición conocida.
            while (currentState == NPCState.Search && !HasReachedDestination())
            {
                if (CanSeePlayer(detectionRadius))
                {
                    lastKnownPlayerPosition = player.position;
                    ChangeState(NPCState.Chase);
                    yield break;
                }
                yield return new WaitForSeconds(perceptionInterval);
            }

            // Después permanece buscando durante un tiempo limitado.
            float elapsed = 0f;
            while (currentState == NPCState.Search && elapsed < searchDuration)
            {
                if (CanSeePlayer(detectionRadius))
                {
                    lastKnownPlayerPosition = player.position;
                    ChangeState(NPCState.Chase);
                    yield break;
                }

                elapsed += perceptionInterval;
                yield return new WaitForSeconds(perceptionInterval);
            }

            if (currentState == NPCState.Search)
                ChangeState(NPCState.Return);
        }

        private IEnumerator ReturnRoutine()
        {
            agent.speed = returnSpeed;

            if (patrolPoints == null || patrolPoints.Length == 0)
            {
                ChangeState(NPCState.Patrol);
                yield break;
            }

            // Escoge el punto de patrulla más cercano a la posición actual.
            int nearestIndex = 0;
            float nearestDistance = float.MaxValue;

            for (int i = 0; i < patrolPoints.Length; i++)
            {
                if (patrolPoints[i] == null) continue;
                float distance = Vector2.Distance(transform.position, patrolPoints[i].position);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestIndex = i;
                }
            }

            patrolIndex = nearestIndex;
            Transform target = patrolPoints[patrolIndex];

            if (target != null) SetDestination(target.position);

            while (currentState == NPCState.Return && !HasReachedDestination())
            {
                if (CanSeePlayer(detectionRadius))
                {
                    lastKnownPlayerPosition = player.position;
                    ChangeState(NPCState.Chase);
                    yield break;
                }
                yield return new WaitForSeconds(perceptionInterval);
            }

            if (currentState == NPCState.Return)
                ChangeState(NPCState.Patrol);
        }

        private bool CanSeePlayer(float radius)
        {
            if (player == null) return false;

            Vector2 origin = transform.position;
            Vector2 target = player.position;
            if (Vector2.Distance(origin, target) > radius) return false;

            // Si se asigna una máscara de obstáculos, una pared bloquea la visión.
            if (obstacleMask.value != 0)
            {
                RaycastHit2D hit = Physics2D.Linecast(origin, target, obstacleMask);
                if (hit.collider != null) return false;
            }

            return true;
        }

        private void SetDestination(Vector3 destination)
        {
            if (agent != null && agent.enabled && agent.isOnNavMesh)
                agent.SetDestination(destination);
        }

        private bool HasReachedDestination()
        {
            if (agent == null || !agent.enabled || !agent.isOnNavMesh) return true;
            if (agent.pathPending) return false;
            return !agent.hasPath || agent.remainingDistance <= agent.stoppingDistance + waypointTolerance;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.8f, 0.1f, 0.25f);
            Gizmos.DrawWireSphere(transform.position, detectionRadius);
            Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.2f);
            Gizmos.DrawWireSphere(transform.position, loseSightRadius);

            if (patrolPoints == null) return;
            Gizmos.color = Color.cyan;
            for (int i = 0; i < patrolPoints.Length; i++)
            {
                if (patrolPoints[i] == null) continue;
                Gizmos.DrawSphere(patrolPoints[i].position, 0.08f);
                if (i + 1 < patrolPoints.Length && patrolPoints[i + 1] != null)
                    Gizmos.DrawLine(patrolPoints[i].position, patrolPoints[i + 1].position);
            }
        }
    }
}
