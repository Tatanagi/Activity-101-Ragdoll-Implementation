using UnityEngine;
using UnityEngine.InputSystem; 
public class ClickRagdollRaycast : MonoBehaviour
{
    public Camera cam;

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame) 
        {
            Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                RagdollOnClick ragdoll = hit.collider.GetComponentInParent<RagdollOnClick>();

                if (ragdoll != null)
                    ragdoll.SendMessage("EnableRagdoll");
            }
        }
    }
}
