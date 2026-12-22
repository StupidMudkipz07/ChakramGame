using UnityEngine;
using System.Collections.Generic;
public class Persistent : MonoBehaviour
{
    [SerializeField] string identifier;

    static Dictionary<string, GameObject> persistentObjects = new();

    private void Awake()
    {
        if (string.IsNullOrWhiteSpace(identifier))
        {
            Debug.LogError("Persistent object identifier is missing.", gameObject);
            return;
        }

        if (persistentObjects.TryGetValue(identifier, out var existingObject))
        {
            if (existingObject == null)
            {
                persistentObjects[identifier] = gameObject;
                DontDestroyOnLoad(gameObject);
            }
            else if (existingObject != gameObject)
            {
                Destroy(gameObject);
            }
        }
        else
        {
            persistentObjects.Add(identifier, gameObject);
            DontDestroyOnLoad(gameObject);
        }
    }
}