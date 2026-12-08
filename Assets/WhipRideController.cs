using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Splines;
using Unity.Mathematics;
using UnityEngine.Networking;

public class WhipRideController : MonoBehaviour
{
    public SplineContainer trackSpline; // spline we will use to follow
    public List<Transform> cartsList;   // will hold carts 1-6
    public Vector3 positionOffset;      // Adjust Y to lower carts onto the platform
    public Vector3 rotationOffset;      // Tweak X/Y/Z by 90 or 180 to level/orient carts

    public string api = "http://localhost:8080/api/state";

    public float speed = 0.25f;
    public float accelTime = 2.0f;

    private bool isRunning = false;
    private float currentSpeed = 0f;
    private float progress = 0f;

    void Start()
    {
        StartCoroutine(PollPLCState());
    }

    void Update()
    {
       
        // Smooth ramp-up / ramp-down when DC_Motor_1 turns on/off
        float targetSpeed = isRunning ? speed : 0f;
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, (speed / Mathf.Max(0.1f, accelTime)) * Time.deltaTime);

        progress = (progress + currentSpeed * Time.deltaTime) % 1f;

        for (int i = 0; i < cartsList.Count; i++)
        {
            if (cartsList[i] == null) continue;

            float t = (progress + (i / (float)cartsList.Count)) % 1f;

            trackSpline.Evaluate(t, out float3 pos, out float3 tangent, out float3 up);
            cartsList[i].position = (Vector3)pos + positionOffset;

            if (math.lengthsq(tangent) > 0.0001f)
            {
                Quaternion lookRot = Quaternion.LookRotation((Vector3)tangent, Vector3.up);
                cartsList[i].rotation = lookRot * Quaternion.Euler(rotationOffset);
            }
        }
    }

    IEnumerator PollPLCState()
    {
        while (true)
        {
            using (UnityWebRequest request = UnityWebRequest.Get(api))
            {
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    PlcState state = JsonUtility.FromJson<PlcState>(request.downloadHandler.text);
                    isRunning = state.DC_Motor_1;

                    Debug.Log($"DC Motor 1: {state.DC_Motor_1} → DC Motor 1: {(state.DC_Motor_1 ? "ON" : "OFF")}");
                }
                else
                {
                    Debug.LogError($"Failed to connect to middleware: {request.error}");
                }
            }
            yield return new WaitForSeconds(0.05f); // Poll every 50ms
        }
    }

    [System.Serializable]
    public class PlcState
    {
        public bool DC_Motor_1;
    }
}