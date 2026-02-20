using UnityEngine;
using UnityEngine.VFX;

public class Abe : MonoBehaviour
{
    [SerializeField] private Animator anim;
    [SerializeField] private VisualEffect vfx;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            anim.SetTrigger("PowerUp");
        }
    }

    public void PowerUPVFX()
    {
        vfx.Play();
    }
}