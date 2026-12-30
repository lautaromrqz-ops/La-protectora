using UnityEngine;
public enum CatTemperament{Curious,Cautious,Shy,Friendly}
public class CatBehaviour:MonoBehaviour{
 public string catName="Gato";public CatTemperament temperament;[Range(0,100)]public float trust=15,hunger=65,health=85;public bool rescued;
 Vector3 home,target;float next;
 public void Initialize(string n,CatTemperament t){catName=n;temperament=t;home=transform.position;target=home;}
 void Start(){home=transform.position;target=home;}
 void Update(){if(rescued)return;var p=FindObjectOfType<ProtectoraPlayer>();if(!p)return;float d=Vector3.Distance(transform.position,p.transform.position);
  if(d<2.2f&&trust<45&&temperament!=CatTemperament.Friendly)target=transform.position+(transform.position-p.transform.position).normalized*3;
  else if(Time.time>next){target=home+new Vector3(Random.Range(-2.5f,2.5f),0,Random.Range(-2.5f,2.5f));next=Time.time+Random.Range(3,7);}
  Vector3 delta=target-transform.position;delta.y=0;if(delta.magnitude>.18f){transform.position+=delta.normalized*(d<2.2f?2.2f:.55f)*Time.deltaTime;transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(delta),6*Time.deltaTime);}
  hunger=Mathf.Clamp(hunger+Time.deltaTime*.08f,0,100);
 }
 public void Feed(){hunger=Mathf.Max(0,hunger-35);trust=Mathf.Min(100,trust+12);}
 public void Pet(){trust=Mathf.Min(100,trust+8);}
 public void Rescue(){rescued=true;trust=100;}
}