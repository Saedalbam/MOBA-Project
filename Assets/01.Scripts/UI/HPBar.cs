using Game.Units.Health;
using UnityEngine;
using UnityEngine.UI;
namespace Game.UI
{
    public class HPBar : MonoBehaviour
    {
        [SerializeField]
        private Image fillImage;

        private IHealthProvider _provider;

        public void Bind(IHealthProvider provider)
        {
            Unbind();

            _provider = provider;

            _provider.OnHpChanged += Refresh;

            Refresh(_provider.CurrentHP, _provider.MaxHP);
        }

        public void Unbind()
        {
            if (_provider == null)
                return;

            _provider.OnHpChanged -= Refresh;

            _provider = null;
        }

        /// <summary>
        /// 풀 반환 전 상태를 초기화합니다.
        /// </summary>
        public void ResetState()
        {
            Unbind();

            fillImage.fillAmount = 1f;
        }

        /// <summary>
        /// 화면 위치를 갱신합니다.
        /// </summary>
        public void SetScreenPosition(Vector3 screenPosition)
        {
            transform.position = screenPosition;
        }

        private void Refresh(float current, float max)
        {
            fillImage.fillAmount = current / max;
        }

        private void OnDestroy()
        {
            Unbind();
        }
    }
}