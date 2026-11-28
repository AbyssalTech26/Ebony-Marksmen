using UnityEngine;
using UnityEngine.Rendering;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public GameObject hitUI; //prefab

    private void Awake()
    {
        Instance = this;
    }

    public void InstantiateHitUI()
    {
        Instantiate(hitUI, transform); //spawn(instantiate) the prefab wihtin the transform of the canvas
    }
}
