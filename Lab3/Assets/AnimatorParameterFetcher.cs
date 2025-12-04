using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class AnimatorParameterFetcher : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string url = "https://drive.google.com/uc?export=download&id=1T-7aSNfE1mPn18YYfwyR1kkC3HHdyRz5";

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        StartCoroutine(ChnageAnimatorParams());  
    }

    public IEnumerator ChnageAnimatorParams()
    {
        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                try
                {
                    string responseText = request.downloadHandler.text;
                    ParsedData parsedData = JsonUtility.FromJson<ParsedData>(responseText);

                    animator.SetInteger("CountHoles", parsedData.countHoles);
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"Ошибка обработки данных: {e.Message}");
                }
            }
            else
            {
                Debug.LogError($"Ошибка запроса: ${request.error}");
            }
        }
    }
    
    public class ParsedData
    {
        public int countHoles;
    }
}
