using UnityEngine;

public class ImageProjector : MonoBehaviour
{
    public enum BlockShape
    {
        Quad,
        Cube,
        Sphere,
        Cylinder
    }

    [Header("Image Projection Settings")]
    public Texture2D sourceImage;
    public Camera projectionCamera;
    public int blockSize = 10;
    public float projectionDistance = 5f;
    public float minProjectionDistanceVariance = 1f;
    public float maxProjectionDistanceVariance = 3f;
    public Material blockMaterial;

    [Header("Block Appearance")]
    public BlockShape shape = BlockShape.Quad;
    public GameObject customPrefab;
    public float alpha = 0.8f;
    public float minScaleVariance = 0.8f;
    public float maxScaleVariance = 1.2f;

    void Start()
    {
        if (sourceImage == null || projectionCamera == null || blockMaterial == null)
        {
            Debug.LogError("Missing required references.");
            return;
        }

        ProjectImageInto3DSpace();
    }

    void ProjectImageInto3DSpace()
    {
        int width = sourceImage.width;
        int height = sourceImage.height;

        for (int y = 0; y < height; y += blockSize)
        {
            for (int x = 0; x < width; x += blockSize)
            {
                Color avgColor = AverageBlockColor(sourceImage, x, y, blockSize);

                float u = (float)x / width;
                float v = (float)y / height;
                Ray ray = projectionCamera.ViewportPointToRay(new Vector3(u, v, 0));

                float projectionRandDist = projectionDistance * Random.Range(minProjectionDistanceVariance, maxProjectionDistanceVariance);
                Vector3 position = projectionCamera.transform.position + ray.direction.normalized * projectionRandDist;

                GameObject block = CreateBlock(position, avgColor);
                block.transform.LookAt(projectionCamera.transform);
                block.transform.Rotate(0f, 180f, 0f);

                float scaleFactor = 0.01f * blockSize;

                scaleFactor *= projectionRandDist / projectionDistance;
                scaleFactor *= Random.Range(minScaleVariance, maxScaleVariance);
                block.transform.localScale = new Vector3(scaleFactor, scaleFactor, scaleFactor);
            }
        }
    }

    GameObject CreateBlock(Vector3 position, Color color)
    {
        GameObject block;

        if (customPrefab != null)
        {
            block = Instantiate(customPrefab, position, Quaternion.identity);
        }
        else
        {
            PrimitiveType primitive = PrimitiveType.Quad;
            switch (shape)
            {
                case BlockShape.Cube: primitive = PrimitiveType.Cube; break;
                case BlockShape.Sphere: primitive = PrimitiveType.Sphere; break;
                case BlockShape.Cylinder: primitive = PrimitiveType.Cylinder; break;
                case BlockShape.Quad: default: primitive = PrimitiveType.Quad; break;
            }

            block = GameObject.CreatePrimitive(primitive);
            block.transform.position = position;
        }

        Renderer renderer = block.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material = new Material(blockMaterial);
            color.a = alpha;
            renderer.material.color = color;
        }

        return block;
    }

    Color AverageBlockColor(Texture2D image, int startX, int startY, int blockSize)
    {
        Color sum = Color.black;
        int count = 0;

        for (int y = startY; y < startY + blockSize && y < image.height; y++)
        {
            for (int x = startX; x < startX + blockSize && x < image.width; x++)
            {
                sum += image.GetPixel(x, y);
                count++;
            }
        }

        return sum / count;
    }
}
