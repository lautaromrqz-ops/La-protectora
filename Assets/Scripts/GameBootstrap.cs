using UnityEngine;
using System.Collections.Generic;

/// <summary>Creates a self-contained playable first-pass scene when the project starts.</summary>
public class GameBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsureGame()
    {
        if (FindObjectOfType<GameBootstrap>() == null)
            new GameObject("LA PROTECTORA - Game Bootstrap").AddComponent<GameBootstrap>();
    }

    private void Start()
    {
        if (FindObjectOfType<ProtectoraPlayer>() != null) return;
        BuildLighting();
        BuildCity();
        BuildPlayer();
        BuildCats();
        new GameObject("Mobile Controls").AddComponent<MobileControls>();
        new GameObject("Game Session").AddComponent<GameSession>();
    }

    private void BuildLighting()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(.48f, .48f, .52f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(.55f, .59f, .63f);
        RenderSettings.fogDensity = .008f;
        var sun = new GameObject("1930s Afternoon Sun").AddComponent<Light>();
        sun.type = LightType.Directional; sun.intensity = 1.25f;
        sun.transform.rotation = Quaternion.Euler(42f, -32f, 0f);
        sun.shadows = LightShadows.Soft;
    }

    private void BuildCity()
    {
        Material street = Mat("Wet cobblestone", new Color(.19f,.21f,.23f));
        Material sidewalk = Mat("Worn limestone", new Color(.43f,.42f,.38f));
        Material brick = Mat("Warm brick", new Color(.38f,.22f,.18f));
        Material cream = Mat("Art Deco plaster", new Color(.68f,.59f,.45f));
        Material dark = Mat("Window frames", new Color(.09f,.12f,.15f));
        MakeCube("Cobblestone street", new Vector3(0,-.25f,0), new Vector3(34,.5f,34), street);
        MakeCube("West sidewalk", new Vector3(-8.5f,.02f,0), new Vector3(3,.25f,34), sidewalk);
        MakeCube("East sidewalk", new Vector3(8.5f,.02f,0), new Vector3(3,.25f,34), sidewalk);
        // Distinct stepped Art Deco facades, not image planes.
        for (int side=-1; side<=1; side+=2)
        for (int i=0;i<5;i++)
        {
            float z=-13f+i*6.5f; float x=side*12f;
            float h=7f+(i%3)*1.2f;
            MakeCube("Art Deco building", new Vector3(x,h*.5f,z), new Vector3(6,h,5.7f), i%2==0?brick:cream);
            MakeCube("Stepped rooftop", new Vector3(x,h+.45f,z), new Vector3(4.5f,.9f,4.4f), cream);
            for(int row=0;row<2;row++) for(int col=0;col<2;col++)
                MakeCube("Recessed shop window",new Vector3(x-side*3.04f,1.8f+row*2.4f,z-1.25f+col*2.35f),new Vector3(.08f,1.35f,1.25f),dark);
            MakeCube("Shop awning",new Vector3(x-side*3.35f,3.0f,z),new Vector3(.65f,.18f,3.3f),Mat("Muted burgundy",new Color(.31f,.12f,.12f)));
        }
        // Street lamps and benches give scale and landmarks.
        for(int z=-12;z<=12;z+=8) for(int side=-1;side<=1;side+=2)
        {
            Vector3 p=new Vector3(side*7.6f,0,z);
            MakeCylinder("Vintage lamp post",p+Vector3.up*2f,.09f,4f,Mat("Aged brass",new Color(.24f,.19f,.11f)));
            MakeSphere("Lamp globe",p+Vector3.up*4.15f,.25f,Mat("Warm glass",new Color(1f,.78f,.42f),true));
        }
        MakeCube("Small square",new Vector3(0,-.03f,22),new Vector3(30,.2f,13),sidewalk);
        for(int i=0;i<18;i++)
        {
            float x=Random.Range(-13f,13f), z=Random.Range(17f,27f);
            MakeSphere("Planter shrub",new Vector3(x,.55f,z),Random.Range(.5f,.9f),Mat("Leaf green",new Color(.16f,.28f,.17f)));
        }
    }

    private void BuildPlayer()
    {
        GameObject p=new GameObject("Protagonist - temporary rig");
        p.transform.position=new Vector3(0,0,-4);
        var cc=p.AddComponent<CharacterController>(); cc.height=1.8f; cc.radius=.32f; cc.center=new Vector3(0,.9f,0);
        var body=GameObject.CreatePrimitive(PrimitiveType.Capsule); body.name="Protagonist body"; body.transform.SetParent(p.transform);
        body.transform.localPosition=new Vector3(0,.9f,0); body.transform.localScale=new Vector3(.68f,.9f,.45f);
        body.GetComponent<Collider>().enabled=false; body.GetComponent<Renderer>().material=Mat("1930s coat - placeholder",new Color(.22f,.25f,.29f));
        var head=GameObject.CreatePrimitive(PrimitiveType.Sphere); head.name="Protagonist head"; head.transform.SetParent(p.transform);
        head.transform.localPosition=new Vector3(0,1.85f,0); head.transform.localScale=new Vector3(.43f,.48f,.42f);
        head.GetComponent<Collider>().enabled=false; head.GetComponent<Renderer>().material=Mat("Skin",new Color(.72f,.49f,.36f));
        p.AddComponent<ProtectoraPlayer>();
        var camObj=new GameObject("Third Person Camera"); var cam=camObj.AddComponent<Camera>(); cam.tag="MainCamera";
        camObj.AddComponent<AudioListener>(); var follow=camObj.AddComponent<ProtectoraCamera>(); follow.target=p.transform;
    }

    private void BuildCats()
    {
        Color[] coats={new Color(.78f,.35f,.12f),new Color(.12f,.12f,.14f),new Color(.65f,.65f,.65f),new Color(.88f,.84f,.72f),new Color(.45f,.3f,.2f)};
        Vector3[] spots={new Vector3(3,0,2),new Vector3(-4,0,7),new Vector3(5,0,-10),new Vector3(-6,0,-5),new Vector3(1,0,13)};
        for(int i=0;i<spots.Length;i++)
        {
            GameObject cat=new GameObject("Street cat " +(i+1)); cat.transform.position=spots[i];
            Material fur=Mat("Cat coat",coats[i]);
            CatVisual(cat.transform,fur);
            var ai=cat.AddComponent<CatBehaviour>(); ai.Initialize("Gato callejero",i%2==0?CatTemperament.Cautious:CatTemperament.Curious);
        }
    }

    private void CatVisual(Transform root,Material fur)
    {
        Part(root,"Body",new Vector3(0,.35f,0),new Vector3(.8f,.45f,1.15f),fur);
        Part(root,"Head",new Vector3(0,.62f,.58f),new Vector3(.62f,.58f,.58f),fur);
        Part(root,"Ear L",new Vector3(-.2f,.99f,.48f),new Vector3(.22f,.34f,.18f),fur);
        Part(root,"Ear R",new Vector3(.2f,.99f,.48f),new Vector3(.22f,.34f,.18f),fur);
        Material eye=Mat("Eyes",new Color(.78f,.67f,.3f));
        Part(root,"Eye L",new Vector3(-.16f,.68f,.84f),new Vector3(.09f,.1f,.05f),eye);
        Part(root,"Eye R",new Vector3(.16f,.68f,.84f),new Vector3(.09f,.1f,.05f),eye);
        Part(root,"Tail",new Vector3(0,.48f,-.7f),new Vector3(.13f,.15f,.65f),fur).transform.localRotation=Quaternion.Euler(25,0,0);
        for(int i=0;i<4;i++) Part(root,"Paw",new Vector3((i%2==0?-.24f:.24f),.16f,i<2?.35f:-.35f),new Vector3(.19f,.25f,.2f),fur);
    }
    private GameObject Part(Transform parent,string name,Vector3 pos,Vector3 scale,Material mat)
    { var o=GameObject.CreatePrimitive(PrimitiveType.Sphere); o.name=name; o.transform.SetParent(parent); o.transform.localPosition=pos; o.transform.localScale=scale; o.GetComponent<Renderer>().material=mat; o.GetComponent<Collider>().enabled=false; return o; }
    private GameObject MakeCube(string n,Vector3 p,Vector3 s,Material m)
    { var o=GameObject.CreatePrimitive(PrimitiveType.Cube); o.name=n; o.transform.position=p; o.transform.localScale=s; o.GetComponent<Renderer>().material=m; return o; }
    private GameObject MakeSphere(string n,Vector3 p,float s,Material m)
    { var o=GameObject.CreatePrimitive(PrimitiveType.Sphere); o.name=n; o.transform.position=p; o.transform.localScale=Vector3.one*s; o.GetComponent<Renderer>().material=m; return o; }
    private GameObject MakeCylinder(string n,Vector3 p,float r,float h,Material m)
    { var o=GameObject.CreatePrimitive(PrimitiveType.Cylinder); o.name=n; o.transform.position=p; o.transform.localScale=new Vector3(r,h*.5f,r); o.GetComponent<Renderer>().material=m; return o; }
    private Material Mat(string n,Color c,bool emission=false)
    { var m=new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard")); m.name=n; m.color=c; if(emission){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",c*1.5f);} return m; }
}