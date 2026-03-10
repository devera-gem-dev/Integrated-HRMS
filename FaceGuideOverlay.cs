//using OpenCvSharp;
//using System;
//using System.Drawing;

//namespace Siticone_hrms
//{
//    public class FaceGuideOverlay
//    {
//        private readonly int frameWidth;
//        private readonly int frameHeight;
//        private readonly Rect guideRect;
//        private readonly OpenCvSharp.Point[] ovalPoints;

//        public Rect GuideRect => guideRect;

//        public FaceGuideOverlay(int width, int height)
//        {
//            frameWidth = width;
//            frameHeight = height;

//            // Define oval guide dimensions (centered on frame)
//            int ovalWidth = (int)(width * 0.4);   // 40% of frame width
//            int ovalHeight = (int)(height * 0.55); // 55% of frame height

//            int centerX = width / 2;
//            int centerY = (int)(height * 0.45); // Slightly above center

//            guideRect = new Rect(
//                centerX - ovalWidth / 2,
//                centerY - ovalHeight / 2,
//                ovalWidth,
//                ovalHeight
//            );

//            // Generate oval points for drawing
//            ovalPoints = GenerateOvalPoints(centerX, centerY, ovalWidth / 2, ovalHeight / 2);
//        }

//        private OpenCvSharp.Point[] GenerateOvalPoints(int centerX, int centerY, int radiusX, int radiusY)
//        {
//            var points = new OpenCvSharp.Point[100];
//            for (int i = 0; i < 100; i++)
//            {
//                double angle = 2 * Math.PI * i / 100;
//                int x = centerX + (int)(radiusX * Math.Cos(angle));
//                int y = centerY + (int)(radiusY * Math.Sin(angle));
//                points[i] = new OpenCvSharp.Point(x, y);
//            }
//            return points;
//        }

//        public void DrawGuide(Mat frame, Rect? detectedFace = null, bool showInstructions = true)
//        {
//            // Draw semi-transparent overlay (darken outside the oval)
//            Mat overlay = frame.Clone();
//            overlay *= 0.5; // Darken everything

//            // Create mask for the oval area
//            Mat mask = Mat.Zeros(frameHeight, frameWidth, MatType.CV_8UC1);
//            Cv2.Ellipse(mask,
//                new OpenCvSharp.Point(guideRect.X + guideRect.Width / 2, guideRect.Y + guideRect.Height / 2),
//                new OpenCvSharp.Size(guideRect.Width / 2, guideRect.Height / 2),
//                0, 0, 360, Scalar.White, -1);

//            // Copy original frame to overlay only in oval area
//            frame.CopyTo(overlay, mask);
//            overlay.CopyTo(frame);

//            mask.Dispose();
//            overlay.Dispose();

//            // Determine guide color based on face detection
//            Scalar guideColor;
//            string statusText;
//            FaceAlignment alignment = FaceAlignment.None;

//            if (detectedFace.HasValue)
//            {
//                alignment = CheckFaceAlignment(detectedFace.Value);

//                switch (alignment)
//                {
//                    case FaceAlignment.Perfect:
//                        guideColor = new Scalar(0, 255, 0); // Green
//                        statusText = "✓ PERFECT - Hold Still";
//                        break;
//                    case FaceAlignment.Good:
//                        guideColor = new Scalar(0, 255, 255); // Yellow
//                        statusText = "Almost There";
//                        break;
//                    case FaceAlignment.TooClose:
//                        guideColor = new Scalar(0, 165, 255); // Orange
//                        statusText = "⚠ Move Back";
//                        break;
//                    case FaceAlignment.TooFar:
//                        guideColor = new Scalar(0, 165, 255); // Orange
//                        statusText = "⚠ Move Closer";
//                        break;
//                    case FaceAlignment.OffCenter:
//                        guideColor = new Scalar(0, 165, 255); // Orange
//                        statusText = "⚠ Center Your Face";
//                        break;
//                    default:
//                        guideColor = new Scalar(0, 0, 255); // Red
//                        statusText = "Position Your Face";
//                        break;
//                }
//            }
//            else
//            {
//                guideColor = new Scalar(255, 255, 255); // White
//                statusText = "No Face Detected";
//            }

//            // Draw oval guide
//            Cv2.Ellipse(frame,
//                new OpenCvSharp.Point(guideRect.X + guideRect.Width / 2, guideRect.Y + guideRect.Height / 2),
//                new OpenCvSharp.Size(guideRect.Width / 2, guideRect.Height / 2),
//                0, 0, 360, guideColor, 3);

