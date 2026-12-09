using UnityEngine;
using Unity.Cinemachine;
public class CameraFollowPlayer : MonoBehaviour
{
  
    void Start()
    {
        Transform player;
        player = GameSession.Instance.player.transform;

        CinemachineCamera cinemachineCamera;
        cinemachineCamera = GetComponent<CinemachineCamera>();

        cinemachineCamera.Target.TrackingTarget = player;




    }

  
   
}
