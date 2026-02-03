using UnityEngine;

public class RagdollOnClick : MonoBehaviour
{
    private Animator animator;
    private Rigidbody[] ragdollRigidbodies;
    private Collider[] ragdollColliders;

    void Start()
    {
        animator = GetComponent<Animator>();

        ragdollRigidbodies = GetComponentsInChildren<Rigidbody>();
        ragdollColliders = GetComponentsInChildren<Collider>();

        DisableRagdoll(); 
    }

    void OnMouseDown() 
    {
        EnableRagdoll();
    }

    void EnableRagdoll()
    {
        animator.enabled = false; 

        foreach (Rigidbody rb in ragdollRigidbodies)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }

        foreach (Collider col in ragdollColliders)
        {
            col.enabled = true;
        }
    }

    void DisableRagdoll()
    {
        foreach (Rigidbody rb in ragdollRigidbodies)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        foreach (Collider col in ragdollColliders)
        {
            if (col.gameObject != this.gameObject) 
                col.enabled = false;
        }
    }
}
