using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;

public class FlyingEnemyPath : MonoBehaviour
{
    [Header("Path Settings")]
    public PathData pathData;
    public bool flipAtPathEnd = true;

    private Vector3[] pathPoints;
    private Tween pathTween;
    private bool isFollowingPath = false;
    private bool isReversed = false;
    private Vector3[] reversedPathPoints;

    void Start()
    {
        if (pathData != null)
        {
            InitializePath();
        }
    }

    public void SetPathData(PathData newPathData)
    {
        pathData = newPathData;
        if (gameObject.activeInHierarchy)
        {
            InitializePath();
        }
    }

    private void InitializePath()
    {
        if (pathData == null) return;
        pathPoints = GetPathEnemy(pathData.shape);
        if (pathPoints != null && pathPoints.Length > 0)
        {
            CreateReversedPath();
            StartFollowingPath();
        }
    }

    private void CreateReversedPath()
    {
        if (pathPoints == null || pathPoints.Length <= 0) return;

        reversedPathPoints = new Vector3[pathPoints.Length];
        for (int i = 0; i < pathPoints.Length; i++)
        {
            reversedPathPoints[i] = pathPoints[pathPoints.Length - 1 - i];
        }
    }

    public void StartFollowingPath()
    {
        if ((pathPoints == null || pathPoints.Length <= 1) &&
            (reversedPathPoints == null || reversedPathPoints.Length <= 1) ||
            isFollowingPath) return;

        isFollowingPath = true;
        if (pathTween != null && pathTween.IsActive())
        {
            pathTween.Kill();
        }

        Vector3[] currentPath = isReversed ? reversedPathPoints : pathPoints;

        pathTween = transform.DOPath(
            currentPath,
            pathData.moveSpeed,
            pathData.type,
            pathData.mode
        ).SetEase(Ease.Linear);

        if (pathData.loopPath)
        {
            pathTween.SetLoops(-1, LoopType.Restart);
        }
        else if (flipAtPathEnd)
        {
            pathTween.OnComplete(OnPathComplete);
        }
    }

    private void OnPathComplete()
    {
        FlipEnemy();
        isReversed = !isReversed;
        isFollowingPath = false;
        StartFollowingPath();
    }

    private void FlipEnemy()
    {
        transform.Rotate(0, 180f, 0);
        EnemyProperties enemyProps = GetComponent<EnemyProperties>();
        if (enemyProps != null)
        {
            enemyProps.direction *= -1;
        }
    }

    public void StopFollowingPath()
    {
        if (pathTween != null && pathTween.IsActive())
        {
            pathTween.Pause();
            isFollowingPath = false;
        }
    }

    public void ResumeFollowingPath()
    {
        if (pathTween != null)
        {
            pathTween.Play();
            isFollowingPath = true;
        }
    }

    public Vector3[] GetPathEnemy(PathShape path)
    {
        if (path == PathShape.A)
        {
            Vector3[] points = new Vector3[]
            {
                new Vector3(4, 6),
                new Vector3(2, 4),
                new Vector3(-4, 4)
            };
            return points;
        }
        if (path == PathShape.B)
        {
            Vector3[] points = new Vector3[]
            {
                new Vector3(14, 3),
                new Vector3(15, 2),
                new Vector3(11, 0)
            };
            return points;
        }
        if (path == PathShape.C)
        {
            Vector3[] points = new Vector3[]
            {
                
            };
            return points;
        }
        if (path == PathShape.D)
        {
            Vector3[] points = new Vector3[]
            {
                
            };
            return points;
        }
        if (path == PathShape.E)
        {
            Vector3[] points = new Vector3[]
            {
                
            };
            return points;
        }
        return null;
    }

    private void OnDestroy()
    {
        if (pathTween != null && pathTween.IsActive())
        {
            pathTween.Kill();
        }
    }
}