//            // Draw corner brackets for better visibility
//            DrawCornerBrackets(frame, guideColor);

//            if (showInstructions)
//            {
//                // Draw status text at top
//                DrawTextWithBackground(frame, statusText,
//                    new OpenCvSharp.Point(frameWidth / 2, 40),
//                    guideColor, 1.0, 2);

//                // Draw instruction text at bottom
//                string instruction = "Position your face in the oval";
//                DrawTextWithBackground(frame, instruction,
//                    new OpenCvSharp.Point(frameWidth / 2, frameHeight - 30),
//                    Scalar.White, 0.7, 2);

//                // Draw distance indicator
//                if (detectedFace.HasValue)
//                {
//                    int faceSize = detectedFace.Value.Width;
//                    int targetSize = guideRect.Width;
//                    int sizePercent = (int)((float)faceSize / targetSize * 100);

//                    string sizeText = $"Size: {sizePercent}%";
//                    DrawTextWithBackground(frame, sizeText,
//                        new OpenCvSharp.Point(frameWidth / 2, frameHeight - 60),
//                        guideColor, 0.6, 1);
//                }
//            }
//        }

//        private void DrawCornerBrackets(Mat frame, Scalar color)
//        {
//            int bracketLength = 30;
//            int thickness = 3;

//            // Top-left
//            Cv2.Line(frame,
//                new OpenCvSharp.Point(guideRect.Left, guideRect.Top + bracketLength),
//                new OpenCvSharp.Point(guideRect.Left, guideRect.Top),
//                color, thickness);
//            Cv2.Line(frame,
//                new OpenCvSharp.Point(guideRect.Left, guideRect.Top),
//                new OpenCvSharp.Point(guideRect.Left + bracketLength, guideRect.Top),
//                color, thickness);

//            // Top-right
//            Cv2.Line(frame,
//                new OpenCvSharp.Point(guideRect.Right - bracketLength, guideRect.Top),
//                new OpenCvSharp.Point(guideRect.Right, guideRect.Top),
//                color, thickness);
//            Cv2.Line(frame,
//                new OpenCvSharp.Point(guideRect.Right, guideRect.Top),
//                new OpenCvSharp.Point(guideRect.Right, guideRect.Top + bracketLength),
//                color, thickness);

//            // Bottom-left
//            Cv2.Line(frame,
//                new OpenCvSharp.Point(guideRect.Left, guideRect.Bottom - bracketLength),
//                new OpenCvSharp.Point(guideRect.Left, guideRect.Bottom),
//                color, thickness);
//            Cv2.Line(frame,
//                new OpenCvSharp.Point(guideRect.Left, guideRect.Bottom),
//                new OpenCvSharp.Point(guideRect.Left + bracketLength, guideRect.Bottom),
//                color, thickness);

//            // Bottom-right
//            Cv2.Line(frame,
//                new OpenCvSharp.Point(guideRect.Right - bracketLength, guideRect.Bottom),
//                new OpenCvSharp.Point(guideRect.Right, guideRect.Bottom),
//                color, thickness);
//            Cv2.Line(frame,
//                new OpenCvSharp.Point(guideRect.Right, guideRect.Bottom),
//                new OpenCvSharp.Point(guideRect.Right, guideRect.Bottom - bracketLength),
//                color, thickness);
//        }

//        private void DrawTextWithBackground(Mat frame, string text, OpenCvSharp.Point position,
//            Scalar color, double scale, int thickness)
//        {
//            // Get text size
//            int baseline = 0;
//            var textSize = Cv2.GetTextSize(text, HersheyFonts.HersheySimplex, scale, thickness, out baseline);

//            // Center the text
//            OpenCvSharp.Point textOrg = new OpenCvSharp.Point(
//                position.X - textSize.Width / 2,
//                position.Y + textSize.Height / 2
//            );

//            // Draw background rectangle
//            OpenCvSharp.Point bgTopLeft = new OpenCvSharp.Point(textOrg.X - 10, textOrg.Y - textSize.Height - 5);
//            OpenCvSharp.Point bgBottomRight = new OpenCvSharp.Point(textOrg.X + textSize.Width + 10, textOrg.Y + 5);
//            Cv2.Rectangle(frame, bgTopLeft, bgBottomRight, new Scalar(0, 0, 0), -1);
//            Cv2.Rectangle(frame, bgTopLeft, bgBottomRight, color, 2);

