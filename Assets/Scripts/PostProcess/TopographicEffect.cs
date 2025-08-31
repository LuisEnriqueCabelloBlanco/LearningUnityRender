using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.Experimental.Rendering.RenderGraphModule;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class TopographicEffect : ScriptableRendererFeature
{
    Material _topoMaterial;
    TopographicEffectRenderPass _topographicPass;
    public TextureHandle te;
    
    public override void Create()
    {
        _topographicPass = new TopographicEffectRenderPass();
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        //Comprobamos si nos interesa usar esta camara
        if (renderingData.cameraData.camera.cameraType is ((CameraType.Preview or CameraType.Reflection))) return;

        if (_topoMaterial == null)
        {
            _topoMaterial = CoreUtils.CreateEngineMaterial(Shader.Find("PostProcess/Topography"));
            if (_topoMaterial == null)
            {
                Debug.LogWarning("Not all required materials could be created. Edge Detection will not render.");
                return;
            }
        }

        _topographicPass.ConfigureInput(ScriptableRenderPassInput.Depth | ScriptableRenderPassInput.Color);
        _topographicPass.Setup(ref _topoMaterial);

        renderer.EnqueuePass(_topographicPass);
    }
    protected override void Dispose(bool disposing)
    {
        _topographicPass = null;
        CoreUtils.Destroy(_topoMaterial);
    }


    private class TopographicEffectRenderPass : ScriptableRenderPass
    {

        Material _material;

        private static readonly int ScanRadious = Shader.PropertyToID("_ScanRadious");
        private static readonly int ScanThickness = Shader.PropertyToID("_ScanThickness");
        private static readonly int ScanPosition = Shader.PropertyToID("_ScanPosition");
        private static readonly int ScanAngle = Shader.PropertyToID("_ScanAngle");
        private static readonly int ScanColor = Shader.PropertyToID("_ScanColor");
        private static readonly int LineFrecuency = Shader.PropertyToID("_LineFrequency");
        private static readonly int EdgeOffset = Shader.PropertyToID("_EdgeOffset");
        private static readonly int LookAtDierction = Shader.PropertyToID("_LookAtVector");




        public TopographicEffectRenderPass()
        {
            //Hacer un perfil del pase de renderizado
            profilingSampler = new ProfilingSampler(nameof(TopographicEffectRenderPass));
            renderPassEvent = RenderPassEvent.AfterRenderingTransparents;
        }

        public void Setup(ref Material material)
        {
            TopographicEffectVolume volume = VolumeManager.instance.stack.GetComponent<TopographicEffectVolume>();

            _material = material;

            _material.SetFloat(ScanRadious, volume.scanRadious.value);
            _material.SetFloat(LineFrecuency, volume.lineFrecuency.value);
            _material.SetFloat(ScanAngle, volume.scanAngle.value);
            _material.SetFloat(ScanThickness, volume.scanThick.value);
            _material.SetFloat(EdgeOffset, volume.edgeOffset.value);
            _material.SetVector(ScanPosition,volume.objectPosition.value);
            _material.SetVector(LookAtDierction, volume.objectLookatDirection.value);
            _material.SetColor(ScanColor, volume.scanColor.value);
        }
        
        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            TopographicEffectVolume volume = VolumeManager.instance.stack.GetComponent<TopographicEffectVolume>();

            if (volume.IsActive())
            {
                //Obtenemos un buffer para enviar la información
                var scanCmd = CommandBufferPool.Get();

                using(new ProfilingScope(scanCmd, profilingSampler))
                {
                    CoreUtils.SetRenderTarget(scanCmd, renderingData.cameraData.renderer.cameraColorTargetHandle);
                    context.ExecuteCommandBuffer(scanCmd);
                    scanCmd.Clear();

                    Blitter.BlitTexture(scanCmd, Vector2.one, _material, 0);
                }

                context.ExecuteCommandBuffer(scanCmd);
                CommandBufferPool.Release(scanCmd);
            }


        }
        public override void OnCameraCleanup(CommandBuffer cmd)
        {
            if (cmd == null)
            {
                throw new ArgumentNullException(nameof(cmd));
            }
        }
    }

}
