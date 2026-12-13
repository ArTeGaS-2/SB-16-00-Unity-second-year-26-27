using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenu;

    public void SetPause()
    {
        Time.timeScale = 0f; // зупинка внутрішньоігрового часу
        pauseMenu.SetActive(true);
    }
    public void UnsetPause()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1f; // відновити плин часу
    }

    private void Update()
    {
        if (pauseMenu.activeSelf // Якщо стоїть пауза
            && Input.GetKeyDown(KeyCode.Escape)) // і якщо натиснуто Esc
        {
            UnsetPause(); // Знімає паузу
        }
        else if (!pauseMenu.activeSelf // Перевіряє зворотню умову, не перетворює
            && Input.GetKeyDown(KeyCode.Escape))
        {
            SetPause(); // Встановлює паузу
        }
    }
}
