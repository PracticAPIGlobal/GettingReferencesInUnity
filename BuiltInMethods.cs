using UnityEngine;

public class BuiltInMethods : MonoBehaviour
{
    public void FindFamily()
    {
        GameObject.Find("GameManager");
        GameObject.FindWithTag("Player");
        Object.FindFirstObjectByType<Collider>();
    }

    public void GetComponentFamily()
    {
        transform.GetComponent<ParticleSystem>();
        transform.GetComponentInChildren<AudioSource>();
        transform.GetComponentInParent<MeshRenderer>();
    }
}
