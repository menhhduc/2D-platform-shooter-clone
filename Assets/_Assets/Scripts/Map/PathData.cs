using System;
using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;



[CreateAssetMenu(fileName = "MapData", menuName = "Scriptable Objects/MapData")]
public class PathData : ScriptableObject
{
    public PathShape shape;
    public float moveSpeed;
    public bool loopPath;
    public PathType type = PathType.CatmullRom;
    public PathMode mode = PathMode.TopDown2D;
}
