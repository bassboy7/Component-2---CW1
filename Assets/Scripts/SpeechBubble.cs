using TMPro;
using UnityEngine;

public class SpeechBubble : MonoBehaviour
{
    [SerializeField] Transform root;
    [SerializeField] TextMeshPro textMesh;


    private float hideTime = 0f;


    void Start()
    {
        textMesh.text = "";
        root.gameObject.SetActive(false);
    }
    void Update()
    {
        FaceCamera();
        UpdateText();
    }

    float EstimateReadingDuration (string msg)
    {
        float duration = msg.Length * 0.1f;

        return Mathf.Max(duration, 1.5f);
    }

   // public void Say(string msg)

   // {
       // Say(msg, EstimateReadingDuration(msg));
    //}

    //public virtual void Say(string msg, float duration)

   //{
        //hideTime = Time.time + duration;

       //textMesh.text = msg;

       // root.gameObject.SetActive(true);
    //}//


    void UpdateText()
    {
        if (Time.time >= hideTime)
        {
            textMesh.text = "";
            root.gameObject.SetActive (false);
        }
    }
    void FaceCamera()
    {
        root.forward = Camera.main.transform.forward;
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("yo");
            root.gameObject.SetActive(true);
        }   
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("goodbyen");
            UpdateText();
        }
    }
}
