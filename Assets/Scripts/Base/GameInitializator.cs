using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class GameInitializator : MonoBehaviour
{
    [SerializeField] private BuildingGrid _buildingGrid;
    [FormerlySerializedAs("_buildingManager")] [SerializeField] private BuildManager buildManager;
    [SerializeField] private SaveLoadManager _saveLoadManager;
    [SerializeField] private RemoveBuildingManager _removeBuildingManager;
    private void Awake()
    {
        _buildingGrid.Init();
        buildManager.Init();
        _removeBuildingManager.Init();
        
        _saveLoadManager.LoadGame();
    }
}
