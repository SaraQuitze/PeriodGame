using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    float speed = 7f;
    CharacterController cc;
    public RandomScale playerScaler;
    private AnimController animController;
    public float rotationSpeed = 10f;

    [Header("PickUp")]
    public float pickUpRange = 5f;
    public float pickUpAngle = 60f;
    public CollectedPaperUI collectedPaperUI;

    private bool hasPaper = false;
    private GameObject heldPaper = null;


    private void Awake()
    {
        cc = GetComponent<CharacterController>();
        animController = GetComponentInChildren<AnimController>();
        if (animController == null)
            Debug.LogWarning("AnimController no encontrado en los hijos del Player. Añade el componente AnimController al avatar (hijo).");
        
        if (collectedPaperUI == null)
        {
            collectedPaperUI = FindObjectOfType<CollectedPaperUI>();
            if (collectedPaperUI == null)
            {
                var all = Resources.FindObjectsOfTypeAll<CollectedPaperUI>();
                if (all != null && all.Length > 0)
                    collectedPaperUI = all[0];
            }
        }

        if (collectedPaperUI == null)
            Debug.LogWarning("CollectedPaperUI no asignado en Player. Asigna el componente en el Inspector para mostrar mensajes en UI.");
        else
            Debug.Log("CollectedPaperUI asignado a: " + collectedPaperUI.gameObject.name);
}

    private void Update()
    {

        Vector3 movementInput = Vector3.zero;

        if (Input.GetKey(KeyCode.W)) movementInput.z = 1;
        else if (Input.GetKey(KeyCode.S)) movementInput.z = -1;
        if (Input.GetKey(KeyCode.D)) movementInput.x = 1;
        else if (Input.GetKey(KeyCode.A)) movementInput.x = -1;

        Move(movementInput);

        bool isWalking = movementInput != Vector3.zero;
        // Delegamos la animación al AnimController (hijo)
        if (animController != null) animController.SetWalking(isWalking);

        //recoger papel al pulsar C
        if (Input.GetKeyDown(KeyCode.C))
        {
            TryPickPaper();
        }
        if (Input.GetKeyDown(KeyCode.V))
        {
            DropPaper();
        }
    }

    void Move(Vector3 direction)
    {
        Vector3 planDir = new Vector3(direction.x, 0f, direction.z);
        if(planDir.sqrMagnitude > 0.01f)
        {
            // Rotación suave hacia la dirección de movimiento
            Quaternion targetRotation = Quaternion.LookRotation(planDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            // Movimiento hacia adelante en la dirección indicada
            cc.SimpleMove(planDir.normalized * speed);
        }
        else
        {
            cc.SimpleMove(direction.normalized * speed);
        }
    }

    void TryPickPaper()
    {
        if (hasPaper)
        {
            collectedPaperUI?.ShowCollected("Ya tienes papel");
            Debug.Log("Intentó recoger, pero ya tienes papel.");
            return;
        }

        Vector3 origin = transform.position + Vector3.up * 0.5f + transform.forward * 0.3f;
        Collider[] hits = Physics.OverlapSphere(origin, pickUpRange);

        GameObject closest = null;
        float closestSqr = float.MaxValue;

        foreach (Collider col in hits)
        {
            if (col.CompareTag("PinkPaper") || col.CompareTag("BluePaper") || col.CompareTag("OrangePaper") || col.CompareTag("GreenPaper"))
            {
                Vector3 dirTo = col.transform.position - transform.position;
                float angle = Vector3.Angle(transform.forward, dirTo);
                if (angle <= pickUpAngle)
                {
                    float dsq = dirTo.sqrMagnitude;
                    if (dsq < closestSqr)
                    {
                        closestSqr = dsq;
                        closest = col.gameObject;
                    }
                }
            }
        }

        if (closest != null)
        {
            //activar animación de recogida
            animController?.SetTrigger("PickingPaper");
            //guardar y edsactivar, solo un papel a la vez
            heldPaper = closest;
            heldPaper.SetActive(false);
            hasPaper = true;
            //mostrar texto en UI
            collectedPaperUI?.ShowCollected("recogiste Papel");
            Debug.Log($"Papel recogido: {closest.name} ({closest.tag})");
            //mover papel al inventario
            //closest.SetActive(false);
        }
        else
        {
            //si no hay papel
           collectedPaperUI?.ShowCollected("No hay papel cerca para recoger.");
        }
    }

    public void DropPaper()
    {
        if (!hasPaper || heldPaper == null)
        {
            Debug.Log("Intentó soltar papel, pero no hay ninguno.");
            collectedPaperUI?.ShowCollected("No tienes papel para soltar.");
            return;
        }

        //colocar delante de tav y reactivar
        Vector3 dropPos = transform.position + transform.forward * 5f + Vector3.up * 0.5f;
        heldPaper.transform.position = dropPos;
        heldPaper.SetActive(true);

        //limpiar estado
        heldPaper = null;
        hasPaper = false;

        collectedPaperUI?.ShowCollected("Soltaste el papel");
        Debug.Log("Papel soltado.");
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 origin = transform.position + Vector3.up * 0.5f + transform.forward * 0.3f;
        Gizmos.DrawWireSphere(origin, pickUpRange);
        Gizmos.DrawRay(transform.position + Vector3.up * 0.5f, transform.forward * pickUpRange);
    }
}
