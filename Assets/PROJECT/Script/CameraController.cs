using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Camera Settings")] 
    [SerializeField] private Vector3 pivotOffset = new Vector3(0f, 0f, 0f);
    [SerializeField] private float minDistance = 5f;
    [SerializeField] private float maxDistance = 20f;
    [SerializeField] private float minPitch = -20f;
    [SerializeField] private float maxPitch = 70f;
    [SerializeField] private float sensitivity = 3f;
    
    [Header("DEBUG ONLY")]
    [SerializeField] private float _yaw;
    [SerializeField] private float _pitch;
    [SerializeField] private float _dist;

    private GameObject _player;
    private Vector3 _pivot;

    public void SetPlayer(GameObject player)
    {
        _player = player;
        _pivot = _player.transform.position + pivotOffset;
        _dist = (maxDistance + minDistance) * 0.5f;
    }

    private void Update()
    {
        if (Input.mouseScrollDelta.y != 0)
        {
            //Debug.Log(Input.mouseScrollDelta.y);
            _dist += Input.GetAxis("Mouse ScrollWheel") * sensitivity;
        }
        
        _dist = Mathf.Clamp(_dist, minDistance, maxDistance);
    }

    private void LateUpdate()
    {
        if (_player == null) return;
        
        if (Input.GetMouseButton(1))
        {
            _yaw   += Input.GetAxis("Mouse X") * sensitivity;
            _pitch -= Input.GetAxis("Mouse Y") * sensitivity;
            _pitch  = Mathf.Clamp(_pitch, minPitch, maxPitch);
        }
        
        _pivot = _player.transform.position + pivotOffset;

        transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        transform.position = _pivot - transform.rotation * Vector3.forward * _dist;
    }
    
}