//            // Draw text
//            Cv2.PutText(frame, text, textOrg, HersheyFonts.HersheySimplex, scale, color, thickness);
//        }

//        public FaceAlignment CheckFaceAlignment(Rect detectedFace)
//        {
//            // Calculate face center
//            int faceCenterX = detectedFace.X + detectedFace.Width / 2;
//            int faceCenterY = detectedFace.Y + detectedFace.Height / 2;

//            // Calculate guide center
//            int guideCenterX = guideRect.X + guideRect.Width / 2;
//            int guideCenterY = guideRect.Y + guideRect.Height / 2;

//            // Check if face is centered
//            int centerTolerance = 40; // pixels
//            bool isCentered = Math.Abs(faceCenterX - guideCenterX) < centerTolerance &&
//                              Math.Abs(faceCenterY - guideCenterY) < centerTolerance;

//            if (!isCentered)
//                return FaceAlignment.OffCenter;

//            // Check face size relative to guide
//            float sizeRatio = (float)detectedFace.Width / guideRect.Width;

//            if (sizeRatio > 1.15f)
//                return FaceAlignment.TooClose;

//            if (sizeRatio < 0.75f)
//                return FaceAlignment.TooFar;

//            if (sizeRatio >= 0.90f && sizeRatio <= 1.05f)
//                return FaceAlignment.Perfect;

//            return FaceAlignment.Good;
//        }

//        public bool IsFaceProperlyAligned(Rect detectedFace)
//        {
//            var alignment = CheckFaceAlignment(detectedFace);
//            return alignment == FaceAlignment.Perfect || alignment == FaceAlignment.Good;
//        }

//        public enum FaceAlignment
//        {
//            None,
//            Perfect,
//            Good,
//            TooClose,
//            TooFar,
//            OffCenter
//        }
//    }
//}




//okay na nakaharang lang ung stay still na text

//using OpenCvSharp;
//using System;
//using System.Drawing;

//namespace Siticone_hrms
//{
//    public class FaceGuideOverlay
//    {
//        private readonly int frameWidth;
//        private readonly int frameHeight;
//        private readonly Rect guideRect;
//        private readonly OpenCvSharp.Point[] ovalPoints;
//        private readonly int ovalRadiusX;
//        private readonly int ovalRadiusY;
//        private readonly OpenCvSharp.Point ovalCenter;

//        public Rect GuideRect => guideRect;

//        public FaceGuideOverlay(int width, int height)
//        {
//            frameWidth = width;
//            frameHeight = height;

//            // TRUE PORTRAIT OVAL - NARROWER and TALLER
//            // Reduced width by half as requested, keep height tall for face
//            ovalRadiusX = (int)(width * 0.18);    // 18% of width (HALF of 36%, much narrower!)
//            ovalRadiusY = (int)(height * 0.42);   // 42% of height (TALL - stays same)

//            int centerX = width / 2;
//            int centerY = (int)(height * 0.50);

//            ovalCenter = new OpenCvSharp.Point(centerX, centerY);

//            // GuideRect is the bounding box of the oval
//            guideRect = new Rect(
//                centerX - ovalRadiusX,
//                centerY - ovalRadiusY,
//                ovalRadiusX * 2,
//                ovalRadiusY * 2
//            );

//            // Generate oval points manually for verification
//            ovalPoints = GenerateOvalPoints(centerX, centerY, ovalRadiusX, ovalRadiusY);
//        }

//        private OpenCvSharp.Point[] GenerateOvalPoints(int centerX, int centerY, int radiusX, int radiusY)
//        {
//            var points = new OpenCvSharp.Point[360];
//            for (int i = 0; i < 360; i++)
//            {
//                double angle = 2 * Math.PI * i / 360;
//                int x = centerX + (int)(radiusX * Math.Cos(angle));
//                int y = centerY + (int)(radiusY * Math.Sin(angle));
//                points[i] = new OpenCvSharp.Point(x, y);
//            }
//            return points;
//        }

//        /// <summary>
//        /// Draws the face guide overlay WITHOUT darkening the frame.
//        /// Only draws the oval guide and instructions.
//        /// </summary>
//        public void DrawGuide(Mat frame, Rect? detectedFace = null, bool showInstructions = true)
//        {
//            // Determine guide color based on face detection
//            Scalar guideColor;
//            string statusText;
//            FaceAlignment alignment = FaceAlignment.None;

