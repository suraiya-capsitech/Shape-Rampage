using UnityEngine;

public class SmallCube : MonoBehaviour
{
    public Vector3Int index;  // x, y
    public bool isActive = true;
    public bool canDelete = false;
    public Material activeMat;
    public Material deletedMat;
    private MeshRenderer meshRenderer;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    private void Start()
    {
        UpdateVisual();
    }

     private void OnMouseDown()
    {
       
        if (transform.parent != GameManager.Instance.playerCube.transform)
            return;
        if (!canDelete || !isActive)
            return;

        // delete cube
        isActive = false;
        UpdateVisual();

        //  notify GameManager
        GameManager.Instance.OnPlayerDelete(index);
    }
    public void SetState(bool active)
    {
        isActive = active;
        UpdateVisual();
    }

    public void SetDeletable(bool allowed)
    {
        canDelete = allowed;
    }

   private void UpdateVisual()
{
    if (!isActive)
    {
        gameObject.SetActive(false); 
    }
    else
    {
        meshRenderer.material = activeMat;
        gameObject.SetActive(true); 
    }
}

}
