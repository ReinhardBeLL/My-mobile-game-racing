using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;

public class CarControlScript : MonoBehaviour
{
    Rigidbody rb;
    [HideInInspector] public bool isBraking = false;
    float currentSteer;
    [SerializeField] float motorPower = 1000f;
    [SerializeField] float breakingIdle = 50f; [SerializeField] float brakingPower = 1000f;
    [SerializeField] Transform[] wheelsModels;
    [SerializeField] WheelCollider[] wheelsCol; [SerializeField] WheelCollider[] wheelsColSteer;
    [HideInInspector] public float mobileEngine;
    [HideInInspector] public float mobileSteer;
    [HideInInspector] public bool mobileBrake;
    [HideInInspector] public bool reboot;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0f, 0.3f, 0f);
    }
    void FixedUpdate()
    {
        MotorWorking();
        WheelsSteering();
        WheelConnecting();
        RebootMethdot();
    }
    void MotorWorking()
    {
        float value = Mathf.Clamp(mobileEngine, -1, 1);
        if(mobileBrake)
        {
            WheelsTurning(0f);
            WheelsBreaking(brakingPower);
        }
        else if(Mathf.Abs(value) > 0.001f)
        {
            WheelsTurning(value * motorPower);
            WheelsBreaking(0f);
        }
        else
        {
            WheelsTurning(0f);
            WheelsBreaking(breakingIdle);
        }
    }
    void WheelsSteering()
    {
        float steerValue = Mathf.Clamp(mobileSteer, -1, 1);
        float steerAngle = 40f;
        float steerPowerAngle = 350f;
        float steerTurningAngle = steerValue * steerAngle;
        currentSteer = Mathf.MoveTowards(currentSteer, steerTurningAngle, steerPowerAngle * Time.deltaTime);
        CarSteerTurning(currentSteer);
    }
    void RebootMethdot()
    {
        if(reboot)
        {
            Quaternion rebootRot = Quaternion.Euler(0, transform.localEulerAngles.y, 0);
            Vector3 rebootPos = new Vector3(
            transform.localPosition.x, 
            1, 
            transform.localPosition.z);

            transform.localPosition = rebootPos;
            transform.localRotation = rebootRot;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            reboot = false;
        }
        
    }
    void WheelConnecting()
    {
        for(int i = 0; i < wheelsCol.Length; i++)
        {
            wheelsCol[i].GetWorldPose(out var pos, out var rot);
            wheelsModels[i].rotation = rot;
            wheelsModels[i].position = pos;
        }
    }
    void WheelsTurning(float power)
    {
        foreach(var i in wheelsCol)
        {
            if(i)
                i.motorTorque = power;
        }
    }
    void WheelsBreaking(float power)
    {
        foreach(var i in wheelsCol)
        {
            if(i)
                i.brakeTorque = power;
        }
    }
    void CarSteerTurning(float steer)
    {
        foreach(var i in wheelsColSteer)
        {
            if(i)
                i.steerAngle = steer;
        }
    }
}
