using System;

namespace ConvoyClash.Core
{
    public class StateMachine
    {
        IState _current;

        public IState Current => _current;
        public event Action<IState, IState> OnStateChanged;

        public void ChangeState(IState next)
        {
            _current?.OnExit();
            var previous = _current;
            _current = next;
            _current?.OnEnter();
            OnStateChanged?.Invoke(previous, _current);
        }

        public void Tick(float deltaTime)
        {
            _current?.OnUpdate(deltaTime);
        }
    }
}