//            if (detectedFace.HasValue)
//            {
//                alignment = CheckFaceAlignment(detectedFace.Value);

//                switch (alignment)
//                {
//                    case FaceAlignment.Perfect:
//                        guideColor = new Scalar(0, 255, 0); // Green
//                        statusText = "Stay Still";
//                        break;
//                    case FaceAlignment.Good:
//                        guideColor = new Scalar(0, 255, 255); // Yellow
//                        statusText = "Almost There";
//                        break;
//                    case FaceAlignment.TooClose:
//                        guideColor = new Scalar(0, 165, 255); // Orange
//                        statusText = "⚠ Move Back";
//                        break;
//                    case FaceAlignment.TooFar:
//                        guideColor = new Scalar(0, 165, 255); // Orange
//                        statusText = "⚠ Move Closer";
//                        break;
//                    case FaceAlignment.OffCenter:
//                        guideColor = new Scalar(0, 165, 255); // Orange
//                        statusText = "⚠ Center Your Face";
//                        break;
//                    default:
//                        guideColor = new Scalar(0, 0, 255); // Red
//                        statusText = "Position Your Face";
//                        break;
//                }
//            }
//            else
//            {
//                guideColor = new Scalar(255, 255, 255); // White
//                statusText = "No Face Detected";
//            }

//            // Draw TALL NARROW OVAL using polylines for better control
//            // This ensures the oval is truly vertical and not circular
//            Cv2.Polylines(frame, new[] { ovalPoints }, true, guideColor, 2);

//            // Also draw with Ellipse method as backup
//            Cv2.Ellipse(frame,
//                ovalCenter,
//                new OpenCvSharp.Size(ovalRadiusX, ovalRadiusY), // X much smaller than Y
//                0, 0, 360,
//                guideColor, 2);

//            // Draw corner brackets ONLY at the bounding box corners (not on the oval itself)
//            DrawCornerBrackets(frame, guideColor);

//            if (showInstructions)
//            {
//                // If green (perfect alignment), only show "Stay Still" - nothing else
//                if (alignment == FaceAlignment.Perfect)
//                {
//                    DrawTextWithBackground(frame, statusText,
//                        new OpenCvSharp.Point(frameWidth / 2, frameHeight / 2),
//                        guideColor, 1.2, 2);
//                }
//                else
//                {
//                    // Show full instructions for non-perfect alignment
//                    // Draw status text at top
//                    DrawTextWithBackground(frame, statusText,
//                        new OpenCvSharp.Point(frameWidth / 2, 40),
//                        guideColor, 1.0, 2);

//                    // Draw instruction text at bottom
//                    string instruction = "Position your face in the oval";
//                    DrawTextWithBackground(frame, instruction,
//                        new OpenCvSharp.Point(frameWidth / 2, frameHeight - 30),
//                        Scalar.White, 0.7, 2);

//                    // Draw distance indicator
//                    if (detectedFace.HasValue)
//                    {
//                        int faceSize = detectedFace.Value.Width;
//                        int targetSize = ovalRadiusX * 2;
//                        int sizePercent = (int)((float)faceSize / targetSize * 100);

//                        string sizeText = $"Size: {sizePercent}%";
//                        DrawTextWithBackground(frame, sizeText,
//                            new OpenCvSharp.Point(frameWidth / 2, frameHeight - 60),
//                            guideColor, 0.6, 1);
//                    }
//                }
//            }
//        }

//        /// <summary>
//        /// Draws guide with darkening effect outside the oval (for registration form).
//        /// This is the original behavior with semi-transparent overlay.
//        /// </summary>
//        public void DrawGuideWithDarkening(Mat frame, Rect? detectedFace = null, bool showInstructions = true)
//        {
//            // Draw semi-transparent overlay (darken outside the oval)
//            Mat overlay = frame.Clone();
//            overlay *= 0.5;

//            // Create mask for the oval area
//            Mat mask = Mat.Zeros(frameHeight, frameWidth, MatType.CV_8UC1);

//            // Fill the oval area in the mask
//            Cv2.Ellipse(mask,
//                ovalCenter,
//                new OpenCvSharp.Size(ovalRadiusX, ovalRadiusY),
//                0, 0, 360, Scalar.White, -1);

//            // Copy original frame to overlay only in oval area
//            frame.CopyTo(overlay, mask);
//            overlay.CopyTo(frame);

//            mask.Dispose();
//            overlay.Dispose();

