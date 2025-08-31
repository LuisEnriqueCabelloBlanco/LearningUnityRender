using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class EdgeDetection : ScriptableRendererFeature
{
    private class EdgeDetectionPass : ScriptableRenderPass
    {
        private Material _material;

        private static readonly int OutlineThicknessProperty = Shader.PropertyToID("_OutlineThickness");
        private static readonly int OutlineColorProperty = Shader.PropertyToID("_OutlineColor");


        public EdgeDetectionPass()
        {
            profilingSampler = new ProfilingSampler(nameof(EdgeDetectionPass));
        }

        public void Setup(ref EdgeDetectionSettings settings, ref Material edgeDetectionMaterial)
        {
            EdgeDetectionVolume myOverride = VolumeManager.instance.stack.GetComponent<EdgeDetectionVolume>();

            _material = edgeDetectionMaterial;
            renderPassEvent = settings.rednerPassEvent;

            _material.SetFloat(OutlineThicknessProperty, myOverride.edgeThickness.value);
            _material.SetColor(OutlineColorProperty, myOverride.edgeColor.value);

        }

        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            EdgeDetectionVolume myOverride = VolumeManager.instance.stack.GetComponent<EdgeDetectionVolume>();
            if (myOverride.IsActive())
            {
                var outlineCmd = CommandBufferPool.Get();

                using(new ProfilingScope(outlineCmd, profilingSampler))
                {
                    CoreUtils.SetRenderTarget(outlineCmd, renderingData.cameraData.renderer.cameraColorTargetHandle);    
                    context.ExecuteCommandBuffer(outlineCmd);
                    outlineCmd.Clear();

                    Blitter.BlitTexture(outlineCmd, Vector2.one, _material, 0);
                }

                context.ExecuteCommandBuffer(outlineCmd);
                CommandBufferPool.Release(outlineCmd);
            }
        }

        public override void OnCameraCleanup(CommandBuffer cmd)
        {
            if(cmd == null)
            {
                throw new ArgumentNullException(nameof(cmd));
            }
        }
    }

    [Serializable]
    public class EdgeDetectionSettings
    {
        public RenderPassEvent rednerPassEvent = RenderPassEvent.AfterRenderingTransparents;
        [Range(0, 15)] public int outlineThickness = 3;
        [ColorUsageAttribute(true, true)] public Color outlineColor = Color.black;
    }

    [SerializeField] private EdgeDetectionSettings _settings;
    private Material _edgeDetectionMaterial;
    private EdgeDetectionPass _edgeDetectionPass;

    public override void Create()
    {
        _edgeDetectionPass = new EdgeDetectionPass();
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {

        if (renderingData.cameraData.camera.cameraType is (CameraType.Preview or CameraType.Reflection)) return;

        if(_edgeDetectionMaterial == null)
        {
            _edgeDetectionMaterial = CoreUtils.CreateEngineMaterial(Shader.Find("PostProcess/Edge Detection"));
            if(_edgeDetectionMaterial == null)
            {
                Debug.LogWarning("Not all required materials could be created. Edge Detection will not render.");
                return;
            }
        }

        _edgeDetectionPass.ConfigureInput(ScriptableRenderPassInput.Depth | ScriptableRenderPassInput.Normal | ScriptableRenderPassInput.Color);
        _edgeDetectionPass.Setup(ref _settings, ref _edgeDetectionMaterial);

        renderer.EnqueuePass(_edgeDetectionPass);
    }

    protected override void Dispose(bool disposing)
    {
        _edgeDetectionPass = null;
        CoreUtils.Destroy(_edgeDetectionMaterial);
    }
}
