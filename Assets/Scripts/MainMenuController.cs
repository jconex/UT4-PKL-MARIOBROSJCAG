using UnityEngine;

public class MainMenuController : MonoBehaviour
{
   // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            //SceneManager.LoadScene("Level1");
            ManejadorDeEscenas.Instance.LoadScene("Level1");
    }
}