//            // Now draw the guide and instructions
//            DrawGuide(frame, detectedFace, showInstructions);
//        }

//        private void DrawCornerBrackets(Mat frame, Scalar color)
//        {
//            int bracketLength = 50;
//            int thickness = 2; // Reduced from 4 to 2

//            // Draw brackets at the BOUNDING RECTANGLE corners (not touching the oval)
//            // Top-left
//            Cv2.Line(frame,
//                new OpenCvSharp.Point(guideRect.Left, guideRect.Top + bracketLength),
//                new OpenCvSharp.Point(guideRect.Left, guideRect.Top),
//                color, thickness);
//            Cv2.Line(frame,
//                new OpenCvSharp.Point(guideRect.Left, guideRect.Top),
//                new OpenCvSharp.Point(guideRect.Left + bracketLength, guideRect.Top),
//                color, thickness);

//            // Top-right
//            Cv2.Line(frame,
//                new OpenCvSharp.Point(guideRect.Right - bracketLength, guideRect.Top),
//                new OpenCvSharp.Point(guideRect.Right, guideRect.Top),
//                color, thickness);
//            Cv2.Line(frame,
//                new OpenCvSharp.Point(guideRect.Right, guideRect.Top),
//                new OpenCvSharp.Point(guideRect.Right, guideRect.Top + bracketLength),
//                color, thickness);

//            // Bottom-left
//            Cv2.Line(frame,
//                new OpenCvSharp.Point(guideRect.Left, guideRect.Bottom - bracketLength),
//                new OpenCvSharp.Point(guideRect.Left, guideRect.Bottom),
//                color, thickness);
//            Cv2.Line(frame,
//                new OpenCvSharp.Point(guideRect.Left, guideRect.Bottom),
//                new OpenCvSharp.Point(guideRect.Left + bracketLength, guideRect.Bottom),
//                color, thickness);

//            // Bottom-right
//            Cv2.Line(frame,
//                new OpenCvSharp.Point(guideRect.Right - bracketLength, guideRect.Bottom),
//                new OpenCvSharp.Point(guideRect.Right, guideRect.Bottom),
//                color, thickness);
//            Cv2.Line(frame,
//                new OpenCvSharp.Point(guideRect.Right, guideRect.Bottom),
//                new OpenCvSharp.Point(guideRect.Right, guideRect.Bottom - bracketLength),
//                color, thickness);
//        }

//        private void DrawTextWithBackground(Mat frame, string text, OpenCvSharp.Point position,
//            Scalar color, double scale, int thickness)
//        {
//            int baseline = 0;
//            var textSize = Cv2.GetTextSize(text, HersheyFonts.HersheySimplex, scale, thickness, out baseline);

//            OpenCvSharp.Point textOrg = new OpenCvSharp.Point(
//                position.X - textSize.Width / 2,
//                position.Y + textSize.Height / 2
//            );

//            OpenCvSharp.Point bgTopLeft = new OpenCvSharp.Point(textOrg.X - 10, textOrg.Y - textSize.Height - 5);
//            OpenCvSharp.Point bgBottomRight = new OpenCvSharp.Point(textOrg.X + textSize.Width + 10, textOrg.Y + 5);
//            Cv2.Rectangle(frame, bgTopLeft, bgBottomRight, new Scalar(0, 0, 0), -1);
//            Cv2.Rectangle(frame, bgTopLeft, bgBottomRight, color, 2);

//            Cv2.PutText(frame, text, textOrg, HersheyFonts.HersheySimplex, scale, color, thickness);
//        }

//        public FaceAlignment CheckFaceAlignment(Rect detectedFace)
//        {
//            int faceCenterX = detectedFace.X + detectedFace.Width / 2;
//            int faceCenterY = detectedFace.Y + detectedFace.Height / 2;

//            int guideCenterX = ovalCenter.X;
//            int guideCenterY = ovalCenter.Y;

//            // Very lenient centering tolerance
//            int centerToleranceX = 80;
//            int centerToleranceY = 90;
//            bool isCentered = Math.Abs(faceCenterX - guideCenterX) < centerToleranceX &&
//                              Math.Abs(faceCenterY - guideCenterY) < centerToleranceY;

//            if (!isCentered)
//                return FaceAlignment.OffCenter;

//            // Check face size - compare face width to NARROW oval width
//            float sizeRatio = (float)detectedFace.Width / (ovalRadiusX * 2);

