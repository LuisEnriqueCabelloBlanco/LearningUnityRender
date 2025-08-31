using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
public class TintRenderFeature : ScriptableRendererFeature
{
    public Shader shader;
    [Range(0,1)]
    public float intensity;
    public Color color;
    public Texture _randomTexture;

    Material _material;

    TintRenderPass _renderPass = null;



    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if(renderingData.cameraData.cameraType == CameraType.Game)
        {
            renderer.EnqueuePass(_renderPass);
        }
    }

    public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
    {
        if(renderingData.cameraData.cameraType == CameraType.Game)
        {
            _renderPass.ConfigureInput(ScriptableRenderPassInput.Color);
            _renderPass.SetTarget(renderer.cameraColorTargetHandle, intensity, color, _randomTexture);
        }
    }

    public override void Create()
    {
        //_material = CoreUtils.CreateEngineMaterial(shader);
        _renderPass = new TintRenderPass(_material);
    }

    protected override void Dispose(bool disposing)
    {
        CoreUtils.Destroy(_material);
    }
}
