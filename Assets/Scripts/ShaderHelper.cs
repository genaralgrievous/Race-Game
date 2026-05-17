using UnityEngine;

// Material creation helper that works with any render pipeline
public static class ShaderHelper
{
    private static Material _defaultMaterial;

    // Gets the default material from a primitive (works in any pipeline)
    private static Material GetDefaultMaterial()
    {
        if (_defaultMaterial == null)
        {
            GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _defaultMaterial = temp.GetComponent<MeshRenderer>().sharedMaterial;
            Object.Destroy(temp);
        }
        return _defaultMaterial;
    }

    // Creates a colored material compatible with the active render pipeline
    public static Material CreateMaterial(Color color, float metallic = 0f, float smoothness = 0.5f)
    {
        Material mat = new Material(GetDefaultMaterial());
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
        else if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
        return mat;
    }

    // Creates a transparent material for effects like shields
    public static Material CreateTransparentMaterial(Color color)
    {
        Material mat = new Material(GetDefaultMaterial());

        if (mat.HasProperty("_Surface"))
        {
            mat.SetFloat("_Surface", 1);
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.renderQueue = 3000;
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        }
        else
        {
            mat.SetFloat("_Mode", 3);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.renderQueue = 3000;
        }

        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        return mat;
    }

    // Creates an emissive material for projectiles and effects
    public static Material CreateEmissiveMaterial(Color color, float intensity = 2f)
    {
        Material mat = CreateMaterial(color);
        mat.EnableKeyword("_EMISSION");
        if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", color * intensity);
        return mat;
    }
}
