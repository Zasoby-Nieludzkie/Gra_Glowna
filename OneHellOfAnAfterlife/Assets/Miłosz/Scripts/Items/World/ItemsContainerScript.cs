using System.Collections.Generic;
using UnityEngine;

public class ItemsContainerScript : MonoBehaviour
{
    [SerializeField] private SphereCollider itemInteractor;
    
    private Dictionary<string, GameObject> items = new Dictionary<string, GameObject>();

    void Awake()
    {
        foreach (Transform child in transform)
        {
            string id = child.gameObject.GetComponent<WorldItemScript>().ID;
            items.Add(id, child.gameObject);
        }
    }

    public void HideItem(string ID)
    {
        items[ID].SetActive(false);
    }

    public void ShowItem(string ID)
    {
        var item = items[ID];
        
        item.SetActive(true);
        
        MoveToRandomPosition(item.transform);
    }
    
    

    private void MoveToRandomPosition(Transform item)
    {
        Vector3 randomPoint = Random.insideUnitSphere * itemInteractor.radius;

        randomPoint = itemInteractor.center + new Vector3(randomPoint.x, 0, randomPoint.z);

        item.position = itemInteractor.transform.TransformPoint(randomPoint);
    }
}