//            // VERY RELAXED thresholds since oval is now narrower
//            if (sizeRatio > 1.2f)  // Face is 20% bigger than oval width
//                return FaceAlignment.TooClose;

//            if (sizeRatio < 0.45f) // Face is less than 45% of oval width
//                return FaceAlignment.TooFar;

//            // Perfect: face width is 70-100% of oval width
//            if (sizeRatio >= 0.70f && sizeRatio <= 1.0f)
//                return FaceAlignment.Perfect;

//            // Good: face width is 45-120% of oval width
//            return FaceAlignment.Good;
//        }

//        public bool IsFaceProperlyAligned(Rect detectedFace)
//        {
//            var alignment = CheckFaceAlignment(detectedFace);
//            return alignment == FaceAlignment.Perfect || alignment == FaceAlignment.Good;
//        }

//        public enum FaceAlignment
//        {
//            None,
//            Perfect,
//            Good,
//            TooClose,
//            TooFar,
//            OffCenter
//        }
//    }
//}





using OpenCvSharp;
using System;
using System.Drawing;

namespace Siticone_hrms
{
    public class FaceGuideOverlay
    {
        private readonly int frameWidth;
        private readonly int frameHeight;
        private readonly Rect guideRect;
        private readonly OpenCvSharp.Point[] ovalPoints;
        private readonly int ovalRadiusX;
        private readonly int ovalRadiusY;
        private readonly OpenCvSharp.Point ovalCenter;

        public Rect GuideRect => guideRect;

        public FaceGuideOverlay(int width, int height)
        {
            frameWidth = width;
            frameHeight = height;

            // TRUE PORTRAIT OVAL - NARROWER and TALLER
            // Reduced width by half as requested, keep height tall for face
            ovalRadiusX = (int)(width * 0.18);    // 18% of width (HALF of 36%, much narrower!)
            ovalRadiusY = (int)(height * 0.42);   // 42% of height (TALL - stays same)

            int centerX = width / 2;
            int centerY = (int)(height * 0.50);

            ovalCenter = new OpenCvSharp.Point(centerX, centerY);

            // GuideRect is the bounding box of the oval
            guideRect = new Rect(
                centerX - ovalRadiusX,
                centerY - ovalRadiusY,
                ovalRadiusX * 2,
                ovalRadiusY * 2
            );

            // Generate oval points manually for verification
            ovalPoints = GenerateOvalPoints(centerX, centerY, ovalRadiusX, ovalRadiusY);
        }

        private OpenCvSharp.Point[] GenerateOvalPoints(int centerX, int centerY, int radiusX, int radiusY)
        {
            var points = new OpenCvSharp.Point[360];
            for (int i = 0; i < 360; i++)
            {
                double angle = 2 * Math.PI * i / 360;
                int x = centerX + (int)(radiusX * Math.Cos(angle));
                int y = centerY + (int)(radiusY * Math.Sin(angle));
                points[i] = new OpenCvSharp.Point(x, y);
            }
            return points;
        }

