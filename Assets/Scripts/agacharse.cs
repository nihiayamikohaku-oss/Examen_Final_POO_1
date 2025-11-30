using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class agacharse : MonoBehaviour
{
    Animator anim;
    public bool Agacharse;
    readonly int p_Agacharse = Animator.StringToHash("agacharse");




    // Start is called before the first frame update
    void Start()
    {
        anim=GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            Agacharse = !Agacharse;
        }
        anim.SetBool(p_Agacharse, Agacharse);
    }
}
