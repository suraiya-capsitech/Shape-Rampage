using UnityEngine;
using System.Collections;

public class IncomingCubeController : MonoBehaviour
{
    [Header("Matrix Settings")]
    public CubeMatrix cubeMatrix;

    [Header("Movement Settings")]
    private Vector3 startPos;
    private Vector3 endPos;
    public float moveDuration = 4f;

        public void Setup(int size, GameObject cubePrefab, Vector3 start, Vector3 end)
    {
        if (cubeMatrix == null)
            cubeMatrix = GetComponent<CubeMatrix>();

        cubeMatrix.cubePrefab = cubePrefab;
        cubeMatrix.BuildMatrix(size);

        startPos = start;
        endPos = end;
        transform.position = startPos;

        GenerateHoles();
       //GenerateBorder(size); // fixed (no more size parameter)
    }

    //  Randomly disable some cubes to create holes
    void GenerateHoles()
    {
        int holes = Random.Range(1, cubeMatrix.size + 1);

        for (int i = 0; i < holes; i++)
        {
            int x = Random.Range(0, cubeMatrix.size);
            int y = Random.Range(0, cubeMatrix.size);
            cubeMatrix.SetCubeActive(x, y, false);
        }
    }

       
   

    // Move the incoming cube group toward the player
    public IEnumerator MoveTowardPlayer(float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(startPos, endPos, t / duration);
            yield return null;
        }

        GameManager.Instance.OnIncomingCollision();
    }
}