        /// <summary>
        /// Draws the face guide overlay WITHOUT darkening the frame.
        /// Only draws the oval guide and instructions.
        /// </summary>
        public void DrawGuide(Mat frame, Rect? detectedFace = null, bool showInstructions = true)
        {
            // Determine guide color based on face detection
            Scalar guideColor;
            string statusText;
            FaceAlignment alignment = FaceAlignment.None;

            if (detectedFace.HasValue)
            {
                alignment = CheckFaceAlignment(detectedFace.Value);

                switch (alignment)
                {
                    case FaceAlignment.Perfect:
                        guideColor = new Scalar(0, 255, 0); // Green
                        statusText = "Stay Still";
                        break;
                    case FaceAlignment.Good:
                        guideColor = new Scalar(0, 255, 255); // Yellow
                        statusText = "Almost There";
                        break;
                    case FaceAlignment.TooClose:
                        guideColor = new Scalar(0, 165, 255); // Orange
                        statusText = "⚠ Move Back";
                        break;
                    case FaceAlignment.TooFar:
                        guideColor = new Scalar(0, 165, 255); // Orange
                        statusText = "⚠ Move Closer";
                        break;
                    case FaceAlignment.OffCenter:
                        guideColor = new Scalar(0, 165, 255); // Orange
                        statusText = "⚠ Center Your Face";
                        break;
                    default:
                        guideColor = new Scalar(0, 0, 255); // Red
                        statusText = "Position Your Face";
                        break;
                }
            }
            else
            {
                guideColor = new Scalar(255, 255, 255); // White
                statusText = "No Face Detected";
            }

            // Draw TALL NARROW OVAL using polylines for better control
            // This ensures the oval is truly vertical and not circular
            Cv2.Polylines(frame, new[] { ovalPoints }, true, guideColor, 2);

            // Also draw with Ellipse method as backup
            Cv2.Ellipse(frame,
                ovalCenter,
                new OpenCvSharp.Size(ovalRadiusX, ovalRadiusY), // X much smaller than Y
                0, 0, 360,
                guideColor, 2);

            // Draw corner brackets ONLY at the bounding box corners (not on the oval itself)
            DrawCornerBrackets(frame, guideColor);

            if (showInstructions)
            {
                // If green (perfect alignment), only show "Stay Still" at the top - clean UI
                if (alignment == FaceAlignment.Perfect)
                {
                    DrawTextWithBackground(frame, statusText,
                        new OpenCvSharp.Point(frameWidth / 2, 40),
                        guideColor, 1.0, 2);
                }
                else
                {
                    // Show full instructions for non-perfect alignment
                    // Draw status text at top
                    DrawTextWithBackground(frame, statusText,
                        new OpenCvSharp.Point(frameWidth / 2, 40),
                        guideColor, 1.0, 2);

                    // Draw instruction text at bottom
                    string instruction = "Position your face in the oval";
                    DrawTextWithBackground(frame, instruction,
                        new OpenCvSharp.Point(frameWidth / 2, frameHeight - 30),
                        Scalar.White, 0.7, 2);

                    // Draw distance indicator
                    if (detectedFace.HasValue)
                    {
                        int faceSize = detectedFace.Value.Width;
                        int targetSize = ovalRadiusX * 2;
                        int sizePercent = (int)((float)faceSize / targetSize * 100);

                        string sizeText = $"Size: {sizePercent}%";
                        DrawTextWithBackground(frame, sizeText,
                            new OpenCvSharp.Point(frameWidth / 2, frameHeight - 60),
                            guideColor, 0.6, 1);
                    }
                }
            }
        }

        /// <summary>
        /// Draws guide with darkening effect outside the oval (for registration form).
        /// This is the original behavior with semi-transparent overlay.
        /// </summary>
        public void DrawGuideWithDarkening(Mat frame, Rect? detectedFace = null, bool showInstructions = true)
        {
            // Draw semi-transparent overlay (darken outside the oval)
            Mat overlay = frame.Clone();
            overlay *= 0.5;

            // Create mask for the oval area
            Mat mask = Mat.Zeros(frameHeight, frameWidth, MatType.CV_8UC1);

            // Fill the oval area in the mask
            Cv2.Ellipse(mask,
                ovalCenter,
                new OpenCvSharp.Size(ovalRadiusX, ovalRadiusY),
                0, 0, 360, Scalar.White, -1);

            // Copy original frame to overlay only in oval area
            frame.CopyTo(overlay, mask);
            overlay.CopyTo(frame);

            mask.Dispose();
            overlay.Dispose();

            // Now draw the guide and instructions
            DrawGuide(frame, detectedFace, showInstructions);
        }

        private void DrawCornerBrackets(Mat frame, Scalar color)
        {
            int bracketLength = 40;
            int thickness = 2;
            int gap = 5; // Small gap from the bounding box for cleaner look

            // Top-left bracket
            Cv2.Line(frame,
                new OpenCvSharp.Point(guideRect.Left - gap, guideRect.Top - gap + bracketLength),
                new OpenCvSharp.Point(guideRect.Left - gap, guideRect.Top - gap),
                color, thickness);
            Cv2.Line(frame,
                new OpenCvSharp.Point(guideRect.Left - gap, guideRect.Top - gap),
                new OpenCvSharp.Point(guideRect.Left - gap + bracketLength, guideRect.Top - gap),
                color, thickness);

            // Top-right bracket
            Cv2.Line(frame,
                new OpenCvSharp.Point(guideRect.Right + gap - bracketLength, guideRect.Top - gap),
                new OpenCvSharp.Point(guideRect.Right + gap, guideRect.Top - gap),
                color, thickness);
            Cv2.Line(frame,
                new OpenCvSharp.Point(guideRect.Right + gap, guideRect.Top - gap),
                new OpenCvSharp.Point(guideRect.Right + gap, guideRect.Top - gap + bracketLength),
                color, thickness);

            // Bottom-left bracket
            Cv2.Line(frame,
                new OpenCvSharp.Point(guideRect.Left - gap, guideRect.Bottom + gap - bracketLength),
                new OpenCvSharp.Point(guideRect.Left - gap, guideRect.Bottom + gap),
                color, thickness);
            Cv2.Line(frame,
                new OpenCvSharp.Point(guideRect.Left - gap, guideRect.Bottom + gap),
                new OpenCvSharp.Point(guideRect.Left - gap + bracketLength, guideRect.Bottom + gap),
                color, thickness);

            // Bottom-right bracket
            Cv2.Line(frame,
                new OpenCvSharp.Point(guideRect.Right + gap - bracketLength, guideRect.Bottom + gap),
                new OpenCvSharp.Point(guideRect.Right + gap, guideRect.Bottom + gap),
                color, thickness);
            Cv2.Line(frame,
                new OpenCvSharp.Point(guideRect.Right + gap, guideRect.Bottom + gap),
                new OpenCvSharp.Point(guideRect.Right + gap, guideRect.Bottom + gap - bracketLength),
                color, thickness);
        }

