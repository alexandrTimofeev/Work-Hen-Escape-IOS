using System.Collections;
using UnityEngine;

public class SpawnbleObject : MonoBehaviour
{
    public string IDCreater { get; private set; }

    public void Init (string id)
    {
        IDCreater = id;
    }
}