using UnityEngine;

public class PowerUp_Water : PowerUp
{
    protected override void doEffect()
    {
        CameraController camFOV;
        camFOV = GameObject.Find("Camera").GetComponent<CameraController>();
        camFOV.resetFOV();
    }
}
