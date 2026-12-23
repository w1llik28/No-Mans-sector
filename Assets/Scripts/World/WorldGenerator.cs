using UnityEngine;

namespace NoMansSector
{
    public class WorldGenerator : MonoBehaviour
    {
        public int seed = 481516;
        public float chunkSize = 64;
        public float Height(float x,float z) => (Mathf.PerlinNoise((x+seed)*.012f,(z-seed)*.012f)-.5f)*2.2f + Mathf.PerlinNoise(x*.035f,z*.035f)*.35f;
        public GameObject CreateChunk(int cx,int cz)
        {
            var root=new GameObject($"Sector {cx}, {cz}"); root.transform.SetParent(transform);
            var ground=GameObject.CreatePrimitive(PrimitiveType.Plane); ground.name="Ground"; ground.transform.SetParent(root.transform,false); ground.transform.localPosition=new Vector3(cx*chunkSize,0,cz*chunkSize); ground.transform.localScale=Vector3.one*(chunkSize/10f); ground.layer=LayerMask.NameToLayer("Ground");
            var r=new System.Random(unchecked(seed+cx*73856093+cz*19349663));
            for(int i=0;i<8;i++){float x=(float)r.NextDouble()*chunkSize-chunkSize/2,z=(float)r.NextDouble()*chunkSize-chunkSize/2; var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name="Basalt cover";o.transform.SetParent(root.transform);o.transform.position=new Vector3(cx*chunkSize+x,Height(cx*chunkSize+x,cz*chunkSize+z)+1,cz*chunkSize+z);o.transform.localScale=new Vector3(3,2+(float)r.NextDouble()*3,3);o.GetComponent<Renderer>().material.color=new Color(.18f,.2f,.23f);}
            ground.GetComponent<Renderer>().material.color=new Color(.38f,.34f,.27f);return root;
        }
    }
}
