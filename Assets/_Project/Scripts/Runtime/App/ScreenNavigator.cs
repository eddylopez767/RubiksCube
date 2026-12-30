using System;
using System.Collections.Generic;

namespace RubiksCube.Runtime.App
{
    public sealed class ScreenNavigator
    {
        private readonly Stack<ScreenId> _stack = new Stack<ScreenId>();

        public event Action<ScreenId> ScreenChanged;

        public ScreenId Current { get; private set; } = ScreenId.Onboarding;

        public void ResetTo(ScreenId screen)
        {
            _stack.Clear();
            SetCurrent(screen);
        }

        public void Navigate(ScreenId screen)
        {
            _stack.Push(Current);
            SetCurrent(screen);
        }

        public bool TryGoBack(out ScreenId screen)
        {
            if (_stack.Count == 0)
            {
                screen = Current;
                return false;
            }

            screen = _stack.Pop();
            SetCurrent(screen);
            return true;
        }

        private void SetCurrent(ScreenId screen)
        {
            Current = screen;
            ScreenChanged?.Invoke(screen);
        }
    }
}