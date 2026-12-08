using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitch : MonoBehaviour
{
    public void ToGameScene()
    {
        SceneManager.LoadScene(1);
    }
    public void ToMenuScene()
    {
        SceneManager.LoadScene(0);
    }
}
