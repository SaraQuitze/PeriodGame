using UnityEngine;

public class AnimController : MonoBehaviour
{
    private Animator anim;

    void Awake()
    {
        anim = GetComponent<Animator>();
        if (anim == null)
            anim = GetComponentInChildren<Animator>();

        if (anim == null)
            Debug.LogWarning($"AnimController: no se encontró Animator en {gameObject.name} ni en sus hijos.");
    }

    public void SetWalking(bool isWalking)
    {
        if (anim == null) return;
        anim.SetBool("isWalking", isWalking);
    }

    public void SetTrigger(string PickingPaper)
    {
        if (anim == null) return;
        anim.SetTrigger(PickingPaper);
    }
}
