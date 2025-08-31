using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using TMPro;
using UnityEditor;
using UnityEditor.TerrainTools;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class DataCollectorFeature : ScriptableRendererFeature
{

    public Material _shaderMaterial;
    public RenderTexture _normalTexture;
    public RenderTexture _depthTexture;


    class DataCollectionPass : ScriptableRenderPass
    {
        internal List<ShaderTagId> shaderTagIds { get; set; }

        FilteringSettings _filteringSettings;
        Material _material;
        RTHandle[] _RTList; 
        RTHandle _normal;
        RTHandle _depth;

        private static readonly List<ShaderTagId> k_DepthNormals = new List<ShaderTagId> { new ShaderTagId("DepthNormals"), new ShaderTagId("DepthNormalsOnly") };

        public DataCollectionPass(RenderTexture normal, RenderTexture depth, Material material)
        {
            _RTList = new RTHandle[2];

            _material = material;
            profilingSampler = new ProfilingSampler(nameof(DataCollectionPass));

            if(_normal == null)
            {
                _normal = RTHandles.Alloc(normal);
                _RTList[0] = _normal;
            }
            if(_depth == null)
            {
                _depth = RTHandles.Alloc(depth);
                _RTList[1] = _depth;
            }

            _filteringSettings = new FilteringSettings(RenderQueueRange.all);

            
        }

        // This method is called before executing the render pass.
        // It can be used to configure render targets and their clear state. Also to create temporary render target textures.
        // When empty this render pass will render to the active camera render target.
        // You should never call CommandBuffer.SetRenderTarget. Instead call <c>ConfigureTarget</c> and <c>ConfigureClear</c>.
        // The render pipeline will ensure target setup and clearing happens in a performant manner.
        public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
        {

            //RenderTextureDescriptor baseMainDesc = renderingData.cameraData.cameraTargetDescriptor;

            ConfigureClear(ClearFlag.Color, new Color(0, 0, 0, 0));
            ConfigureTarget(_RTList);
        }

        // Here you can implement the rendering logic.
        // Use <c>ScriptableRenderContext</c> to issue drawing commands or execute command buffers
        // https://docs.unity3d.com/ScriptReference/Rendering.ScriptableRenderContext.html
        // You don't have to call ScriptableRenderContext.submit, the render pipeline will call it at specific points in the pipeline.
        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
        {
            if (renderingData.cameraData.isPreviewCamera) return;

            if (_material == null) return;

            CommandBuffer cmd = CommandBufferPool.Get();
            using (new ProfilingScope(cmd, profilingSampler))
            {
                context.ExecuteCommandBuffer(cmd);
                cmd.Clear();

                SortingCriteria sortingCriteria = renderingData.cameraData.defaultOpaqueSortFlags;
                DrawingSettings drawingSettings = RenderingUtils.CreateDrawingSettings(k_DepthNormals, ref renderingData, sortingCriteria);
                drawingSettings.overrideMaterialPassIndex = 0;
                drawingSettings.overrideMaterial = _material;
                drawingSettings.perObjectData = PerObjectData.None;
                context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref _filteringSettings);

                //Blitter.BlitTexture(cmd, Vector4.one, _material, 0);
            }
            context.ExecuteCommandBuffer(cmd);
            cmd.Clear();

            CommandBufferPool.Release(cmd);
        }

        // Cleanup any allocated resources that were created during the execution of this render pass.
        public override void OnCameraCleanup(CommandBuffer cmd)
        {

        }

        public void ReleaseTargets()
        {
            
        }

        public void Dispose()
        {

        }
    }

    DataCollectionPass m_ScriptablePass;

    /// <inheritdoc/>
    public override void Create()
    {
        m_ScriptablePass = new DataCollectionPass(_normalTexture, _depthTexture,_shaderMaterial);

        // Configures where the render pass should be injected.
        m_ScriptablePass.renderPassEvent = RenderPassEvent.AfterRenderingPrePasses;
    }

    // Here you can inject one or multiple render passes in the renderer.
    // This method is called when setting up the renderer once per-camera.
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {

        renderer.EnqueuePass(m_ScriptablePass);
    }

    protected override void Dispose(bool disposing)
    {
        m_ScriptablePass.ReleaseTargets();
    }
}


