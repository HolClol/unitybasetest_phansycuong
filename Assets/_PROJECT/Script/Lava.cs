using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lava : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInChildren<I_Damageable>() != null)
        {
            other.GetComponentInChildren<I_Damageable>().InstaDeath();
        }
    }
}
