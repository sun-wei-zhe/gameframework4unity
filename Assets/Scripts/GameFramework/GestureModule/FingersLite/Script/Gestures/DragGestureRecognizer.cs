//
// Fingers Gestures
// (c) 2015 Digital Ruby, LLC
// http://www.digitalruby.com
// Source code may be used for personal or commercial projects.
// Source code may NOT be redistributed or sold.
// 

using System;

namespace DigitalRubyShared
{
    /// <summary>
    /// A drag gesture detects touch movement after a brief initial touch
    /// </summary>
    public class DragGestureRecognizer : DigitalRubyShared.GestureRecognizer
    {
        private bool isDragging;
        private float startX, startY;

        private void ProcessTouches(bool resetFocus)
        {
            bool firstFocus = CalculateFocus(CurrentTrackedTouches, resetFocus);

            if (State == GestureRecognizerState.Began || State == GestureRecognizerState.Executing)
            {
                SetState(GestureRecognizerState.Executing);
            }
            else if (firstFocus)
            {
                SetState(GestureRecognizerState.Possible);
            }
            else if (State == GestureRecognizerState.Possible && TrackedTouchCountIsWithinRange)
            {
                float distance = Distance(FocusX - startX, FocusY - startY);

                if (distance >= ThresholdUnits)
                {
                    isDragging = true;
                    SetState(GestureRecognizerState.Began);
                }
            }
        }

        protected override void TouchesBegan(System.Collections.Generic.IEnumerable<GestureTouch> touches)
        {
            isDragging = false;
            
            CalculateFocus(CurrentTrackedTouches);
            startX = FocusX;
            startY = FocusY;
            
            SetState(GestureRecognizerState.Possible);
        }

        protected override void TouchesMoved()
        {
            ProcessTouches(false);
        }

        protected override void TouchesEnded()
        {
            if (isDragging && (State == GestureRecognizerState.Began || State == GestureRecognizerState.Executing))
            {
                ProcessTouches(false);
                SetState(GestureRecognizerState.Ended);
            }
            else
            {
                SetState(GestureRecognizerState.Failed);
            }
        }

        protected override void StateChanged()
        {
            base.StateChanged();

            if (State == GestureRecognizerState.Failed || State == GestureRecognizerState.Ended)
            {
                isDragging = false;
            }
        }

        /// <summary>
        /// Constructor
        /// </summary>
        public DragGestureRecognizer()
        {
            ThresholdUnits = 0.01f;          // How far to move before drag starts
            MinimumDurationSeconds = 0.1f;   // Minimum time before drag can start
            MaximumDurationSeconds = 2.0f;   // Maximum time to wait for drag start
            isDragging = false;
        }

        /// <summary>
        /// How many units away the touch must move to start dragging - default is 0.2
        /// </summary>
        public float ThresholdUnits { get; private set; }

        /// <summary>
        /// Minimum duration in seconds before drag can start - default is 0.1
        /// </summary>
        public float MinimumDurationSeconds { get; private set; }

        /// <summary>
        /// Maximum duration in seconds to wait for drag start - default is 2.0
        /// </summary>
        public float MaximumDurationSeconds { get; private set; }

        /// <summary>
        /// Whether the gesture is currently dragging
        /// </summary>
        public bool IsDragging => isDragging;

        /// <summary>
        /// Starting X position of the drag
        /// </summary>
        public float StartX => startX;

        /// <summary>
        /// Starting Y position of the drag
        /// </summary>
        public float StartY => startY;
    }
}