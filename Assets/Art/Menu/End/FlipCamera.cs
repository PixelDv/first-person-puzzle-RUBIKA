using UnityEngine;
using UnityEngine.Rendering;

public class FlipCameraOutput : MonoBehaviour
{   

    void Awake() { 
        Matrix4x4 mat = Camera.main.projectionMatrix; 
        mat *= Matrix4x4.Scale(new Vector3(-1, 1, 1)); 
        Camera.main.projectionMatrix = mat; 
    }

    void Start()
    {
        RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
        RenderPipelineManager.endCameraRendering += OnEndCameraRendering;
    }

    void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera)
    {        // Put the code that you want to execute before the camera renders here
        // If you are using URP or HDRP, Unity calls this method automatically
        // If you are writing a custom SRP, you must call RenderPipeline.BeginCameraRendering

        GL.invertCulling = true;
    }

    void OnEndCameraRendering(ScriptableRenderContext context, Camera camera) 
    {
        GL.invertCulling = false;
    }

    void OnDestroy()
    {
        RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
        RenderPipelineManager.endCameraRendering -= OnEndCameraRendering;   
    }
}