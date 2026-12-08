using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using JetBrains.Annotations;
using UnityEngine.Networking;

// restraints error
public class RestraintsController : MonoBehaviour
{

    // Declare variables 
    public List<Transform> restraintslist; //This will hold all the restraints :)
    public string api = "http://localhost:8080/api/state";
    public bool restraintsState = false; // default will be open restraints, aka false, true will be when they are locked

    //hardcoded shut posistions
    // public Vector3 shutPositionOffset = new Vector3(-0.05f, 0, 0.0f);
    public Vector3 shutRotationOffset = new Vector3(45f, 0f, 0f); //this works fine do not change
    // i figured a dictonary would be better and cut down run time 
    public Dictionary<Transform, (Vector3 pos, Quaternion rot)> openPoses = new Dictionary<Transform, (Vector3, Quaternion)>();

    void Start()
    {
        foreach(Transform tBar in restraintslist)
        {
            openPoses[tBar] = (tBar.localPosition, tBar.localRotation);
        }
        StartCoroutine(PollPLCState());

    }
    IEnumerator PollPLCState()
    {
        while (true)
        {
            using (UnityEngine.Networking.UnityWebRequest request = UnityEngine.Networking.UnityWebRequest.Get(api))
            {
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    string json = request.downloadHandler.text;

                    PlcState state = JsonUtility.FromJson<PlcState>(json);
                    // yes this is very basic but we are just seeing if the gate will appear, dissapear as a full animation was not part of the spec
                   
                    Debug.Log($"Selector_switch_4_NO_3 State: {state.Selector_switch_4_NO_3} → Gate: {(state.Selector_switch_4_NO_3 ? "CLOSED" : "OPEN")}");

                    // Loop through and set every bar to either locked or unlocked.
                    foreach (var entry in openPoses)
                    {
                        Transform tBar = entry.Key;
                        var open = entry.Value;

                        if (state.Selector_switch_4_NO_3) // True = Shut
                        {
                            // tBar.localPosition = open.pos + shutPositionOffset;
                            tBar.localRotation = open.rot * Quaternion.Euler(shutRotationOffset);
                        }
                        else // False = Open
                        {
                            tBar.localPosition = open.pos;
                            tBar.localRotation = open.rot;
                        }
                    }

                }
                else
                {
                    Debug.LogError($"Failed to connect to middleware: {request.error}");
                }
            }

            yield return new WaitForSeconds(0.05f); // Poll every 50ms
        }
    }

    // Helper class for JSON parsing
    [System.Serializable]
    public class PlcState
    {
        public bool Selector_switch_4_NO_3; //sw3 controls our ride's restaints
    }
}

    