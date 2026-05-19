using System;
using System.Media;

namespace Project_4
{
    // Simple music manager using System.Media.SoundPlayer (WAV files only)
    public class MusicManager : IDisposable
    {
        private SoundPlayer? player;
        private bool disposed = false;

        public bool IsPlaying { get; private set; }

        public void Play(string path, bool loop = false)
        {
            Stop();
            try
            {
                player = new SoundPlayer(path);
                if (loop)
                {
                    player.PlayLooping();
                }
                else
                {
                    player.Play();
                }
                IsPlaying = true;
            }
            catch (Exception)
            {
                IsPlaying = false;
                throw;
            }
        }

        public void Stop()
        {
            try
            {
                if (player != null)
                {
                    player.Stop();
                    player.Dispose();
                    player = null;
                }
            }
            catch { }
            finally
            {
                IsPlaying = false;
            }
        }

        public void Dispose()
        {
            if (disposed) return;
            Stop();
            disposed = true;
        }
    }
}
