using UnityEngine;
using System.Collections;
using System;

public class VisionAgent1 : MonoBehaviour
{
 [SerializeField] float visionRange = 1f;
 [SerializeField] float visionAngle = 45f;
 [SerializeField] float scanSpeed = 60f;
 [SerializeField] float rotationLimit = 60f;
 float totalRotation = 0f;
 int rotationDirection = 1;
 [SerializeField] Transform target;
 [SerializeField] Transform lineOfSightPivot;

  bool detected;

public Action OnDetected;
public Action OnLoseDetection;
 private void Update()
 {
    if (lineOfSightPivot == null) { return; }

    // Gira apenas o pivô da visão; o objeto do inimigo permanece parado.
    float previousRotation = totalRotation;
    totalRotation += rotationDirection * scanSpeed * Time.deltaTime;

    if (totalRotation >= rotationLimit)
    {
        totalRotation = rotationLimit;
        rotationDirection = -1;
    }
    else if (totalRotation <= -rotationLimit)
    {
        totalRotation = -rotationLimit;
        rotationDirection = 1;
    }

    lineOfSightPivot.Rotate(Vector3.up, totalRotation - previousRotation, Space.Self);

    if(target == null) { return;}

    bool b = CheckRange();

    if(b == false) { UnDetected(); return; }
    b = CheckAngle();

    if (b == false) {UnDetected(); return; }

    b = LineOfSightCheck();

    if(b == false)
    {
        UnDetected();
        return;
    }

    Detected();
 }
 private bool LineOfSightCheck()
 {
    VisionPoints visionPoints = target.GetComponent<VisionPoints>();

    if (visionPoints == null || visionPoints.centerOfMass == null) return false;

    Vector3 direction = lineOfSightPivot.forward;
    Ray ray = new Ray(lineOfSightPivot.position, direction);

    RaycastHit hit;
    if(Physics.Raycast(ray, out hit, visionRange)){
        if (hit.transform == target || hit.transform.IsChildOf(target))
        {
            return true;
           
        }
    }
    return false;
 }
 
 private void Detected()
 {
    if(detected == false)
    {
        detected = true;
        //Game Over - Destruindo o jogador
        Destroy(target.gameObject);
        OnDetected?.Invoke();

    }
 }
 private void UnDetected()
 {
    if(detected == true)
    {
        detected = false;
        OnLoseDetection?.Invoke();
    }
 }

 bool CheckRange()
 {
    float distance = Vector3.Distance(transform.position, target.position);

    return distance < visionRange;
 }

 bool CheckAngle()
    {
        Vector3 targetDirection = target.position - lineOfSightPivot.position;
        float angle = Vector3.Angle(targetDirection, lineOfSightPivot.forward);

        return angle < visionAngle;
    }
private void OnDrawGizmosSelected()
{
    Transform pivot = lineOfSightPivot != null ? lineOfSightPivot : transform;
    Gizmos.DrawWireSphere(pivot.position, visionRange);

    Quaternion rotation = Quaternion.AngleAxis(visionAngle, Vector3.up);
    Vector3 endPoint = pivot.position + (rotation * pivot.forward * visionRange);
    Gizmos.DrawLine(pivot.position, endPoint);

    rotation = Quaternion.AngleAxis(-visionAngle, Vector3.up);
    endPoint = pivot.position + (rotation * pivot.forward * visionRange);
    Gizmos.DrawLine(pivot.position, endPoint);
}
}



