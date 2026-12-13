using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class TowerRange : MonoBehaviour
{
    private MeshRenderer sphereRenderer;

    private void Awake()
    {
        Collider sphereCollider = GetComponent<Collider>();
        if (sphereCollider != null)
        {
            sphereCollider.enabled = false;
        }
    }

    public float Radius
    {
        get { return transform.lossyScale.x * 0.5f; }
    }

    public bool Contains(Vector3 worldPosition)
    {
        Vector3 offset = worldPosition - transform.position;
        offset.y = 0f;
        return offset.sqrMagnitude <= Radius * Radius;
    }

    public void SetVisible(bool visible)
    {
        if (sphereRenderer == null)
        {
            sphereRenderer = GetComponent<MeshRenderer>();
        }
        sphereRenderer.enabled = visible;
    }
}
