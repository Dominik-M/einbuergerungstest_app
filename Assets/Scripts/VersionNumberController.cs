using UnityEngine;
using UnityEngine.UI;

public class VersionNumberController : MonoBehaviour
{
    void Start()
    {
        GetComponent<Text>().text = "v" + Application.version;
    }

}
