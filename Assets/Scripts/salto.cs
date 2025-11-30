using UnityEngine;

public class salto : MonoBehaviour
{
    Animator anim;
    readonly int p_Salto = Animator.StringToHash("salto");

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            anim.SetTrigger(p_Salto);
        }
    }
}