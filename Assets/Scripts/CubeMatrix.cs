using UnityEngine;

public class CubeMatrix : MonoBehaviour
{
    public int size = 2; // 2x2  or 3x3
    public GameObject cubePrefab;
    public float spacing = 1.1f;

    [HideInInspector] public SmallCube[,] cubes;//2d

    public void BuildMatrix(int newSize)
    {
        // Clear old cubes
        foreach (Transform child in transform)
            Destroy(child.gameObject);

        size = newSize;
        cubes = new SmallCube[size, size];

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                
                {
                    GameObject c = Instantiate(cubePrefab, transform);
                    c.transform.localPosition = new Vector3(
                        (x - size / 2f) * spacing,
                        (y - size / 2f) * spacing
                    );

                    SmallCube sc = c.GetComponent<SmallCube>();
                    sc.index = new Vector3Int(x, y);
                    cubes[x, y] = sc;
                }
            }
        }
    }

    public void SetCubeActive(int x, int y, bool active)
    {
        if (IsInBounds(x, y))
            cubes[x, y].SetState(active);
    }

    public bool GetCubeActive(int x, int y)
    {
        return IsInBounds(x, y) && cubes[x, y].isActive;
    }

    public bool IsInBounds(int x, int y)
    {
        return x >= 0 && y >= 0 && x < size && y < size ;
    }
}

