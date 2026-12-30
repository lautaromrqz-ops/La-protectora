using UnityEngine;
public class ProtectoraCamera:MonoBehaviour{
 public Transform target; public float distance=4.4f,pitch=12,shoulderOffset=.42f;
 Vector3 vel;float yaw;int finger=-1;
 void Start(){if(target)yaw=target.eulerAngles.y;}
 void LateUpdate(){
  if(!target)return;
  if(Input.GetMouseButton(1)){yaw+=Input.GetAxis("Mouse X")*6;pitch-=Input.GetAxis("Mouse Y")*4;}
  for(int i=0;i<Input.touchCount;i++){Touch t=Input.GetTouch(i);if(finger<0&&t.phase==TouchPhase.Began&&t.position.x>Screen.width*.48f)finger=t.fingerId;if(t.fingerId==finger){if(t.phase==TouchPhase.Moved){yaw+=t.deltaPosition.x*.12f;pitch-=t.deltaPosition.y*.12f;}if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled)finger=-1;}}
  pitch=Mathf.Clamp(pitch,-12,55);Vector3 focus=target.position+Vector3.up*1.65f;
  Vector3 desired=focus+target.right*shoulderOffset+Quaternion.Euler(pitch,yaw,0)*Vector3.back*distance;
  Vector3 ray=desired-focus;if(Physics.SphereCast(focus,.22f,ray.normalized,out RaycastHit hit,ray.magnitude,~0,QueryTriggerInteraction.Ignore))desired=focus+ray.normalized*Mathf.Max(.35f,hit.distance-.12f);
  transform.position=Vector3.SmoothDamp(transform.position,desired,ref vel,.075f);
  transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(focus-transform.position),1-Mathf.Exp(-14*Time.deltaTime));
 }
}