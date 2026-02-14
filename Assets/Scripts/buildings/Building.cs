using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class Building : MonoBehaviour
{
    // 1. Взять здание из меню и сделать так чтобы оно следовало за курсором при выборе
    // 2. Сделать постановку здания

    private Vector3 mousePos;
    private GameObject building;
    private GameObject tower;
    private bool isBtnClicked = false;
    private bool isCloseBtnClicked = false;

    void Start()
    {
    }

    void FixedUpdate()
    {
        followingMouse();
    }

    public void CloseBtn()
    {
        isCloseBtnClicked = true;
    }

    public void findBuildings(Button constrBuildingButton)
    {
        isBtnClicked = true;
        isCloseBtnClicked = false;
        if (constrBuildingButton.name == "AcidTowerBtn")
        {
            GameObject.Find("LightningTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FreezeTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FireTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("SawmillBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FishermansHutBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("WorkerHouseBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("ResearchCenterBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FenceBtn").GetComponent<Button>().interactable = true;

            building = GameObject.Find("acidTower");
            constrBuildingButton.GetComponent<Button>().interactable = false;

            if (GameObject.Find("fireTower(Clone)") != null)
            {
                Destroy(GameObject.Find("fireTower(Clone)"));
            }
            if (GameObject.Find("freezeTower(Clone)") != null)
            {
                Destroy(GameObject.Find("freezeTower(Clone)"));
            }
            if (GameObject.Find("lightningTower(Clone)") != null)
            {
                Destroy(GameObject.Find("lightningTower(Clone)"));
            }
            if (GameObject.Find("workerHouse(Clone)") != null)
            {
                Destroy(GameObject.Find("workerHouse(Clone)"));
            }
            if (GameObject.Find("researchCenter(Clone)") != null)
            {
                Destroy(GameObject.Find("researchCenter(Clone)"));
            }
            if (GameObject.Find("sawmill(Clone)") != null)
            {
                Destroy(GameObject.Find("sawmill(Clone)"));
            }
            if (GameObject.Find("fishermansHut(Clone)") != null)
            {
                Destroy(GameObject.Find("fishermansHut(Clone)"));
            }
            if (GameObject.Find("fence(Clone)") != null)
            {
                Destroy(GameObject.Find("fence(Clone)"));
            }
        }

        if (constrBuildingButton.name == "FireTowerBtn")
        {
            GameObject.Find("AcidTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("LightningTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FreezeTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("SawmillBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FishermansHutBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("WorkerHouseBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("ResearchCenterBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FenceBtn").GetComponent<Button>().interactable = true;

            building = GameObject.Find("fireTower");
            constrBuildingButton.GetComponent<Button>().interactable = false;

            if (GameObject.Find("acidTower(Clone)") != null)
            {
                Destroy(GameObject.Find("acidTower(Clone)"));
            }
            if (GameObject.Find("freezeTower(Clone)") != null) {
                Destroy(GameObject.Find("freezeTower(Clone)")); 
            }
            if (GameObject.Find("lightningTower(Clone)") != null) {
                Destroy(GameObject.Find("lightningTower(Clone)"));
            }
            if (GameObject.Find("workerHouse(Clone)") != null)
            {
                Destroy(GameObject.Find("workerHouse(Clone)"));
            }
            if (GameObject.Find("researchCenter(Clone)") != null)
            {
                Destroy(GameObject.Find("researchCenter(Clone)"));
            }
            if (GameObject.Find("sawmill(Clone)") != null)
            {
                Destroy(GameObject.Find("sawmill(Clone)"));
            }
            if (GameObject.Find("fishermansHut(Clone)") != null)
            {
                Destroy(GameObject.Find("fishermansHut(Clone)"));
            }
            if (GameObject.Find("fence(Clone)") != null)
            {
                Destroy(GameObject.Find("fence(Clone)"));
            }
        }

        if (constrBuildingButton.name == "FreezeTowerBtn")
        {
            GameObject.Find("AcidTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("LightningTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FireTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("SawmillBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FishermansHutBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("WorkerHouseBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("ResearchCenterBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FenceBtn").GetComponent<Button>().interactable = true;

            building = GameObject.Find("freezeTower");
            constrBuildingButton.GetComponent<Button>().interactable = false;

            if (GameObject.Find("fireTower(Clone)") != null)
            {
                Destroy(GameObject.Find("fireTower(Clone)"));
            }
            if (GameObject.Find("acidTower(Clone)") != null) {
                Destroy(GameObject.Find("acidTower(Clone)")); 
            }
            if (GameObject.Find("lightningTower(Clone)") != null) {
                Destroy(GameObject.Find("lightningTower(Clone)"));
            }
            if (GameObject.Find("workerHouse(Clone)") != null)
            {
                Destroy(GameObject.Find("workerHouse(Clone)"));
            }
            if (GameObject.Find("researchCenter(Clone)") != null)
            {
                Destroy(GameObject.Find("researchCenter(Clone)"));
            }
            if (GameObject.Find("sawmill(Clone)") != null)
            {
                Destroy(GameObject.Find("sawmill(Clone)"));
            }
            if (GameObject.Find("fishermansHut(Clone)") != null)
            {
                Destroy(GameObject.Find("fishermansHut(Clone)"));
            }
            if (GameObject.Find("fence(Clone)") != null)
            {
                Destroy(GameObject.Find("fence(Clone)"));
            }
        }

        if (constrBuildingButton.name == "LightningTowerBtn")
        {
            GameObject.Find("AcidTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FreezeTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FireTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("SawmillBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FishermansHutBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("WorkerHouseBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("ResearchCenterBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FenceBtn").GetComponent<Button>().interactable = true;

            building = GameObject.Find("lightningTower");
            constrBuildingButton.GetComponent<Button>().interactable = false;

            if (GameObject.Find("fireTower(Clone)") != null) {
                Destroy(GameObject.Find("fireTower(Clone)")); 
            }
            if (GameObject.Find("freezeTower(Clone)") != null) {
                Destroy(GameObject.Find("freezeTower(Clone)")); 
            }
            if (GameObject.Find("acidTower(Clone)") != null) {
                Destroy(GameObject.Find("acidTower(Clone)"));
            }
            if (GameObject.Find("workerHouse(Clone)") != null)
            {
                Destroy(GameObject.Find("workerHouse(Clone)"));
            }
            if (GameObject.Find("researchCenter(Clone)") != null)
            {
                Destroy(GameObject.Find("researchCenter(Clone)"));
            }
            if (GameObject.Find("sawmill(Clone)") != null)
            {
                Destroy(GameObject.Find("sawmill(Clone)"));
            }
            if (GameObject.Find("fishermansHut(Clone)") != null)
            {
                Destroy(GameObject.Find("fishermansHut(Clone)"));
            }
            if (GameObject.Find("fence(Clone)") != null)
            {
                Destroy(GameObject.Find("fence(Clone)"));
            }
        }

        if (constrBuildingButton.name == "FenceBtn")
        {
            GameObject.Find("AcidTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FreezeTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FireTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("LightningTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("SawmillBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FishermansHutBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("WorkerHouseBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("ResearchCenterBtn").GetComponent<Button>().interactable = true;

            building = GameObject.Find("fence");
            constrBuildingButton.GetComponent<Button>().interactable = false;

            if (GameObject.Find("fireTower(Clone)") != null)
            {
                Destroy(GameObject.Find("fireTower(Clone)"));
            }
            if (GameObject.Find("freezeTower(Clone)") != null)
            {
                Destroy(GameObject.Find("freezeTower(Clone)"));
            }
            if (GameObject.Find("acidTower(Clone)") != null)
            {
                Destroy(GameObject.Find("acidTower(Clone)"));
            }
            if (GameObject.Find("lightningTower(Clone)") != null)
            {
                Destroy(GameObject.Find("lightningTower(Clone)"));
            }
            if (GameObject.Find("workerHouse(Clone)") != null)
            {
                Destroy(GameObject.Find("workerHouse(Clone)"));
            }
            if (GameObject.Find("researchCenter(Clone)") != null)
            {
                Destroy(GameObject.Find("researchCenter(Clone)"));
            }
            if (GameObject.Find("sawmill(Clone)") != null)
            {
                Destroy(GameObject.Find("sawmill(Clone)"));
            }
            if (GameObject.Find("fishermansHut(Clone)") != null)
            {
                Destroy(GameObject.Find("fishermansHut(Clone)"));
            }
        }

        if (constrBuildingButton.name == "FishermansHutBtn")
        {
            GameObject.Find("AcidTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FreezeTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FireTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("LightningTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("SawmillBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("WorkerHouseBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("ResearchCenterBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FenceBtn").GetComponent<Button>().interactable = true;

            building = GameObject.Find("fishermansHut");
            constrBuildingButton.GetComponent<Button>().interactable = false;

            if (GameObject.Find("fireTower(Clone)") != null)
            {
                Destroy(GameObject.Find("fireTower(Clone)"));
            }
            if (GameObject.Find("freezeTower(Clone)") != null)
            {
                Destroy(GameObject.Find("freezeTower(Clone)"));
            }
            if (GameObject.Find("acidTower(Clone)") != null)
            {
                Destroy(GameObject.Find("acidTower(Clone)"));
            }
            if (GameObject.Find("lightningTower(Clone)") != null)
            {
                Destroy(GameObject.Find("lightningTower(Clone)"));
            }
            if (GameObject.Find("fence(Clone)") != null)
            {
                Destroy(GameObject.Find("fence(Clone)"));
            }
            if (GameObject.Find("workerHouse(Clone)") != null)
            {
                Destroy(GameObject.Find("workerHouse(Clone)"));
            }
            if (GameObject.Find("researchCenter(Clone)") != null)
            {
                Destroy(GameObject.Find("researchCenter(Clone)"));
            }
            if (GameObject.Find("sawmill(Clone)") != null)
            {
                Destroy(GameObject.Find("sawmill(Clone)"));
            }
        }

        if (constrBuildingButton.name == "WorkerHouseBtn")
        {
            GameObject.Find("AcidTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FreezeTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FireTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("LightningTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("SawmillBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FishermansHutBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("ResearchCenterBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FenceBtn").GetComponent<Button>().interactable = true;

            building = GameObject.Find("workerHouse");
            constrBuildingButton.GetComponent<Button>().interactable = false;

            if (GameObject.Find("fireTower(Clone)") != null)
            {
                Destroy(GameObject.Find("fireTower(Clone)"));
            }
            if (GameObject.Find("freezeTower(Clone)") != null)
            {
                Destroy(GameObject.Find("freezeTower(Clone)"));
            }
            if (GameObject.Find("acidTower(Clone)") != null)
            {
                Destroy(GameObject.Find("acidTower(Clone)"));
            }
            if (GameObject.Find("lightningTower(Clone)") != null)
            {
                Destroy(GameObject.Find("lightningTower(Clone)"));
            }
            if (GameObject.Find("fence(Clone)") != null)
            {
                Destroy(GameObject.Find("fence(Clone)"));
            }
            if (GameObject.Find("researchCenter(Clone)") != null)
            {
                Destroy(GameObject.Find("researchCenter(Clone)"));
            }
            if (GameObject.Find("sawmill(Clone)") != null)
            {
                Destroy(GameObject.Find("sawmill(Clone)"));
            }
            if (GameObject.Find("fishermansHut(Clone)") != null)
            {
                Destroy(GameObject.Find("fishermansHut(Clone)"));
            }
        }

        if (constrBuildingButton.name == "ResearchCenterBtn")
        {
            GameObject.Find("AcidTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FreezeTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FireTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("LightningTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("SawmillBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FishermansHutBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("WorkerHouseBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FenceBtn").GetComponent<Button>().interactable = true;

            building = GameObject.Find("researchCenter");
            constrBuildingButton.GetComponent<Button>().interactable = false;

            if (GameObject.Find("fireTower(Clone)") != null)
            {
                Destroy(GameObject.Find("fireTower(Clone)"));
            }
            if (GameObject.Find("freezeTower(Clone)") != null)
            {
                Destroy(GameObject.Find("freezeTower(Clone)"));
            }
            if (GameObject.Find("acidTower(Clone)") != null)
            {
                Destroy(GameObject.Find("acidTower(Clone)"));
            }
            if (GameObject.Find("lightningTower(Clone)") != null)
            {
                Destroy(GameObject.Find("LightningTower(Clone)"));
            }
            if (GameObject.Find("fence(Clone)") != null)
            {
                Destroy(GameObject.Find("fence(Clone)"));
            }
            if (GameObject.Find("workerHouse(Clone)") != null)
            {
                Destroy(GameObject.Find("workerHouse(Clone)"));
            }
            if (GameObject.Find("sawmill(Clone)") != null)
            {
                Destroy(GameObject.Find("sawmill(Clone)"));
            }
            if (GameObject.Find("fishermansHut(Clone)") != null)
            {
                Destroy(GameObject.Find("fishermansHut(Clone)"));
            }
        }

        if (constrBuildingButton.name == "SawmillBtn")
        {
            GameObject.Find("AcidTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FreezeTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FireTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("LightningTowerBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FishermansHutBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("WorkerHouseBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("ResearchCenterBtn").GetComponent<Button>().interactable = true;
            GameObject.Find("FenceBtn").GetComponent<Button>().interactable = true;

            building = GameObject.Find("sawmill");
            constrBuildingButton.GetComponent<Button>().interactable = false;

            if (GameObject.Find("fireTower(Clone)") != null)
            {
                Destroy(GameObject.Find("fireTower(Clone)"));
            }
            if (GameObject.Find("freezeTower(Clone)") != null)
            {
                Destroy(GameObject.Find("freezeTower(Clone)"));
            }
            if (GameObject.Find("acidTower(Clone)") != null)
            {
                Destroy(GameObject.Find("acidTower(Clone)"));
            }
            if (GameObject.Find("lightningTower(Clone)") != null)
            {
                Destroy(GameObject.Find("lightningTower(Clone)"));
            }
            if (GameObject.Find("fence(Clone)") != null)
            {
                Destroy(GameObject.Find("fence(Clone)"));
            }
            if (GameObject.Find("workerHouse(Clone)") != null)
            {
                Destroy(GameObject.Find("workerHouse(Clone)"));
            }
            if (GameObject.Find("researchCenter(Clone)") != null)
            {
                Destroy(GameObject.Find("researchCenter(Clone)"));
            }
            if (GameObject.Find("fishermansHut(Clone)") != null)
            {
                Destroy(GameObject.Find("fishermansHut(Clone)"));
            }
        }

        tower = Instantiate(building, new Vector3(-100, -100, 0), Quaternion.identity);
        
    }

    void followingMouse()
    {
        if (isCloseBtnClicked == false)
        {
            if (isBtnClicked == true)
            {
                // Позиция мышки
                mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                tower.transform.position = new Vector3(mousePos.x, mousePos.y, 0);
            }
        } else
        {
            if (GameObject.Find("fireTower(Clone)") != null)
            {
                Destroy(GameObject.Find("fireTower(Clone)"));
            }
            if (GameObject.Find("freezeTower(Clone)") != null)
            {
                Destroy(GameObject.Find("freezeTower(Clone)"));
            }
            if (GameObject.Find("acidTower(Clone)") != null)
            {
                Destroy(GameObject.Find("acidTower(Clone)"));
            }
            if (GameObject.Find("lightningTower(Clone)") != null)
            {
                Destroy(GameObject.Find("lightningTower(Clone)"));
            }
            if (GameObject.Find("fence(Clone)") != null)
            {
                Destroy(GameObject.Find("fence(Clone)"));
            }
            if (GameObject.Find("workerHouse(Clone)") != null)
            {
                Destroy(GameObject.Find("workerHouse(Clone)"));
            }
            if (GameObject.Find("researchCenter(Clone)") != null)
            {
                Destroy(GameObject.Find("researchCenter(Clone)"));
            }
            if (GameObject.Find("fishermansHut(Clone)") != null)
            {
                Destroy(GameObject.Find("fishermansHut(Clone)"));
            }
            if (GameObject.Find("sawmill(Clone)") != null)
            {
                Destroy(GameObject.Find("sawmill(Clone)"));
            }
        }
    }

}
