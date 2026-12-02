using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using BattleOfKingdoms.ViewModels;

namespace BattleOfKingdoms.Controls
{
    public partial class UnitSpriteControl : System.Windows.Controls.UserControl
    {
        public static readonly DependencyProperty UnitVmProperty =
            DependencyProperty.Register(nameof(UnitVm), typeof(UnitViewModel),
                typeof(UnitSpriteControl), new PropertyMetadata(null, OnUnitVmChanged));
        public static readonly DependencyProperty FacingRightProperty =
            DependencyProperty.Register(nameof(FacingRight), typeof(bool),
                typeof(UnitSpriteControl), new PropertyMetadata(true, OnFacingChanged));

        public UnitViewModel? UnitVm { get => (UnitViewModel?)GetValue(UnitVmProperty); set => SetValue(UnitVmProperty, value); }
        public bool FacingRight      { get => (bool)GetValue(FacingRightProperty);      set => SetValue(FacingRightProperty, value); }

        public UnitSpriteControl() { InitializeComponent(); }

        private static void OnUnitVmChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is UnitSpriteControl c)
            {
                if (e.OldValue is UnitViewModel ov) ov.PropertyChanged -= c.OnVmPropertyChanged;
                if (e.NewValue is UnitViewModel nv) nv.PropertyChanged += c.OnVmPropertyChanged;
                c.Refresh();
            }
        }
        private static void OnFacingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is UnitSpriteControl c) c.FlipTransform.ScaleX = (bool)e.NewValue ? 1 : -1;
        }

        private void OnVmPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            Dispatcher.BeginInvoke(() =>
            {
                switch (e.PropertyName)
                {
                    case nameof(UnitViewModel.Health):
                    case nameof(UnitViewModel.HpRatio): UpdateHpBar(); break;
                    case nameof(UnitViewModel.IsDamaged) when UnitVm?.IsDamaged == true:
                        PlayDamageFlash(); UnitVm.IsDamaged = false; break;
                    case nameof(UnitViewModel.IsHealed) when UnitVm?.IsHealed == true:
                        PlayHealFlash(); UnitVm.IsHealed = false; break;
                    case nameof(UnitViewModel.IsDead):
                        DeathMark.Visibility  = UnitVm?.IsDead == true ? Visibility.Visible : Visibility.Collapsed;
                        Opacity               = UnitVm?.IsDead == true ? 0.35 : 1.0; break;
                    case nameof(UnitViewModel.IsActive):
                        ActiveRing.Visibility = UnitVm?.IsActive == true ? Visibility.Visible : Visibility.Collapsed; break;
                    case nameof(UnitViewModel.BuffNames):
                    case nameof(UnitViewModel.BuffTag):
                        if (UnitVm != null)
                        {
                            UnitSpritePainter.Draw(SpriteBody, UnitVm.Name, UnitVm.BuffNames);
                            UpdateBuffTags();
                        }
                        break;
                }
            });
        }

        public void Refresh()
        {
            if (UnitVm == null) return;
            // Рисуем спрайт через общий рисовальщик (тот же код, что в каталоге)
            UnitSpritePainter.Draw(SpriteBody, UnitVm.Name, UnitVm.BuffNames);
            UpdateHpBar();
            UpdateBuffTags();
            DeathMark.Visibility  = UnitVm.IsDead   ? Visibility.Visible : Visibility.Collapsed;
            ActiveRing.Visibility = UnitVm.IsActive  ? Visibility.Visible : Visibility.Collapsed;
            Opacity               = UnitVm.IsDead   ? 0.35 : 1.0;
            FlipTransform.ScaleX  = FacingRight ? 1 : -1;
        }

        private void UpdateHpBar()
        {
            if (UnitVm == null) return;
            double ratio = UnitVm.HpRatio;
            HpBarFill.Width = Math.Max(1, 58 * ratio);
            var hpColor = ratio > 0.5
                ? System.Windows.Media.Color.FromRgb(0x44, 0xBB, 0x55)
                : ratio > 0.25
                    ? System.Windows.Media.Color.FromRgb(0xDD, 0xBB, 0x22)
                    : System.Windows.Media.Color.FromRgb(0xCC, 0x33, 0x22);
            HpBarFill.Background = new System.Windows.Media.SolidColorBrush(hpColor);
            HpText.Text = $"{UnitVm.Health}/{UnitVm.MaxHealth}";
        }

        private void UpdateBuffTags()
        {
            BuffPanel.Children.Clear();
            if (UnitVm == null) return;
            foreach (var buff in UnitVm.BuffNames)
            {
                var tag = new System.Windows.Controls.Border
                {
                    Background = new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(0x22, 0x44, 0x88)),
                    BorderBrush = new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(0x44, 0x88, 0xFF)),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(3, 1, 3, 1), Margin = new Thickness(0, 0, 2, 0),
                    Child = new System.Windows.Controls.TextBlock
                    {
                        Text = buff switch { "Щит" => "Щ", "Шлем" => "Ш", "Конь" => "К", "Копьё" => "К", _ => buff[..1] },
                        FontSize = 9,
                        Foreground = new System.Windows.Media.SolidColorBrush(
                            System.Windows.Media.Color.FromRgb(0x44, 0x88, 0xFF))
                    }
                };
                BuffPanel.Children.Add(tag);
            }
        }

        private void PlayDamageFlash()
        {
            var sb = new Storyboard();
            var anim = new DoubleAnimationUsingKeyFrames();
            anim.KeyFrames.Add(new DiscreteDoubleKeyFrame(0.7, KeyTime.FromTimeSpan(TimeSpan.Zero)));
            anim.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(300))));
            Storyboard.SetTarget(anim, DamageFlash);
            Storyboard.SetTargetProperty(anim, new PropertyPath(OpacityProperty));
            sb.Children.Add(anim); sb.Begin();
        }
        private void PlayHealFlash()
        {
            var sb = new Storyboard();
            var anim = new DoubleAnimationUsingKeyFrames();
            anim.KeyFrames.Add(new DiscreteDoubleKeyFrame(0.5, KeyTime.FromTimeSpan(TimeSpan.Zero)));
            anim.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(400))));
            Storyboard.SetTarget(anim, HealFlash);
            Storyboard.SetTargetProperty(anim, new PropertyPath(OpacityProperty));
            sb.Children.Add(anim); sb.Begin();
        }
    }
}
