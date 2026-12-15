using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeadFish: MonoBehaviour
{
    [SerializeField] public int ScalesLeft;
    public bool HasHead;
    public bool HasFins;
    public bool MiniGameDone;

    void Start()
    {
        HasFins = true;
        HasHead = true;
        MiniGameDone = false;   
    }

   
    void Update()
    {
        if(HasHead == false && HasFins == false && ScalesLeft == 0)
        {
         MiniGameDone = true;
        }
        if(MiniGameDone == true)
        {
            SceneManager.UnloadSceneAsync("ScaleMinigame");

            Scene overworld = SceneManager.GetSceneByName("Main");
            foreach (GameObject root in overworld.GetRootGameObjects())
            {
                root.SetActive(true);
            }
        }
    }
}
