using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class EdgeDetectionVolume : VolumeComponent, IPostProcessComponent
{
    public BoolParameter enabled = new BoolParameter(false);
    public ColorParameter edgeColor = new ColorParameter(Color.black,true,true,true,true);
    public ClampedIntParameter edgeThickness = new ClampedIntParameter(2,0,6,true);

    public bool IsActive()
    {
        return enabled.value;
    }

    public bool IsTileCompatible()
    {
        return false;
    }
}
