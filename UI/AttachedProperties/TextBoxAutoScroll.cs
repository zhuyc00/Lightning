using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace UI.AttachedProperties
{
    public static class TextBoxAutoScroll
    {
        public static readonly DependencyProperty AutoScrollProperty =
            DependencyProperty.RegisterAttached(
                "AutoScroll",
                typeof(bool),
                typeof(TextBoxAutoScroll),
                new PropertyMetadata(false, OnAutoScrollChanged));

        public static bool GetAutoScroll(DependencyObject obj)
            => (bool)obj.GetValue(AutoScrollProperty);

        public static void SetAutoScroll(DependencyObject obj, bool value)
            => obj.SetValue(AutoScrollProperty, value);

        private static void OnAutoScrollChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not TextBox tb) return;

            tb.TextChanged -= OnTextChanged;

            if ((bool)e.NewValue)
            {
                tb.TextChanged += OnTextChanged;

                // 初始加载时也滚到底
                tb.Dispatcher.BeginInvoke(
                    DispatcherPriority.Background,
                    new Action(tb.ScrollToEnd));
            }
        }

        private static void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is not TextBox tb) return;

            // 等文本布局完成后再滚到底，避免差一行
            tb.Dispatcher.BeginInvoke(
                DispatcherPriority.Background,
                new Action(tb.ScrollToEnd));
        }
    }
}
