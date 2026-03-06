using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor (typeof(FieldOfView))]
public class FieldOfViewEditor : Editor
{
    private void OnSceneGUI()
    {
        FieldOfView fw = (FieldOfView)target;
        Handles.color = Color.white;
        Handles.DrawWireArc(fw.transform.position, Vector3.up, Vector3.forward, 360, fw.viewRadius);
        Handles.color = Color.black;
        Handles.DrawWireArc(fw.transform.position, Vector3.up, Vector3.forward, 360, fw.tooCloseRadius);
        Handles.color = Color.yellow;
        Handles.DrawWireArc(fw.transform.position, Vector3.up, Vector3.forward, 360, fw.FollowRadius);
        Vector3 viewAngleA = fw.dirFromAngle(-fw.viewAngle / 2, false);
        Vector3 viewAngleB = fw.dirFromAngle(fw.viewAngle / 2, false);

        Handles.color = Color.blue;
        Handles.DrawLine(fw.transform.position, fw.transform.position + viewAngleA * fw.viewRadius);
        Handles.DrawLine(fw.transform.position, fw.transform.position + viewAngleB * fw.viewRadius);

        Handles.color = Color.red;
        foreach(Transform visibleTargets in fw.visibleTargets)
        {
            Handles.DrawLine(fw.transform.position, visibleTargets.position);
        }
    }
}
