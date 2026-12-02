using System;
using project_war.Models.Interfaces;

namespace project_war.Models.Observers
{
    /// <summary>
    /// Наблюдатель, воспроизводящий звук при смерти юнита.
    /// Подписывается на событие OnDied.
    /// </summary>
    public class DeathSoundObserver
    {
        public DeathSoundObserver(Engine.Interfaces.IBattlefield battlefield)
        {
            if (battlefield == null) throw new ArgumentNullException(nameof(battlefield));
            battlefield.OnUnitDied += HandleDied;
        }

        private void HandleDied(IUnit unit)
        {
            try
            {
                // Формируем относительный путь: BaseDirectory указывает на папку с .exe файлом
                string soundPath = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "sounds", "fahhh.mp3");
                
                // Fallback, если приложение запускается напрямую из папки с исходниками
                if (!System.IO.File.Exists(soundPath))
                {
                    soundPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "sounds", "fahhh.mp3");
                }

                // Используем NetCoreAudio — эта либа автоматически подберет нужный плеер под Windows, macOS и Linux
                var player = new NetCoreAudio.Player();

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = @"C:\Program Files\ffmpeg-2026-04-26-git-4867d251ad-essentials_build\bin\ffplay.exe",
                    Arguments = $"-nodisp -autoexit \"{soundPath}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true
                });

                _ = player.Play(soundPath); 
            }
            catch 
            {
                // Если звуковая система недоступна, просто игнорируем
            }
        }
    }
}
