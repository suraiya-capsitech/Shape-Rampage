using UnityEngine;

public class IncomingSmallCube : MonoBehaviour
{
    public Vector3Int index;  // x, y
    public bool isActive = true;    
    public Material activeMat;      
    public Material holeMat;       
    private MeshRenderer meshRenderer;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    private void Start()
    {
        UpdateVisual();
    }

    public void SetState(bool active)
    {
        isActive = active;
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (isActive)
        {
            meshRenderer.enabled = true;
            meshRenderer.material = activeMat;
        }
        else
        {
          
            meshRenderer.enabled = false;
           
        }
    }
}

