using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

//[VolumeComponentMenuForRenderPipeline("CustomPostProcces/"+nameof(TopographicEffect))]
public class TopographicEffectVolume : VolumeComponent, IPostProcessComponent
{
    public BoolParameter enabled = new BoolParameter(false);
    public Vector3Parameter objectPosition = new Vector3Parameter(Vector3.zero);
    public Vector3Parameter objectLookatDirection = new Vector3Parameter(Vector3.zero);
    public MinFloatParameter scanRadious = new MinFloatParameter(1.0f,0.0f);
    public MinFloatParameter lineFrecuency = new MinFloatParameter(1.0f, 0.0f);
    public ClampedFloatParameter scanThick = new ClampedFloatParameter(0.01f, 0.0f, 0.5f);
    public ColorParameter scanColor = new ColorParameter(Color.white, true,true,false);
    public MinFloatParameter edgeOffset = new MinFloatParameter(10.0f,0.0f);
    public ClampedFloatParameter scanAngle = new ClampedFloatParameter(60.0f, 1, 360);


    public bool IsActive()
    {
        return enabled.value && scanRadious.value > 0 && scanThick.value > 0;
    }

    public bool IsTileCompatible()
    {
        return true;
    }
}
