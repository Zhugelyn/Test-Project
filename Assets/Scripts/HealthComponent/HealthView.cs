using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HealthComponent
{
    public class HealthView : MonoBehaviour
    {
        [SerializeField] 
        private Image _image;

        public void FillAmount(float count)
        {
            _image.fillAmount = count / 100f;
        }
    }
}