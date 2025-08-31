using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;


public class TintRenderPass : ScriptableRenderPass
{
    ProfilingSampler _profilingSample = new ProfilingSampler("ColorBlit");
    Material _material;
    RTHandle _cameraColorTarget;
    float _intesity;
    Color _tintColor;
    Texture _noiseTex;

    public TintRenderPass(Material mat)
    {
        _material = mat;
        renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
    }

    public void SetTarget(RTHandle colorHandle, float intensity, Color color,Texture noise)
    {
        _cameraColorTarget = colorHandle;
        _intesity = intensity;
        _tintColor = color;
        _noiseTex = noise;
    }

    public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
    {
        ConfigureTarget(_cameraColorTarget);
    }

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        var cameraData = renderingData.cameraData;
        if (cameraData.camera.cameraType != CameraType.Game)
            return;

        if (_material == null)
            return;


        //Obtener un command buffer
        CommandBuffer cmd = CommandBufferPool.Get();
        using (new ProfilingScope(cmd, _profilingSample))
        {
            _material.SetFloat("_Intensity", _intesity);
            _material.SetColor("_TintColor", _tintColor);
            _material.SetTexture("_NoiseTex", _noiseTex);
            Blitter.BlitCameraTexture(cmd, _cameraColorTarget, _cameraColorTarget, _material, 0);
        }

        //Agregar commandos al buffer


        //ejecutar el buffer
        context.ExecuteCommandBuffer(cmd);
        cmd.Clear();

        CommandBufferPool.Release(cmd);
    }


}
