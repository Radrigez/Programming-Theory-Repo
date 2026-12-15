using System.Collections;
using UnityEngine;

namespace CodeBase.CameraLogic
{
    public class CortainLoading : MonoBehaviour
    {
        public CanvasGroup canvasGroup;

        private void Awake()
        {
            DontDestroyOnLoad(target: this.gameObject);
            canvasGroup.alpha = 1;
        }

        public void Show()
        {
            gameObject.SetActive(value: true);
            canvasGroup.alpha = 1;
        }
        public void Hide() => StartCoroutine(routine: FideIn());

        private IEnumerator FideIn()
        {
            while (canvasGroup.alpha > 0)
            {
                canvasGroup.alpha -= 0.01f;
                yield return new WaitForSeconds(seconds: 0.01f);
            }
            gameObject.SetActive(value: false);
        }
    }
}