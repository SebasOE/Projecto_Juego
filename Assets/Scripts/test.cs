using UnityEngine;
using TMPro;
public class test : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    int currentCounter=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        text.text = "Counter: 0";
    }

    // Update is called once per frame
    public void UpdateCounter(int counter)
    {
        currentCounter += counter;
        text.text = "Counter: " + currentCounter.ToString();
    }
}
