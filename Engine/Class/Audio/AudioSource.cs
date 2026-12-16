using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MonoAudio = Microsoft.Xna.Framework.Audio;

namespace MonoEngine.Audio
{
    /// <summary>
    /// Default 3D audio math provider, handling distance attenuation and doppler pitch shifts.
    /// </summary>
    public class AudioCalculation
    {
        private const float SPEED_OF_SOUND = 343.0f;

        /// <summary>
        /// Calculates linear distance attenuation, returning 1.0 within min distance and 0.0 beyond max distance.
        /// </summary>
        public virtual float CalculateDistanceAttenuation(float distance, float minDistance, float maxDistance)
        {
            if (distance <= minDistance)
            {
                return 1.0f;
            }

            if (distance >= maxDistance)
            {
                return 0.0f;
            }

            float t = (distance - minDistance) / (maxDistance - minDistance);
            return MathHelper.Max(1.0f - t, 0.0f);
        }

        /// <summary>
        /// Calculates a doppler-shifted pitch value based on radial velocities of source and listener.
        /// </summary>
        public virtual float CalculateDopplerPitch(float sourceVelocityAlongRadial, float listenerVelocityAlongRadial, float originalPitch, float dopplerScale)
        {
            float factor = (SPEED_OF_SOUND + listenerVelocityAlongRadial)
                         / (SPEED_OF_SOUND + sourceVelocityAlongRadial);

            float scaledFactor = 1.0f + (factor - 1.0f) * dopplerScale;
            float result = (1.0f + originalPitch) * scaledFactor - 1.0f;

            return MathHelper.Clamp(result, -1.0f, 1.0f);
        }

        /// <summary>
        /// Calculates the final volume factor from distance-based attenuation and base volume.
        /// </summary>
        public virtual float CalculateVolumeFactor(float distance, float minDistance, float maxDistance, float volume, float dopplerPitch)
        {
            float attenuation = CalculateDistanceAttenuation(distance, minDistance, maxDistance);
            return volume * attenuation;
        }
    }
}

namespace MonoEngine.Class
{
    /// <summary>
    /// A spatial audio source that plays SoundEffect clips with optional 3D attenuation and doppler effects.
    /// </summary>
    public sealed class AudioSource : Behaviour
    {
        /// <summary>
        /// The sound effect clip to play.
        /// </summary>
        public MonoAudio.SoundEffect Clip;

        /// <summary>
        /// Current velocity of the source in units per second, used for doppler calculation.
        /// </summary>
        public Vector2 Velocity = Vector2.Zero;

        /// <summary>
        /// Base playback volume before attenuation.
        /// </summary>
        public float Volume = 1.0f;

        /// <summary>
        /// Base pitch offset before doppler shift.
        /// </summary>
        public float Pitch = 0.0f;

        /// <summary>
        /// Whether playback should loop.
        /// </summary>
        public bool Loop = false;

        /// <summary>
        /// Distance within which volume is at full strength.
        /// </summary>
        public float MinDistance = 250.0f;

        /// <summary>
        /// Distance beyond which volume drops to zero.
        /// </summary>
        public float MaxDistance = 5000.0f;

        /// <summary>
        /// Scales the intensity of the doppler effect.
        /// </summary>
        public float DopplerScale = 1.0f;

        /// <summary>
        /// Controls whether velocity is sampled during Update or FixedUpdate.
        /// </summary>
        public AudioVelocityUpdateMode Mode = AudioVelocityUpdateMode.Update;

        /// <summary>
        /// The calculation strategy used for attenuation and doppler. Assign a subclass to override behavior.
        /// </summary>
        public Audio.AudioCalculation AudioCalculation = new Audio.AudioCalculation();

        /// <summary>
        /// The transform used for 3D positional audio.
        /// </summary>
        public Transform transform;

        private readonly List<MonoAudio.SoundEffectInstance> instances = new List<MonoAudio.SoundEffectInstance>();

        private MonoAudio.SoundEffectInstance instance;

        private Vector2 lastPosition = Vector2.Zero;

        private bool isPlaying = false;

        /// <summary>
        /// Whether any instance is currently tracked as playing.
        /// </summary>
        public bool IsPlaying
        {
            get
            {
                return isPlaying;
            }
        }

        private bool is3D = false;

        /// <summary>
        /// Enables or disables 3D positional audio. Cannot be changed after the component has started.
        /// </summary>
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

        /// <summary>
        /// Plays the clip as a tracked, stoppable instance. Stops any previously tracked playback first.
        /// </summary>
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

        /// <summary>
        /// Plays the clip as a one-shot fire-and-forget instance, ignoring Loop.
        /// </summary>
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

        /// <summary>
        /// Stops and disposes all tracked instances.
        /// </summary>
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

        /// <summary>
        /// Pauses all currently playing instances.
        /// </summary>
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

        /// <summary>
        /// Resumes all paused instances.
        /// </summary>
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
            {
                return;
            }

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