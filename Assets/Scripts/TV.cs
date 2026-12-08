using UnityEngine;

public class TV : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public MeshRenderer rend;
    private Material screenMat;
    private AudioSource audioSource;
    private FPController player;
    bool tvOn = true;
    void Start()
    {
        screenMat = rend.materials[1];
        audioSource = GetComponent<AudioSource>();
        player = GameObject.Find("Player").GetComponent<FPController>();
    }

    // Update is called once per frame
    void Update()
    {
        if ((Input.GetMouseButtonDown(0) || Input.GetKeyDown(player.interactKey)) && player.ObjectInFocus.name == "TV")
        {
            ToggleTV();
        }
    }

    private void ToggleTV()
    {
        tvOn = !tvOn;
        if (tvOn)
        {
            screenMat.SetColor("_BaseColor", Color.white);
            screenMat.EnableKeyword("_EMISSION");
            audioSource.mute = false;
        }
        else
        {
            screenMat.SetColor("_BaseColor", Color.black);
            screenMat.DisableKeyword("_EMISSION");
            audioSource.mute = true;
        }
    }
}
