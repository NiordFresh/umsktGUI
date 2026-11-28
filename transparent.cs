using System;
using System.Windows;
using System.Windows.Input;

namespace umsktgui
{
    public static class TransparentEffect
    {
        private static Window _window;

        public static void Attach(Window window)
        {
            _window = window;
        }

        public static void OnDragStart()
        {
            _window.Opacity = 0.5;
        }

        public static void OnDragEnd()
        {
            _window.Opacity = 1.0;
        }
    }
}
