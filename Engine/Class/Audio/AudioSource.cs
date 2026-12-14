using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MonoAudio = Microsoft.Xna.Framework.Audio;

namespace MonoEngine.Audio
{
    public class AudioCalculation
    {
        private const float SPEED_OF_SOUND = 343.0f;

        public virtual float CalculateDistanceAttenuation(float distance, float minDistance, float maxDistance)
        {
            if (distance <= minDistance) return 1.0f;
            if (distance >= maxDistance) return 0.0f;
            float t = (distance - minDistance) / (maxDistance - minDistance);
            return MathHelper.Max(1.0f - t, 0.0f);
        }

        public virtual float CalculateDopplerPitch(float sourceVelocityAlongRadial, float listenerVelocityAlongRadial, float originalPitch, float dopplerScale)
        {
            float factor = (SPEED_OF_SOUND + listenerVelocityAlongRadial)
                         / (SPEED_OF_SOUND + sourceVelocityAlongRadial);
            float scaledFactor = 1.0f + (factor - 1.0f) * dopplerScale;
            float result = (1.0f + originalPitch) * scaledFactor - 1.0f;
            return MathHelper.Clamp(result, -1.0f, 1.0f);
        }

        public virtual float CalculateVolumeFactor(float distance, float minDistance, float maxDistance, float volume, float dopplerPitch)
        {
            float attenuation = CalculateDistanceAttenuation(distance, minDistance, maxDistance);
            return volume * attenuation;
        }
    }
}

namespace MonoEngine.Class
{
    public sealed class AudioSource : Behaviour
    {
        public MonoAudio.SoundEffect Clip;

        public Vector2 Velocity = Vector2.Zero;

        public float Volume = 1.0f;
        public float Pitch = 0.0f;
        public bool Loop = false;
        public float MinDistance = 250.0f;
        public float MaxDistance = 5000.0f;
        public float DopplerScale = 1.0f;

        public AudioVelocityUpdateMode Mode = AudioVelocityUpdateMode.Update;

        public Audio.AudioCalculation AudioCalculation = new Audio.AudioCalculation();

        public Transform transform;

        private readonly List<MonoAudio.SoundEffectInstance> instances = new List<MonoAudio.SoundEffectInstance>();

        private MonoAudio.SoundEffectInstance instance;

        private Vector2 lastPosition = Vector2.Zero;

        private bool isPlaying = false;
        public bool IsPlaying => isPlaying;

        private bool is3D = false;
        public bool Is3D
        {
            get
            {
                return is3D;
            }
            set
            {
                if (Started)
                {
                    return;
                }
                is3D = value;
            }
        }

        public override void Start()
        {
            if (is3D)
            {
                transform = GetOrAddComponent<Transform>();
                lastPosition = transform.Position;
            }
        }

        public void Play()
        {
            if (Clip == null)
            {
                return;
            }

            Stop();

            instance = Clip.CreateInstance();
            instance.Volume = Volume;
            instance.Pitch = Pitch;
            instance.IsLooped = Loop;

            instances.Add(instance);
            instance.Play();
            isPlaying = true;
        }

        public void PlayNoneBlock()
        {
            if (Clip == null)
            {
                return;
            }

            MonoAudio.SoundEffectInstance tempInstance = Clip.CreateInstance();
            tempInstance.Volume = Volume;
            tempInstance.Pitch = Pitch;
            tempInstance.IsLooped = false;

            instances.Add(tempInstance);
            tempInstance.Play();
            isPlaying = true;
        }

        public void Stop()
        {
            for (int i = instances.Count - 1; i >= 0; i--)
            {
                MonoAudio.SoundEffectInstance inst = instances[i];
                if (AudioInstanceExist())
                {
                    inst.Stop();
                    inst.Dispose();
                }
                instances.RemoveAt(i);
            }
            instance = null;
            isPlaying = false;
        }

        public void Pause()
        {
            for (int i = instances.Count - 1; i >= 0; i--)
            {
                MonoAudio.SoundEffectInstance inst = instances[i];
                if (AudioInstanceExist() && inst.State == MonoAudio.SoundState.Playing)
                {
                    inst.Pause();
                }
            }
            isPlaying = false;
        }

        public void Resume()
        {
            for (int i = instances.Count - 1; i >= 0; i--)
            {
                MonoAudio.SoundEffectInstance inst = instances[i];
                if (AudioInstanceExist() && inst.State == MonoAudio.SoundState.Paused)
                {
                    inst.Resume();
                }
            }
            isPlaying = instances.Count > 0;
        }

        public override void Update(GameTime gameTime)
        {
            if (!Is3DValid())
            {
                return;
            }

            if (Mode == AudioVelocityUpdateMode.Update)
            {
                CalculateVelocity(gameTime);
            }

            for (int i = instances.Count - 1; i >= 0; i--)
            {
                MonoAudio.SoundEffectInstance inst = instances[i];

                if (inst == null || inst.IsDisposed)
                {
                    instances.RemoveAt(i);
                    continue;
                }

                UpdateDopplerAndAttenuation(inst);

                if (!inst.IsLooped && inst.State == MonoAudio.SoundState.Stopped)
                {
                    inst.Dispose();
                    instances.RemoveAt(i);
                }
            }

            isPlaying = instances.Count > 0;
        }

        public override void FixedUpdate(GameTime gameTime)
        {
            if (!Is3DValid())
                return;

            if (Mode == AudioVelocityUpdateMode.FixedUpdate)
            {
                CalculateVelocity(gameTime);
            }
        }

        private bool AudioInstanceExist()
        {
            return instance != null && !instance.IsDisposed;
        }

        private bool Is3DValid()
        {
            return is3D && transform;
        }

        private void CalculateVelocity(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (deltaTime > 0f)
            {
                Velocity = (transform.Position - lastPosition) / deltaTime;
            }

            lastPosition = transform.Position;
        }

        private void UpdateDopplerAndAttenuation(MonoAudio.SoundEffectInstance inst)
        {
            AudioListener mainListener = AudioListener.Main;
            if (!mainListener || !mainListener.transform)
            {
                return;
            }

            Vector2 relativePos = transform.Position - mainListener.transform.Position;
            float distance = relativePos.Length();

            float dopplerPitch = Pitch;

            if (distance > 0.001f)
            {
                Vector2 radialDir = relativePos / distance;

                float sourceRadialVel = Vector2.Dot(Velocity, radialDir);
                float listenerRadialVel = Vector2.Dot(mainListener.Velocity, radialDir);

                dopplerPitch = AudioCalculation.CalculateDopplerPitch(sourceRadialVel, listenerRadialVel, Pitch, DopplerScale);
            }

            inst.Volume = AudioCalculation.CalculateVolumeFactor(distance, MinDistance, MaxDistance, Volume, dopplerPitch);
            inst.Pitch = dopplerPitch;
        }

        protected override void OnDestroy()
        {
            Stop();
        }
    }
}