        private void DrawTextWithBackground(Mat frame, string text, OpenCvSharp.Point position,
            Scalar color, double scale, int thickness)
        {
            int baseline = 0;
            var textSize = Cv2.GetTextSize(text, HersheyFonts.HersheySimplex, scale, thickness, out baseline);

            OpenCvSharp.Point textOrg = new OpenCvSharp.Point(
                position.X - textSize.Width / 2,
                position.Y + textSize.Height / 2
            );

            // Draw semi-transparent background for better readability
            OpenCvSharp.Point bgTopLeft = new OpenCvSharp.Point(textOrg.X - 15, textOrg.Y - textSize.Height - 8);
            OpenCvSharp.Point bgBottomRight = new OpenCvSharp.Point(textOrg.X + textSize.Width + 15, textOrg.Y + 8);

            // Draw filled rounded rectangle background (semi-transparent black)
            Cv2.Rectangle(frame, bgTopLeft, bgBottomRight, new Scalar(0, 0, 0, 180), -1);

            // Draw colored border around text background
            Cv2.Rectangle(frame, bgTopLeft, bgBottomRight, color, 2);

            // Draw text with slight shadow for depth
            // Shadow
            Cv2.PutText(frame, text,
                new OpenCvSharp.Point(textOrg.X + 2, textOrg.Y + 2),
                HersheyFonts.HersheySimplex, scale, new Scalar(0, 0, 0), thickness + 1);
            // Main text
            Cv2.PutText(frame, text, textOrg, HersheyFonts.HersheySimplex, scale, color, thickness);
        }

        public FaceAlignment CheckFaceAlignment(Rect detectedFace)
        {
            int faceCenterX = detectedFace.X + detectedFace.Width / 2;
            int faceCenterY = detectedFace.Y + detectedFace.Height / 2;

            int guideCenterX = ovalCenter.X;
            int guideCenterY = ovalCenter.Y;

            // Very lenient centering tolerance
            int centerToleranceX = 80;
            int centerToleranceY = 90;
            bool isCentered = Math.Abs(faceCenterX - guideCenterX) < centerToleranceX &&
                              Math.Abs(faceCenterY - guideCenterY) < centerToleranceY;

            if (!isCentered)
                return FaceAlignment.OffCenter;

            // Check face size - compare face width to NARROW oval width
            float sizeRatio = (float)detectedFace.Width / (ovalRadiusX * 2);

            // VERY RELAXED thresholds since oval is now narrower
            if (sizeRatio > 1.2f)  // Face is 20% bigger than oval width
                return FaceAlignment.TooClose;

            if (sizeRatio < 0.45f) // Face is less than 45% of oval width
                return FaceAlignment.TooFar;

            // Perfect: face width is 70-100% of oval width
            if (sizeRatio >= 0.70f && sizeRatio <= 1.0f)
                return FaceAlignment.Perfect;

            // Good: face width is 45-120% of oval width
            return FaceAlignment.Good;
        }

        public bool IsFaceProperlyAligned(Rect detectedFace)
        {
            var alignment = CheckFaceAlignment(detectedFace);
            return alignment == FaceAlignment.Perfect || alignment == FaceAlignment.Good;
        }

        public enum FaceAlignment
        {
            None,
            Perfect,
            Good,
            TooClose,
            TooFar,
            OffCenter
        }
    }
}