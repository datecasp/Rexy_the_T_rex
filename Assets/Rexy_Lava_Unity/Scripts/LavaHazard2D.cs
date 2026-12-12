using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class LavaHazard2D : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private bool useTagFilter = true;

    [Header("Gameplay")]
    [SerializeField, Min(0.1f)] private float exposureToKillSeconds = 2f;
    [SerializeField, Min(0.1f)] private float outsideSecondsPerExposureSecond = 3f;
    [SerializeField] private bool killPlayerOnTouch = true;

    [Tooltip("Se llama una sola vez al alcanzar el tiempo de exposición configurado.")]
    public UnityEvent onPlayerTouch = new UnityEvent();

    private float exposureTime;
    private bool playerWasKilled;
    private float lastLavaTouchTime = float.NegativeInfinity;

    private void OnDisable()
    {
        exposureTime = 0f;
        playerWasKilled = false;
        lastLavaTouchTime = float.NegativeInfinity;
    }

    private void Update()
    {
        if (playerWasKilled || exposureTime <= 0f)
            return;

        if (Time.time - lastLavaTouchTime > 0.15f)
        {
            exposureTime -= Time.unscaledDeltaTime / outsideSecondsPerExposureSecond;
            exposureTime = Mathf.Max(0f, exposureTime);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (IsPlayer(other))
            playerWasKilled = false;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (playerWasKilled || !IsPlayer(other))
            return;

        lastLavaTouchTime = Time.time;
        exposureTime += Time.deltaTime;

        if (exposureTime < exposureToKillSeconds)
            return;

        playerWasKilled = true;

        if (killPlayerOnTouch)
        {
            TrexController player = GetPlayer(other);
            if (player != null)
                player.Die();
        }

        onPlayerTouch.Invoke();
    }

    private bool IsPlayer(Collider2D other)
    {
        Transform root = other.attachedRigidbody
            ? other.attachedRigidbody.transform
            : other.transform;

        if (useTagFilter
            && !root.CompareTag(playerTag)
            && !other.CompareTag(playerTag))
            return false;

        return GetPlayerFromRoot(root, other) != null;
    }

    private TrexController GetPlayer(Collider2D other)
    {
        Transform root = other.attachedRigidbody
            ? other.attachedRigidbody.transform
            : other.transform;

        return GetPlayerFromRoot(root, other);
    }

    private TrexController GetPlayerFromRoot(Transform root, Collider2D other)
    {
        TrexController player = root.GetComponent<TrexController>();
        if (player == null)
            player = root.GetComponentInChildren<TrexController>();
        if (player == null)
            player = other.GetComponentInParent<TrexController>();

        return player;
    }

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }
}
