using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using Zenject;
using System;

public class CubeFactoringWithPool : MonoBehaviour, IFactory<object, Cube>
{
    [SerializeField]
    private List<Cube> cubes;
    private Transform cubePattern;
    [SerializeField]
    private Cube prefab;
    [Inject]
    private DiContainer container;


    public Cube Create(object param)
    {
        Cube newCube = cubes.Find(b => !b.gameObject.activeSelf);

        if (newCube == null)
        {
            newCube = container.InstantiatePrefabForComponent<Cube>(prefab, transform);
            cubes.Add(newCube);
        }

        if(param is Vector3 position)
        {
            newCube.transform.position = position;
        }

        return newCube;
    }

    internal void ClearAll()
    {
        foreach (Cube cube in cubes)
        {
            Destroy(cube.gameObject);
        }
        cubes.Clear();
        GC.Collect();
    }

    private void OnDestroy()
    {
        ClearAll();
    }
}
