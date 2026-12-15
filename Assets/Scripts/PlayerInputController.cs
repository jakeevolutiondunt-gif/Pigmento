using UnityEngine;

public class PlayerInputController : MonoBehaviour
{
    public FlaskMixer flaskMixer;

    private void Update()
    {
        if (flaskMixer == null) return;

        if (Input.GetKeyDown(KeyCode.A))
            flaskMixer.AddPigment(PigmentType.Red);

        if (Input.GetKeyDown(KeyCode.S))
            flaskMixer.AddPigment(PigmentType.Yellow);

        if (Input.GetKeyDown(KeyCode.D))
            flaskMixer.AddPigment(PigmentType.Blue);

        if (Input.GetKeyDown(KeyCode.Space))
            flaskMixer.ClearFlask();
    }
}
