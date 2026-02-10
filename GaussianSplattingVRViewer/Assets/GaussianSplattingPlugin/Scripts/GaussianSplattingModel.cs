using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class GaussianSplattingModel : MonoBehaviour
{
    public string modelFilePath = "";
    public Bounds cropBox;
    private GaussianSplatting gs;

    [SerializeField]
    private GameObject avatarRoot;
    [SerializeField]
    private Vector3 rotationFactor = new Vector3(180f, 180f, 0);

    private void Awake()
    {
        gs = FindObjectOfType<GaussianSplatting>();
        gs.RegisterModel(this);

        avatarRoot = GameObject.Find("AvatarRoot");
    }

    private void OnDestroy()
    {
        gs.UnRegisterModel(this);
    }

    void LateUpdate()
    {
        transform.position = avatarRoot.transform.position;
        transform.rotation = avatarRoot.transform.rotation;
        transform.localScale = avatarRoot.transform.localScale;

        Quaternion flipRotation = Quaternion.Euler(rotationFactor);
        transform.rotation = avatarRoot.transform.rotation * flipRotation;
    }
}
