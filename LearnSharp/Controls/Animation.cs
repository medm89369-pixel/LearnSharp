using System;
using System.Windows.Forms;

namespace LearnSharp.Controls
{
    /// <summary>
    /// A tiny animation engine used by ALL custom controls (hover colors, count-up numbers,
    /// growing bars, sliding panels...).
    ///
    /// HOW IT WORKS: a System.Windows.Forms.Timer fires about every 15 ms ON THE UI THREAD
    /// (so no async and no threads are needed). On every tick we calculate how much of the
    /// duration has passed (0.0 to 1.0), "ease" it so the movement slows down at the end,
    /// and move Value from the start value toward the target. The control listens to Tick
    /// and simply repaints itself with the new Value.
    /// </summary>
    public class Animation : IDisposable
    {
        private readonly Timer timer = new Timer();
        private float startValue;
        private float targetValue;
        private float currentValue;
        private int durationMs;
        private int startTick;

        /// <summary>Raised on every step of the animation (the control should repaint).</summary>
        public event EventHandler Tick;

        /// <summary>Raised once when the animation reached its target.</summary>
        public event EventHandler Finished;

        /// <summary>Creates an animation that starts at the given value.</summary>
        public Animation(float initialValue)
        {
            currentValue = initialValue;
            targetValue = initialValue;
            timer.Interval = 15;   // about 60 frames per second
            timer.Tick += new EventHandler(this.Timer_Tick);
        }

        /// <summary>Creates an animation that starts at 0.</summary>
        public Animation() : this(0f)
        {
        }

        /// <summary>The current (animated) value.</summary>
        public float Value
        {
            get { return currentValue; }
        }

        /// <summary>The value the animation is moving to.</summary>
        public float Target
        {
            get { return targetValue; }
        }

        /// <summary>True while the timer is running.</summary>
        public bool IsRunning
        {
            get { return timer.Enabled; }
        }

        /// <summary>
        /// Starts moving from the CURRENT value to a new target.
        /// Starting from the current value means a hover animation can turn around smoothly.
        /// </summary>
        public void AnimateTo(float target, int duration)
        {
            if (duration <= 0)
            {
                SetValue(target);
                return;
            }
            startValue = currentValue;
            targetValue = target;
            durationMs = duration;
            startTick = Environment.TickCount;
            timer.Start();
        }

        /// <summary>Jumps to a value immediately, without animation.</summary>
        public void SetValue(float value)
        {
            timer.Stop();
            startValue = value;
            targetValue = value;
            currentValue = value;
            RaiseTick();
        }

        /// <summary>One timer step: calculate the eased progress and the new value.</summary>
        private void Timer_Tick(object sender, EventArgs e)
        {
            int elapsed = Environment.TickCount - startTick;
            float progress = Math.Min(1f, elapsed / (float)durationMs);
            currentValue = startValue + (targetValue - startValue) * EaseOutCubic(progress);
            RaiseTick();

            if (progress >= 1f)
            {
                timer.Stop();
                currentValue = targetValue;
                if (Finished != null)
                {
                    Finished(this, EventArgs.Empty);
                }
            }
        }

        private void RaiseTick()
        {
            if (Tick != null)
            {
                Tick(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// "Ease out": fast at the beginning, slow at the end, which feels natural.
        /// The formula 1 - (1 - t)^3 turns a straight line into a soft curve.
        /// </summary>
        public static float EaseOutCubic(float t)
        {
            float inverse = 1f - t;
            return 1f - inverse * inverse * inverse;
        }

        /// <summary>Stops and frees the timer.</summary>
        public void Dispose()
        {
            timer.Stop();
            timer.Dispose();
        }
    }
}
