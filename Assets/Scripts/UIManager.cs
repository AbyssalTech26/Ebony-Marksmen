using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public GameObject hitUI; //prefab
    public GameObject deathUI;
    public TextMeshProUGUI ammoText;

    private void Awake()
    {
        Instance = this;
    }

    public void InstantiateHitUI()
    {
        Instantiate(hitUI, transform); //spawn(instantiate) the prefab wihtin the transform of the canvas
    }

    public void Respawn() //call when click respawn button
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void EnableDeathUI() //call when die 
    {
        deathUI.SetActive(true);
    }
}
