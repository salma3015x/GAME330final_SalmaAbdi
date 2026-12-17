using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine.UI;
using Unity.VisualScripting;
using JetBrains.Annotations;


public class KingdomSelect : MonoBehaviour
{
    public class Kingdom
    {
        public string name;
        //[Range(-180,180)]
        public float z; //horizontal placement
        //[Range (-89,89)]
        public float y; 
        public Material material; 
        //[HideInInspector]
        //public Transform visualPoint;
    }

    public List<Kingdom> kingdoms = new List<Kingdom>(); //declare list to store & load kingdoms

    //[Header("Public References")] 
    public GameObject kingdomPointPrefab; //add prefab in inspector
    //public GameObject kingdomButtonPrefab;
    public Transform modelTransform; //add from scene (globe)
    //public Transform kingdomButtonsContainer;

    public GameObject camPivot; //track cam. pivot
    private GameObject kingdom;

    
    
    public Kingdom currKingdom;

    public int kIndex = 0;
    public int k = 0;


    void Start () {
    currKingdom = new Kingdom();

    //define each kingdom & add to list

    Kingdom iceKingdom = new Kingdom
    {
        name = "Tundra",
        z = 65f,
        y = 130f,
        material = Resources.Load<Material>("Materials/redMat")
        
    };
    kingdoms.Add(iceKingdom);

        Kingdom rainforestKingdom = new Kingdom
    {
        name = "Rainforest",
        z = -10,
        y = 40f, //horizontal placement
        material = Resources.Load<Material>("Materials/redMat")
    
    };
    kingdoms.Add(rainforestKingdom);

    Kingdom desertKingdom = new Kingdom
    {
        name = "Desert Kingdom",
        z = 20,
        y = -40f, //horizontal placement
        material = Resources.Load<Material>("Materials/redMat")
    
    };
    kingdoms.Add(desertKingdom);



    UpdateKingdomVals();


    

            //map each kingdom out in the list
        foreach (Kingdom k in kingdoms)
        {
            SpawnKingdomPoint(k);
        }
       
    }


	

    void Update(){
        SetCurrentKingdom(); //check for player scrolling
        LookAtKingdom();
        UpdateKingdomVals();
        LookAtKingdom();



    }



    private void SetCurrentKingdom()
    {
        if ((Input.GetKeyDown(KeyCode.LeftArrow)) && (kIndex != 0)) //if not on the last kindom already, can keep going l
    {
        Debug.Log("Left Arrow - next kingdom");
        kIndex--; //next kingdom to left

        //set currKingdom based on index
        currKingdom.name = kingdoms[kIndex].name;
        currKingdom.z = kingdoms[kIndex].z;
        currKingdom.y = kingdoms[kIndex].y;
        currKingdom.material = kingdoms[kIndex].material;
        UpdateKingdomVals();
    }
        else if ((Input.GetKeyDown(KeyCode.RightArrow)) && (kIndex + 1 != kingdoms.Count)) //if not on the last kindom already, can keep going right
    {
        Debug.Log("Right Arrow - next kingdom");
        kIndex++; //next kingdom to right
        UpdateKingdomVals();

    }

        
    }





private void SpawnKingdomPoint(Kingdom k)
{
    kingdom = Instantiate(kingdomPointPrefab); // instantiate points on map, child of globe
    kingdom.transform.position = Vector3.zero;
    kingdom.transform.localEulerAngles = new Vector3(0f, k.y, k.z);
}

    private void LookAtKingdom()
    {
        
        //rotate camera pivot to curr kingdom x and y values W DOTWEEN FOR SMOOTH
        camPivot.transform.DOLocalRotate(new Vector3(0f, currKingdom.y, currKingdom.z),0.5f);

    }

        public void UpdateKingdomVals()
    {
        currKingdom.name = kingdoms[kIndex].name;
        currKingdom.z = kingdoms[kIndex].z;
        currKingdom.y = kingdoms[kIndex].y;
        currKingdom.material = kingdoms[kIndex].material;
    }


    






}




        
