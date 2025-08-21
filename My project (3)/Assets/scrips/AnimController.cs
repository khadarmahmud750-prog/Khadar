using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimControls : MonoBehaviour
{
[SerializeField] private Animator pikachu;

private void Awake()
{
    pikachu = GetComponent<Animator>();
}

public void Walk()
{
pikachu.SetBool("Walk",true);

pikachu.SetBool("Jump",false);
pikachu.SetBool("Dance",false);
}

public void Jump()
{
pikachu.SetBool("Jump",true);

pikachu.SetBool("Walk",false);
pikachu.SetBool("Dance",false);
}

public void Dance()
{
pikachu.SetBool("Dance",true);

pikachu.SetBool("Jump",false);
pikachu.SetBool("Walk",false);
}
}  