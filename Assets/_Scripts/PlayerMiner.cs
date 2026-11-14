using UnityEngine;

public class PlayerMiner : MonoBehaviour
{
    [Header("Configuración de Minado")]
    [SerializeField] LayerMask blockLayer;
    [SerializeField] int damage = 1;
    [SerializeField] float timeBetweenHits = 1f;
    [SerializeField] float contactDistance = 0.15f;  // Hueco máximo para considerar que hay contacto

    Camera mainCamera;
    PlayerEnergy energy;
    Collider playerCollider;

    Block targetBlock;
    float nextHitTime;

    void Awake()
    {
        mainCamera = Camera.main;
        energy = GetComponent<PlayerEnergy>();
        playerCollider = GetComponent<Collider>();
    }

    void Update()
    {
        if (energy.IsDepleted) return;

        // Pica solo con el click izquierdo sobre un bloque
        // Mantener pulsado = seguir picando el bloque bajo el ratón
        bool isHeld = Input.GetMouseButton(0);
        if (isHeld)
        {
            targetBlock = GetBlockUnderMouse();
        }

        if (targetBlock == null) return;

        // Sin contacto: se ignora el clic, el jugador no se mueve
        if (!CanHit(targetBlock))
        {
            targetBlock = null;
            return;
        }

        // En contacto: golpea si el cooldown lo permite (si no, el golpe queda en espera)
        if (Time.time >= nextHitTime)
        {
            Hit();
            if (!isHeld) targetBlock = null;
        }
    }

    void Hit()
    {
        nextHitTime = Time.time + timeBetweenHits;

        targetBlock.TakeHit(damage);
        energy.SpendEnergy();
    }

    Block GetBlockUnderMouse()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, blockLayer)) return null;

        return hit.collider.GetComponentInParent<Block>();
    }

    // Línea recta (horizontal o vertical) hasta el bloque, sin otro bloque en medio
    bool CanHit(Block target)
    {
        Bounds bounds = playerCollider.bounds;

        // Centro real del bloque (no depende de dónde esté el pivote del prefab)
        Collider targetCollider = target.GetComponentInChildren<Collider>();
        Vector3 targetCenter = targetCollider != null
            ? targetCollider.bounds.center
            : target.transform.position;

        Vector3 delta = targetCenter - bounds.center;

        bool isHorizontal = Mathf.Abs(delta.x) >= Mathf.Abs(delta.y);

        Vector3 direction = isHorizontal
            ? new Vector3(Mathf.Sign(delta.x), 0f, 0f)
            : new Vector3(0f, Mathf.Sign(delta.y), 0f);

        float halfSize = isHorizontal ? bounds.extents.x : bounds.extents.y;
        float maxDistance = halfSize + contactDistance;

        // Se dibuja siempre, para ver hacia dónde sale el rayo
        Debug.DrawRay(bounds.center, direction * maxDistance, Color.red, 1f);

        if (!Physics.Raycast(bounds.center, direction, out RaycastHit hit, maxDistance, blockLayer))
            return false;

        return hit.collider.GetComponentInParent<Block>() == target;
    }
}
