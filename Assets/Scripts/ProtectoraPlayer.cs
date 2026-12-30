using UnityEngine;
[RequireComponent(typeof(CharacterController))]
public class ProtectoraPlayer : MonoBehaviour {
 public float walkSpeed=3.2f, runSpeed=5.4f, gravity=-22f;
 CharacterController controller; Vector3 velocity;
 void Awake(){controller=GetComponent<CharacterController>();}
 void Update(){
  float x=Input.GetAxisRaw("Horizontal"),z=Input.GetAxisRaw("Vertical");
  Vector3 input=Vector3.ClampMagnitude(new Vector3(x,0,z),1);
  bool run=Input.GetKey(KeyCode.LeftShift);
  Transform cam=Camera.main?Camera.main.transform:null;
  Vector3 f=cam?Vector3.ProjectOnPlane(cam.forward,Vector3.up).normalized:Vector3.forward;
  Vector3 r=cam?Vector3.ProjectOnPlane(cam.right,Vector3.up).normalized:Vector3.right;
  Vector3 move=f*input.z+r*input.x;
  if(move.sqrMagnitude>.01f) transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(move),12*Time.deltaTime);
  controller.Move(move*(run?runSpeed:walkSpeed)*Time.deltaTime);
  if(controller.isGrounded&&velocity.y<0)velocity.y=-2;
  velocity.y+=gravity*Time.deltaTime;controller.Move(velocity*Time.deltaTime);
 }
}