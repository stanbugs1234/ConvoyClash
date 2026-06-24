using UnityEngine;
using ConvoyClash.Cards;
using ConvoyClash.Battle;

namespace ConvoyClash.Units
{
    public class BuildingUnit : UnitBase
    {
        bool _isRevealed = true;
        [SerializeField] Renderer[] _renderers;

        public bool IsRevealed => _isRevealed;

        public void InitializeHidden()
        {
            _isRevealed = false;
            SetRenderersVisible(false);
        }

        public void Reveal()
        {
            _isRevealed = true;
            SetRenderersVisible(true);
        }

        void SetRenderersVisible(bool visible)
        {
            foreach (var r in _renderers)
                r.enabled = visible;
        }

        protected override UnitBase FindTarget()
        {
            return null;
        }
    }
}
