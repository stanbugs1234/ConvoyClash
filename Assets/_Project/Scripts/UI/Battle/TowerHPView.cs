using UnityEngine;
using UnityEngine.UI;
using ConvoyClash.Towers;

namespace ConvoyClash.UI.Battle
{
    public class TowerHPView : MonoBehaviour
    {
        [SerializeField] Image[] _guardPostIcons;
        [SerializeField] Image _hqIcon;
        [SerializeField] Color _aliveColor = Color.white;
        [SerializeField] Color _destroyedColor = Color.gray;

        TowerBase[] _guardPosts;
        TowerBase _hq;

        public void Initialize(TowerBase[] guardPosts, TowerBase hq)
        {
            _guardPosts = guardPosts;
            _hq = hq;

            foreach (var p in guardPosts)
                p.OnDestroyed += _ => RefreshIcons();
            hq.OnDestroyed += _ => RefreshIcons();

            RefreshIcons();
        }

        void RefreshIcons()
        {
            for (int i = 0; i < _guardPostIcons.Length; i++)
            {
                bool alive = i < _guardPosts.Length && _guardPosts[i].IsAlive;
                _guardPostIcons[i].color = alive ? _aliveColor : _destroyedColor;
            }
            _hqIcon.color = _hq.IsAlive ? _aliveColor : _destroyedColor;
        }
    }
}
