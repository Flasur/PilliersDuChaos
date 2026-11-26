using UnityEngine;
using UnityEngine.SceneManagement;

public class MonScript : MonoBehaviour
{

    public void ChangeLaScene(string nomDeLaScene)
    {
        SceneManager.LoadScene(nomDeLaScene);
    }
}
