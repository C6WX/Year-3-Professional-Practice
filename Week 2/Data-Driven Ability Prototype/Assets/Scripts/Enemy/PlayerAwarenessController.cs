using UnityEngine;

public class PlayerAwarenessController : MonoBehaviour
{
    public bool AwareOfPlayer { get; private set; }
    public Vector2 DirectionToPlayer { get; private set; }

    [SerializeField] private float playerAwarenessDistance = 10f;

    private Transform _player;

    private void Awake()
    {
        Player player = FindAnyObjectByType<Player>();
        if (player != null)
        {
            _player = player.transform;
        }
    }

    private void Update()
    {
        if (_player == null)
        {
            AwareOfPlayer = false;
            DirectionToPlayer = Vector2.zero;
            return;
        }

        Vector3 offset = _player.position - transform.position;
        Vector2 enemyToPlayerVector = new Vector2(offset.x, offset.z);

        DirectionToPlayer = enemyToPlayerVector.normalized;
        AwareOfPlayer = enemyToPlayerVector.sqrMagnitude <= playerAwarenessDistance * playerAwarenessDistance;
    }
}