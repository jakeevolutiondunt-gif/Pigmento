using UnityEngine;

public class PlayerInputController : MonoBehaviour
{
    public FlaskMixer flaskMixer;
    public GameLoopManager gameLoopManager;

    private void Update()
    {
        if (flaskMixer == null) return;

        if (gameLoopManager != null && (gameLoopManager.IsPaused || gameLoopManager.IsGameOver))
            return;

        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.A))
            flaskMixer.AddPigment(PigmentType.Red);

        if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.S))
            flaskMixer.AddPigment(PigmentType.Yellow);

        if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.D))
            flaskMixer.AddPigment(PigmentType.Blue);

        if (Input.GetKeyDown(KeyCode.Alpha4) || Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.Space))
            flaskMixer.ClearFlask();
    }
}