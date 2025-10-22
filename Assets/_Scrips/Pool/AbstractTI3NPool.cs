using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AbstractTI3NPool : TI3NMono
{
    [SerializeField] protected List<Transform> prefabs;
    [SerializeField] protected List<Transform> poolObjs;
    [SerializeField] protected Transform holder;

    protected override void LoadComponents()
    {
        this.prefabs.Clear();
        foreach(Transform prefab in this.transform.GetChild(0))
        {
            prefab.gameObject.SetActive(false);
            this.prefabs.Add(prefab);
        }
        this.holder = this.transform.GetChild(1);
    }

    public virtual Transform Spawn(string prefabName, Vector3 spawnPos, Quaternion rotation)
    {
        Transform prefab = this.GetPrefabByName(prefabName);
        if (prefab == null)
        {
            Debug.LogWarning("Không tìm th?y prefab có tên: " + prefabName);
            return null;
        }
        Transform obj = this.GetObjectFromPool(prefab);
        obj.parent = this.holder;
        obj.SetPositionAndRotation(spawnPos, rotation);
        obj.gameObject.SetActive(true);
        return obj;
    }

    private Transform GetPrefabByName(string prefabName)
    {
        foreach (Transform prefab in this.prefabs)
        {
            if (prefab.name.Equals(prefabName))
            {
                return prefab;
            }
        }
        return null;
    }

    private Transform GetObjectFromPool(Transform prefab)
    {
        foreach (Transform obj in this.poolObjs)
        {
            if (obj.name.Equals(prefab.name))
            {
                this.poolObjs.Remove(obj);
                return obj;
            }
        }
        Transform newObject = Instantiate(prefab);
        newObject.name = prefab.name;
        return newObject;
    }

    public virtual void Release(Transform obj)
    {
        this.poolObjs.Add(obj);
        obj.gameObject.SetActive(false);
    }
}
