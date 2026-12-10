using Unity.Cinemachine;
using UnityEngine;

public class FocoDeCamera : MonoBehaviour
{
    [SerializeField] private CinemachineBrain _cameraBrain;

    private ICinemachineCamera _cameraA;
    private ICinemachineCamera _cameraB;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _cameraA = GetComponent<ICinemachineCamera>();
        _cameraB = GetComponent<ICinemachineCamera>();

        int layer = 1;
        int priority = 1;
        float weight = 1f;
        float blendTime = 0f;

        _cameraBrain.SetCameraOverride(layer, priority, _cameraA, _cameraB, weight, blendTime);
    }

    
}
