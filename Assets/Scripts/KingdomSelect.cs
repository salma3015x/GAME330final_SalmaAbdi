using UnityEngine;
using System.Collections.Generic;
//using DG.Tweening;
using UnityEngine.UI;

public class KingdomSelect : MonoBehaviour
{

    void Start()
    {
        
    }

   
    void Update()
    {
        
    }




//DEFINITIONS, FUNCTIONS, ETC, FML

    //defining Kingdom class/game object
    public class Kingdom
    {
        public string name;
        public float x;
        public float y;
        [HideInInspector]
        public Transform visualPoint;
    }

    //starter kingdoms for testing
    //public Kingdom flowerKingdom{}







    //list of kingdoms - add kingdoms later fml
    public List<Kingdom> kingdoms;


    //public void SpawnKingdomPoint(Kingdom k)
    



}
