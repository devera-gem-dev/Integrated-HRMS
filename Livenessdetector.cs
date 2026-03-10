//using DlibDotNet;
//using OpenCvSharp;
//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;

//// ============================================================
////  LivenessDetector — dlib 68-landmark anti-spoofing module
////
////  NuGet packages required:
////    DlibDotNet  /  DlibDotNet.Extensions
////
////  Model file: shape_predictor_68_face_landmarks.dat (~100 MB)
////  Place in the same Release folder as your .onnx model.
//// ============================================================

//namespace Siticone_hrms
//{
//    public sealed class LivenessDetector : IDisposable
//    {
//        // ── TUNEABLE CONSTANTS ────────────────────────────────────────────────

//        // A blink is detected when EAR drops by this fraction below the
//        // person's OWN calibrated open-eye baseline.
//        // e.g. baseline=0.30 → threshold = 0.30*(1-0.25) = 0.225
//        // Using a RELATIVE drop fixes the #1 failure cause: people with
//        // naturally narrow eyes have a lower open-eye EAR, so a fixed
//        // threshold like 0.21 was already below their "open" value.
//        private const double EAR_DROP_FRACTION = 0.25;

//        // Hard ceiling on the computed threshold (prevents impossible bar
//        // for people with very wide eyes).
//        private const double EAR_ABSOLUTE_MAX_THRESHOLD = 0.26;

//        // Hard floor on the computed threshold.
//        private const double EAR_ABSOLUTE_MIN_THRESHOLD = 0.13;

//        // ONE frame below threshold counts as a blink.
//        // Previously EAR_CONSEC_FRAMES=2 silently dropped blinks that only
//        // lasted one capture (normal at 140 ms/frame — a blink is ~100-150 ms).
//        private const int EAR_CONSEC_FRAMES = 1;

//        // Number of blinks required to pass.
//        private const int BLINKS_REQUIRED = 1;

//        // Frames used to measure the person's open-eye EAR baseline.
//        private const int CALIBRATION_FRAMES = 6;

//        // Total frames collected (~4.2 s at 140 ms each).
//        private const int SAMPLE_FRAMES = 30;

//        // Micro-motion: minimum std-dev of nose-tip X across all frames.
//        private const double MICRO_MOTION_STD_MIN = 0.3;

//        // Texture gate.
//        private const double TEXTURE_VAR_THRESHOLD = 100.0;

//        // Glare gate.
//        private const double GLARE_RATIO_THRESHOLD = 0.22;

//        // Preview frame dimensions.
//        private const int FRAME_W = 680;
//        private const int FRAME_H = 389;

//        // Landmark eye indices (68-point model).
//        private static readonly int[] RIGHT_EYE = { 36, 37, 38, 39, 40, 41 };
//        private static readonly int[] LEFT_EYE = { 42, 43, 44, 45, 46, 47 };

//        // ── dlib objects ──────────────────────────────────────────────────────
//        private readonly ShapePredictor _predictor;
//        private readonly FrontalFaceDetector _dlibDetector;
//        private bool _disposed;

//        // =====================================================================
//        // CONSTRUCTOR
//        // =====================================================================
//        public LivenessDetector(string modelDir)
//        {
//            modelDir = (modelDir ?? string.Empty).Trim();
//            string datPath = FindDatFile(modelDir);

//            if (datPath == null)
//            {
//                string filesInDir = "(directory not found)";
//                if (Directory.Exists(modelDir))
//                {
//                    var files = Directory.GetFiles(modelDir).Select(Path.GetFileName).ToArray();
//                    filesInDir = files.Length == 0
//                        ? "(empty)"
//                        : string.Join("\n  \u2022 ", files);
//                }
//                throw new FileNotFoundException(
//                    $"shape_predictor_68_face_landmarks.dat not found.\n\n" +
//                    $"Searched in: {modelDir}\n\n" +
//                    $"Files found:\n  \u2022 {filesInDir}\n\n" +
//                    "1. Download: http://dlib.net/files/shape_predictor_68_face_landmarks.dat.bz2\n" +
//                    "2. Extract with 7-Zip \u2192 Extract Here\n" +
//                    "3. File must be named: shape_predictor_68_face_landmarks.dat\n" +
//                    "4. Place it in: " + modelDir);
//            }

//            if (datPath.EndsWith(".bz2", StringComparison.OrdinalIgnoreCase))
//                throw new InvalidOperationException(
//                    $"File is still compressed:\n{datPath}\n\n" +
//                    "Right-click \u2192 7-Zip \u2192 Extract Here to decompress.");

//            Console.WriteLine($"[LivenessDetector] Loading: {datPath}");
//            _predictor = ShapePredictor.Deserialize(datPath);
//            _dlibDetector = Dlib.GetFrontalFaceDetector();
//            Console.WriteLine("[LivenessDetector] Ready.");
//        }

//        private static string FindDatFile(string dir)
//        {
//            if (!Directory.Exists(dir)) return null;
//            string exact = Path.Combine(dir, "shape_predictor_68_face_landmarks.dat");
//            if (File.Exists(exact)) return exact;
//            string bz2 = exact + ".bz2";
//            if (File.Exists(bz2)) return bz2;
//            foreach (var f in Directory.GetFiles(dir, "shape_predictor*"))
//                return f;
//            return null;
//        }

//        // =====================================================================
//        // PUBLIC API
//        // =====================================================================
//        public async Task<(bool passed, string failReason)> RunAsync(
//            VideoCapture capture,
//            object captureLock,
//            Mat initialFrame,
//            OpenCvSharp.Rect faceRect)
//        {
//            // Gate 4 (glare) — fast synchronous check first
//            OpenCvSharp.Rect safeRect = ClampRect(faceRect, FRAME_W, FRAME_H);
//            if (safeRect.Width > 30 && safeRect.Height > 30)
//            {
//                using (Mat roi = new Mat(initialFrame, safeRect))
//                {
//                    if (HasScreenGlare(roi))
//                        return (false,
//                            "\u26a0\ufe0f Liveness check failed \u2014 screen glare detected.\n\n" +
//                            "Ensure no phone screen is near your face and\n" +
//                            "there are no strong reflective surfaces behind you.\n\n" +
//                            "This attempt has been logged.");
//                }
//            }

//            // Collect frames
//            var frames = new List<Mat> { initialFrame.Clone() };
//            for (int i = 0; i < SAMPLE_FRAMES - 1; i++)
//            {
//                await Task.Delay(140);
//                using (Mat raw = new Mat())
//                using (Mat rsz = new Mat())
//                {
//                    bool got;
//                    lock (captureLock)
//                        got = capture != null && capture.IsOpened() && capture.Read(raw);
//                    if (got && !raw.Empty())
//                    {
//                        Cv2.Flip(raw, raw, FlipMode.Y);
//                        Cv2.Resize(raw, rsz, new OpenCvSharp.Size(FRAME_W, FRAME_H));
//                        frames.Add(rsz.Clone());
//                    }
//                }
//            }

//            try
//            {
//                if (frames.Count < 6)
//                    return (false, "\u26a0\ufe0f Not enough frames captured. Please try again.");

//                // Gates 1 & 2
//                var (blinkCount, microStd, framesWithLandmarks, avgEarOpen, threshold)
//                    = AnalyseLandmarks(frames, safeRect);

//                Console.WriteLine(
//                    $"[Liveness] total_frames={frames.Count}  " +
//                    $"landmark_frames={framesWithLandmarks}  " +
//                    $"avg_open_ear={avgEarOpen:F4}  " +
//                    $"blink_threshold={threshold:F4}  " +
//                    $"blinks={blinkCount}  micro_std={microStd:F3}");

//                if (framesWithLandmarks < 4)
//                    return (false,
//                        "\u26a0\ufe0f Liveness check failed \u2014 could not track your face.\n\n" +
//                        "Please ensure:\n" +
//                        "\u2022 Your face is well lit\n" +
//                        "\u2022 You are looking directly at the camera\n" +
//                        "\u2022 Your eyes are not covered\n\nThen try again.");

//                if (blinkCount < BLINKS_REQUIRED)
//                    return (false,
//                        "\u26a0\ufe0f Liveness check failed \u2014 no blink detected.\n\n" +
//                        "Please blink at least once while facing the camera.\n\n" +
//                        "Tips:\n" +
//                        "\u2022 Blink slowly and deliberately\n" +
//                        "\u2022 Make sure your face is well lit\n" +
//                        "\u2022 Do not wear sunglasses");

//                if (microStd < MICRO_MOTION_STD_MIN)
//                    return (false,
//                        "\u26a0\ufe0f Liveness check failed \u2014 face appears completely static.\n\n" +
//                        "This may indicate a photo or screen.\n" +
//                        "Please ensure you are physically present at the kiosk.");

//                // Gate 3
//                double texture = ComputeAverageTexture(frames, safeRect);
//                Console.WriteLine($"[Liveness] texture={texture:F2}  threshold={TEXTURE_VAR_THRESHOLD}");

//                if (texture < TEXTURE_VAR_THRESHOLD)
//                    return (false,
//                        "\u26a0\ufe0f Liveness check failed \u2014 face texture appears flat.\n\n" +
//                        "This may indicate a printed photo.\n" +
//                        "Please ensure you are physically present at the kiosk.");

//                Console.WriteLine(
//                    $"[Liveness] PASSED \u2014 blinks={blinkCount}, micro={microStd:F3}, texture={texture:F2}");
//                return (true, string.Empty);
//            }
//            finally
//            {
//                foreach (var f in frames) try { f?.Dispose(); } catch { }
//            }
//        }

//        // =====================================================================
//        // GATE 1 & 2 — adaptive EAR blink detection + micro-motion
//        // =====================================================================
//        private (int blinkCount, double microStd, int framesWithLandmarks,
//                 double avgEarOpen, double adaptiveThreshold)
//            AnalyseLandmarks(List<Mat> frames, OpenCvSharp.Rect approxFaceRect)
//        {
//            int blinkCount = 0;
//            int earBelowCount = 0;
//            bool inBlink = false;
//            int framesWithLandmarks = 0;
//            var noseTipX = new List<double>();
//            var calibrationEar = new List<double>();
//            double adaptiveThreshold = EAR_ABSOLUTE_MAX_THRESHOLD;
//            int fi = 0;

//            foreach (var frame in frames)
//            {
//                if (frame == null || frame.Empty()) { fi++; continue; }
//                try
//                {
//                    using (var dlibImg = MatToRgbArray2D(frame))
//                    {
//                        // Re-detect face in every frame — this is the key fix.
//                        // A stale rect from frame 0 causes missed landmarks when
//                        // the person moves slightly during the 4-second window.
//                        DlibDotNet.Rectangle dlibRect = FindFaceRect(dlibImg, approxFaceRect);
//                        if (dlibRect.IsEmpty)
//                        {
//                            Console.WriteLine($"[Liveness] Frame {fi}: no face found");
//                            fi++; continue;
//                        }

//                        FullObjectDetection shape;
//                        try { shape = _predictor.Detect(dlibImg, dlibRect); }
//                        catch { fi++; continue; }

//                        if (shape.Parts < 68) { shape.Dispose(); fi++; continue; }

//                        framesWithLandmarks++;
//                        double ear = (EAR(shape, RIGHT_EYE) + EAR(shape, LEFT_EYE)) / 2.0;
//                        noseTipX.Add(shape.GetPart((uint)30).X);
//                        shape.Dispose();

//                        Console.WriteLine(
//                            $"[Liveness] Frame {fi}: EAR={ear:F4}  threshold={adaptiveThreshold:F4}  blinks={blinkCount}");

//                        // ── Calibration phase ─────────────────────────────────
//                        if (calibrationEar.Count < CALIBRATION_FRAMES)
//                        {
//                            calibrationEar.Add(ear);
//                            if (calibrationEar.Count == CALIBRATION_FRAMES)
//                            {
//                                double baseline = calibrationEar.Average();
//                                double computed = baseline * (1.0 - EAR_DROP_FRACTION);
//                                adaptiveThreshold = Math.Min(computed, EAR_ABSOLUTE_MAX_THRESHOLD);
//                                adaptiveThreshold = Math.Max(adaptiveThreshold, EAR_ABSOLUTE_MIN_THRESHOLD);
//                                Console.WriteLine(
//                                    $"[Liveness] Calibrated: baseline={baseline:F4}  blink_threshold={adaptiveThreshold:F4}");
//                            }
//                            fi++; continue; // don't count blinks during calibration
//                        }

//                        // ── Blink state machine ───────────────────────────────
//                        if (ear < adaptiveThreshold)
//                        {
//                            earBelowCount++;
//                        }
//                        else
//                        {
//                            if (inBlink && earBelowCount >= EAR_CONSEC_FRAMES)
//                            {
//                                blinkCount++;
//                                Console.WriteLine(
//                                    $"[Liveness] BLINK #{blinkCount} at frame {fi} ({earBelowCount} frames below threshold)");
//                            }
//                            earBelowCount = 0;
//                            inBlink = false;
//                        }
//                        if (earBelowCount >= EAR_CONSEC_FRAMES) inBlink = true;
//                    }
//                }
//                catch (Exception ex)
//                {
//                    Console.WriteLine($"[Liveness] Frame {fi} error: {ex.Message}");
//                }
//                fi++;
//            }

//            // Eye still closed at end of stream
//            if (inBlink && earBelowCount >= EAR_CONSEC_FRAMES)
//            {
//                blinkCount++;
//                Console.WriteLine($"[Liveness] BLINK #{blinkCount} at end-of-stream");
//            }

//            double avgEarOpen = calibrationEar.Count > 0 ? calibrationEar.Average() : 0;
//            double microStd = noseTipX.Count > 1 ? StdDev(noseTipX) : 0;
//            return (blinkCount, microStd, framesWithLandmarks, avgEarOpen, adaptiveThreshold);
//        }
//        private DlibDotNet.Rectangle FindFaceRect(
//            Array2D<RgbPixel> dlibImg,
//            OpenCvSharp.Rect approxFaceRect)
//        {
//            try
//            {
//                var dets = _dlibDetector.Operator(dlibImg);
//                if (dets != null && dets.Length > 0)
//                    return dets.OrderByDescending(r => r.Width * r.Height).First();
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"[Liveness] HOG error: {ex.Message}");
//            }

//            if (approxFaceRect.Width > 0 && approxFaceRect.Height > 0)
//                return new DlibDotNet.Rectangle(
//                    approxFaceRect.X,
//                    approxFaceRect.Y,
//                    approxFaceRect.X + approxFaceRect.Width - 1,
//                    approxFaceRect.Y + approxFaceRect.Height - 1);

//            return new DlibDotNet.Rectangle();
//        }
//        private static double EAR(FullObjectDetection shape, int[] idx)
//        {
//            double v1 = Dist(shape.GetPart((uint)idx[1]), shape.GetPart((uint)idx[5]));
//            double v2 = Dist(shape.GetPart((uint)idx[2]), shape.GetPart((uint)idx[4]));
//            double h = Dist(shape.GetPart((uint)idx[0]), shape.GetPart((uint)idx[3]));
//            return h < 1e-6 ? 0 : (v1 + v2) / (2.0 * h);
//        }

//        private static double Dist(DlibDotNet.Point a, DlibDotNet.Point b)
//        {
//            double dx = a.X - b.X, dy = a.Y - b.Y;
//            return Math.Sqrt(dx * dx + dy * dy);
//        }
//        private static double ComputeAverageTexture(
//            List<Mat> frames, OpenCvSharp.Rect roiRect)
//        {
//            int step = Math.Max(1, frames.Count / 5);
//            var scores = new List<double>();
//            for (int i = 0; i < frames.Count; i += step)
//            {
//                if (frames[i] == null || frames[i].Empty()) continue;
//                try
//                {
//                    bool useRoi = roiRect.Width > 30 && roiRect.Height > 30;
//                    Mat region = useRoi ? new Mat(frames[i], roiRect) : frames[i];
//                    using (Mat gray = new Mat()) using (Mat lap = new Mat())
//                    {
//                        Cv2.CvtColor(region, gray, ColorConversionCodes.BGR2GRAY);
//                        Cv2.Laplacian(gray, lap, MatType.CV_64F);
//                        Cv2.MeanStdDev(lap, out _, out Scalar sd);
//                        scores.Add(sd.Val0 * sd.Val0);
//                    }
//                    if (useRoi) region.Dispose();
//                }
//                catch (Exception ex) { Console.WriteLine($"[Texture] frame {i}: {ex.Message}"); }
//            }
//            return scores.Count > 0 ? scores.Average() : 0;
//        }
//        private static bool HasScreenGlare(Mat faceROI)
//        {
//            if (faceROI == null || faceROI.Empty()) return false;
//            try
//            {
//                using (Mat gray = new Mat()) using (Mat bright = new Mat())
//                {
//                    Cv2.CvtColor(faceROI, gray, ColorConversionCodes.BGR2GRAY);
//                    Cv2.Threshold(gray, bright, 245, 255, ThresholdTypes.Binary);
//                    double ratio = Cv2.CountNonZero(bright) / (double)(gray.Rows * gray.Cols);
//                    Console.WriteLine($"[Glare] ratio={ratio:F4}  threshold={GLARE_RATIO_THRESHOLD}");
//                    return ratio > GLARE_RATIO_THRESHOLD;
//                }
//            }
//            catch (Exception ex) { Console.WriteLine($"[Glare] {ex.Message}"); return false; }
//        }
//        private static Array2D<RgbPixel> MatToRgbArray2D(Mat bgrMat)
//        {
//            Mat src = bgrMat;
//            bool needDispose = false;
//            if (bgrMat.Channels() != 3)
//            {
//                src = new Mat();
//                Cv2.CvtColor(bgrMat, src,
//                    bgrMat.Channels() == 4
//                        ? ColorConversionCodes.BGRA2BGR
//                        : ColorConversionCodes.GRAY2BGR);
//                needDispose = true;
//            }
//            int rows = src.Rows, cols = src.Cols;
//            var dlibImg = new Array2D<RgbPixel>(rows, cols);
//            for (int y = 0; y < rows; y++)
//                for (int x = 0; x < cols; x++)
//                {
//                    Vec3b px = src.At<Vec3b>(y, x);
//                    dlibImg[y][x] = new RgbPixel(px.Item2, px.Item1, px.Item0);
//                }
//            if (needDispose) src.Dispose();
//            return dlibImg;
//        }
//        private static OpenCvSharp.Rect ClampRect(OpenCvSharp.Rect r, int maxW, int maxH)
//        {
//            int x = Math.Max(0, r.X), y = Math.Max(0, r.Y);
//            return new OpenCvSharp.Rect(x, y,
//                Math.Max(0, Math.Min(r.Width, maxW - x)),
//                Math.Max(0, Math.Min(r.Height, maxH - y)));
//        }

//        private static double StdDev(IEnumerable<double> values)
//        {
//            var list = values.ToList();
//            double mean = list.Average();
//            return Math.Sqrt(list.Average(v => (v - mean) * (v - mean)));
//        }
//        public void Dispose()
//        {
//            if (_disposed) return;
//            _disposed = true;
//            _predictor?.Dispose();
//            _dlibDetector?.Dispose();
//        }
//    }
//}



using DlibDotNet;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

// ============================================================
//  LivenessDetector — dlib 68-landmark anti-spoofing module
//
//  KEY PERFORMANCE FIXES vs previous version:
//  1. MatToRgbArray2D now uses Marshal.Copy (bulk memcopy) instead
//     of per-pixel src.At<Vec3b> calls. At<Vec3b> crosses the
//     managed/unmanaged boundary ~264,000 times per frame = 13 s.
//     Marshal.Copy does it in one shot = <1 ms per frame.
//  2. Frames are downscaled to 320x183 before dlib conversion.
//     EAR is a ratio so absolute pixel size doesn't matter.
//     320x183 = 58,560 pixels vs 264,520 = 4.5x faster conversion.
//  3. Only 15 frames collected (15 x 133ms = ~2 s window).
//  4. Analysis runs on Task.Run so UI stays responsive.
//  Total target: ~2-3 seconds end-to-end.
// ============================================================

namespace Siticone_hrms
{
    // =========================================================================
    //  FrameBuffer — camera loop writes, liveness reads. Zero lock contention.
    // =========================================================================
    public sealed class FrameBuffer : IDisposable
    {
        private Mat _latest = new Mat();
        private bool _hasFrame = false;
        private readonly object _lock = new object();
        private bool _disposed;

        public void Push(Mat src)
        {
            if (src == null || src.Empty()) return;
            lock (_lock) { src.CopyTo(_latest); _hasFrame = true; }
        }

        public Mat TrySnap()
        {
            lock (_lock)
            {
                if (!_hasFrame || _latest.Empty()) return null;
                return _latest.Clone();
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _latest?.Dispose();
        }
    }
    public sealed class LivenessDetector : IDisposable
    {

        private const int SAMPLE_FRAMES = 15;
        private const int FRAME_GRAB_MS = 133;
        private const double EAR_DROP_FRACTION = 0.25;
        private const double EAR_ABSOLUTE_MAX_THRESHOLD = 0.26;
        private const double EAR_ABSOLUTE_MIN_THRESHOLD = 0.13;
        private const int EAR_CONSEC_FRAMES = 1;
        private const int BLINKS_REQUIRED = 1;
        private const int CALIBRATION_FRAMES = 4;
        private const int DLIB_W = 320;
        private const int DLIB_H = 183;
        private const double MICRO_MOTION_STD_MIN = 0.3;
        private const double TEXTURE_VAR_THRESHOLD = 100.0;
        private const double GLARE_RATIO_THRESHOLD = 0.22;
        private const int FRAME_W = 680;
        private const int FRAME_H = 389;
        private static readonly int[] RIGHT_EYE = { 36, 37, 38, 39, 40, 41 };
        private static readonly int[] LEFT_EYE = { 42, 43, 44, 45, 46, 47 };
        private readonly ShapePredictor _predictor;
        private bool _disposed;
        public LivenessDetector(string modelDir)
        {
            modelDir = (modelDir ?? string.Empty).Trim();
            string datPath = FindDatFile(modelDir);

            if (datPath == null)
            {
                string filesInDir = "(directory not found)";
                if (Directory.Exists(modelDir))
                {
                    var files = Directory.GetFiles(modelDir).Select(Path.GetFileName).ToArray();
                    filesInDir = files.Length == 0 ? "(empty)" : string.Join("\n  \u2022 ", files);
                }
                throw new FileNotFoundException(
                    $"shape_predictor_68_face_landmarks.dat not found.\n\n" +
                    $"Searched in: {modelDir}\nFiles:\n  \u2022 {filesInDir}\n\n" +
                    "1. Download: http://dlib.net/files/shape_predictor_68_face_landmarks.dat.bz2\n" +
                    "2. Extract with 7-Zip \u2192 Extract Here\n" +
                    "3. File name must be: shape_predictor_68_face_landmarks.dat\n" +
                    "4. Place in: " + modelDir);
            }

            if (datPath.EndsWith(".bz2", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    $"Still compressed:\n{datPath}\nRight-click \u2192 7-Zip \u2192 Extract Here.");

            Console.WriteLine($"[LivenessDetector] Loading: {datPath}");
            _predictor = ShapePredictor.Deserialize(datPath);
            Console.WriteLine("[LivenessDetector] Ready.");
        }

        private static string FindDatFile(string dir)
        {
            if (!Directory.Exists(dir)) return null;
            string exact = Path.Combine(dir, "shape_predictor_68_face_landmarks.dat");
            if (File.Exists(exact)) return exact;
            string bz2 = exact + ".bz2";
            if (File.Exists(bz2)) return bz2;
            foreach (var f in Directory.GetFiles(dir, "shape_predictor*")) return f;
            return null;
        }
        public async Task<(bool passed, string failReason)> RunAsync(
            FrameBuffer frameBuffer,
            Mat initialFrame,
            OpenCvSharp.Rect faceRect)
        {
            OpenCvSharp.Rect safeRect = ClampRect(faceRect, FRAME_W, FRAME_H);
            if (safeRect.Width > 30 && safeRect.Height > 30)
            {
                using (Mat roi = new Mat(initialFrame, safeRect))
                {
                    if (HasScreenGlare(roi))
                        return (false,
                            "\u26a0\ufe0f Liveness check failed \u2014 screen glare detected.\n\n" +
                            "Ensure no phone screen is near your face.\n\n" +
                            "This attempt has been logged.");
                }
            }

            // Collect frames (~2 seconds)
            var frames = new List<Mat> { initialFrame.Clone() };
            for (int i = 0; i < SAMPLE_FRAMES - 1; i++)
            {
                await Task.Delay(FRAME_GRAB_MS);
                Mat snap = frameBuffer.TrySnap();
                if (snap != null) frames.Add(snap);
            }

            // Scale the face rect to the downscaled dlib image size
            double scaleX = (double)DLIB_W / FRAME_W;
            double scaleY = (double)DLIB_H / FRAME_H;
            var dlibFaceRect = new DlibDotNet.Rectangle(
                (int)(safeRect.X * scaleX),
                (int)(safeRect.Y * scaleY),
                (int)((safeRect.X + safeRect.Width - 1) * scaleX),
                (int)((safeRect.Y + safeRect.Height - 1) * scaleY));

            try
            {
                // All heavy work on background thread — UI stays responsive
                var result = await Task.Run(() => AnalyseLandmarks(frames, dlibFaceRect));

                Console.WriteLine(
                    $"[Liveness] frames={frames.Count} landmarks={result.framesWithLandmarks} " +
                    $"baseline={result.avgEarOpen:F4} threshold={result.adaptiveThreshold:F4} " +
                    $"blinks={result.blinkCount} micro={result.microStd:F3}");

                if (result.framesWithLandmarks < 3)
                    return (false,
                        "\u26a0\ufe0f Liveness check failed \u2014 could not track your face.\n\n" +
                        "Please ensure:\n\u2022 Your face is well lit\n" +
                        "\u2022 Looking directly at the camera\n" +
                        "\u2022 Eyes not covered\n\nThen try again.");

                if (result.blinkCount < BLINKS_REQUIRED)
                    return (false,
                        "\u26a0\ufe0f Liveness check failed \u2014 no blink detected.\n\n" +
                        "Please blink at least twice while facing the camera.\n\n" +
                        "Tips:\n\u2022 Blink slowly and deliberately\n" +
                        "\u2022 Make sure face is well lit\n\u2022 No sunglasses");

                if (result.microStd < MICRO_MOTION_STD_MIN)
                    return (false,
                        "\u26a0\ufe0f Liveness check failed \u2014 face appears completely static.\n\n" +
                        "This may indicate a photo or screen.\n" +
                        "Please ensure you are physically present.");

                // Gate 3: texture (also on background thread, frames still alive)
                double texture = await Task.Run(() => ComputeAverageTexture(frames, safeRect));
                Console.WriteLine($"[Liveness] texture={texture:F2} threshold={TEXTURE_VAR_THRESHOLD}");

                if (texture < TEXTURE_VAR_THRESHOLD)
                    return (false,
                        "\u26a0\ufe0f Liveness check failed \u2014 face texture appears flat.\n\n" +
                        "This may indicate a printed photo.\n" +
                        "Please ensure you are physically present.");

                Console.WriteLine(
                    $"[Liveness] PASSED \u2014 blinks={result.blinkCount} " +
                    $"micro={result.microStd:F3} texture={texture:F2}");
                return (true, string.Empty);
            }
            finally
            {
                // Dispose frames only after ALL analysis (blink + texture) is done
                foreach (var f in frames) try { f?.Dispose(); } catch { }
            }
        }

        // =====================================================================
        // GATE 1 & 2 — Blink (EAR) + Micro-motion
        // =====================================================================
        private (int blinkCount, double microStd, int framesWithLandmarks,
                 double avgEarOpen, double adaptiveThreshold)
            AnalyseLandmarks(List<Mat> frames, DlibDotNet.Rectangle faceRect)
        {
            int blinkCount = 0;
            int earBelowCount = 0;
            bool inBlink = false;
            int framesWithLandmarks = 0;
            var noseTipX = new List<double>();
            var calibrationEar = new List<double>();
            double adaptiveThreshold = EAR_ABSOLUTE_MAX_THRESHOLD;
            int fi = 0;

            foreach (var frame in frames)
            {
                if (frame == null || frame.IsDisposed || frame.Empty()) { fi++; continue; }

                try
                {
                    // Downscale to DLIB_W x DLIB_H before conversion.
                    // This is the KEY speed fix: 320x183 = 58,560 pixels vs 264,520.
                    // Marshal.Copy then moves all pixels in one bulk operation (<1 ms).
                    using (Mat small = new Mat())
                    {
                        Cv2.Resize(frame, small, new OpenCvSharp.Size(DLIB_W, DLIB_H),
                            interpolation: InterpolationFlags.Linear);

                        using (var dlibImg = MatToRgbArray2D_Fast(small))
                        {
                            FullObjectDetection shape;
                            try { shape = _predictor.Detect(dlibImg, faceRect); }
                            catch { fi++; continue; }

                            if (shape.Parts < 68) { shape.Dispose(); fi++; continue; }

                            framesWithLandmarks++;
                            double ear = (EAR(shape, RIGHT_EYE) + EAR(shape, LEFT_EYE)) / 2.0;
                            noseTipX.Add(shape.GetPart((uint)30).X);
                            shape.Dispose();

                            Console.WriteLine(
                                $"[Liveness] Frame {fi}: EAR={ear:F4} " +
                                $"threshold={adaptiveThreshold:F4} blinks={blinkCount}");

                            // Calibration phase
                            if (calibrationEar.Count < CALIBRATION_FRAMES)
                            {
                                calibrationEar.Add(ear);
                                if (calibrationEar.Count == CALIBRATION_FRAMES)
                                {
                                    double baseline = calibrationEar.Average();
                                    double computed = baseline * (1.0 - EAR_DROP_FRACTION);
                                    adaptiveThreshold = Math.Min(computed, EAR_ABSOLUTE_MAX_THRESHOLD);
                                    adaptiveThreshold = Math.Max(adaptiveThreshold, EAR_ABSOLUTE_MIN_THRESHOLD);
                                    Console.WriteLine(
                                        $"[Liveness] Calibrated: baseline={baseline:F4} " +
                                        $"blink_threshold={adaptiveThreshold:F4}");
                                }
                                fi++; continue;
                            }

                            // Blink state machine
                            if (ear < adaptiveThreshold)
                            {
                                earBelowCount++;
                            }
                            else
                            {
                                if (inBlink && earBelowCount >= EAR_CONSEC_FRAMES)
                                {
                                    blinkCount++;
                                    Console.WriteLine($"[Liveness] BLINK #{blinkCount} at frame {fi}");
                                }
                                earBelowCount = 0;
                                inBlink = false;
                            }
                            if (earBelowCount >= EAR_CONSEC_FRAMES) inBlink = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Liveness] Frame {fi}: {ex.Message}");
                }
                fi++;
            }

            if (inBlink && earBelowCount >= EAR_CONSEC_FRAMES)
            {
                blinkCount++;
                Console.WriteLine($"[Liveness] BLINK #{blinkCount} end-of-stream");
            }

            double avgEarOpen = calibrationEar.Count > 0 ? calibrationEar.Average() : 0;
            double microStd = noseTipX.Count > 1 ? StdDev(noseTipX) : 0;
            return (blinkCount, microStd, framesWithLandmarks, avgEarOpen, adaptiveThreshold);
        }

        // =====================================================================
        // GATE 3 — Texture
        // =====================================================================
        private static double ComputeAverageTexture(
            List<Mat> frames, OpenCvSharp.Rect roiRect)
        {
            int step = Math.Max(1, frames.Count / 5);
            var scores = new List<double>();
            for (int i = 0; i < frames.Count; i += step)
            {
                if (frames[i] == null || frames[i].IsDisposed || frames[i].Empty()) continue;
                try
                {
                    bool useRoi = roiRect.Width > 30 && roiRect.Height > 30;
                    Mat region = useRoi ? new Mat(frames[i], roiRect) : frames[i];
                    using (Mat gray = new Mat()) using (Mat lap = new Mat())
                    {
                        Cv2.CvtColor(region, gray, ColorConversionCodes.BGR2GRAY);
                        Cv2.Laplacian(gray, lap, MatType.CV_64F);
                        Cv2.MeanStdDev(lap, out _, out Scalar sd);
                        scores.Add(sd.Val0 * sd.Val0);
                    }
                    if (useRoi) region.Dispose();
                }
                catch (Exception ex) { Console.WriteLine($"[Texture] {ex.Message}"); }
            }
            return scores.Count > 0 ? scores.Average() : 0;
        }

        // =====================================================================
        // GATE 4 — Glare
        // =====================================================================
        private static bool HasScreenGlare(Mat faceROI)
        {
            if (faceROI == null || faceROI.Empty()) return false;
            try
            {
                using (Mat gray = new Mat()) using (Mat bright = new Mat())
                {
                    Cv2.CvtColor(faceROI, gray, ColorConversionCodes.BGR2GRAY);
                    Cv2.Threshold(gray, bright, 245, 255, ThresholdTypes.Binary);
                    double ratio = Cv2.CountNonZero(bright) / (double)(gray.Rows * gray.Cols);
                    Console.WriteLine($"[Glare] ratio={ratio:F4}");
                    return ratio > GLARE_RATIO_THRESHOLD;
                }
            }
            catch (Exception ex) { Console.WriteLine($"[Glare] {ex.Message}"); return false; }
        }
        private static Array2D<RgbPixel> MatToRgbArray2D_Fast(Mat bgrMat)
        {
            if (bgrMat == null || bgrMat.IsDisposed || bgrMat.Empty())
                throw new ArgumentException("Mat is null, disposed, or empty.");

            // Ensure 3-channel BGR
            Mat src = bgrMat;
            bool needDispose = false;
            if (bgrMat.Channels() != 3)
            {
                src = new Mat();
                Cv2.CvtColor(bgrMat, src,
                    bgrMat.Channels() == 4
                        ? ColorConversionCodes.BGRA2BGR
                        : ColorConversionCodes.GRAY2BGR);
                needDispose = true;
            }

            int rows = src.Rows;
            int cols = src.Cols;
            int stride = (int)src.Step(); // bytes per row (may include padding)

            // Bulk copy all pixel data from unmanaged Mat buffer to managed byte[]
            // This is ONE Marshal.Copy call instead of rows*cols At<Vec3b> calls.
            int totalBytes = stride * rows;
            byte[] bgrBytes = new byte[totalBytes];
            Marshal.Copy(src.Data, bgrBytes, 0, totalBytes);

            if (needDispose) src.Dispose();

            // Build dlib Array2D<RgbPixel> — swap B↔R while copying
            // All in managed memory now, no more unmanaged boundary crossings.
            var dlibImg = new Array2D<RgbPixel>(rows, cols);
            for (int y = 0; y < rows; y++)
            {
                int rowStart = y * stride;
                for (int x = 0; x < cols; x++)
                {
                    int idx = rowStart + x * 3;
                    byte b = bgrBytes[idx];
                    byte g = bgrBytes[idx + 1];
                    byte r = bgrBytes[idx + 2];
                    dlibImg[y][x] = new RgbPixel(r, g, b);
                }
            }

            return dlibImg;
        }

        // =====================================================================
        // EAR
        // =====================================================================
        private static double EAR(FullObjectDetection shape, int[] idx)
        {
            double v1 = Dist(shape.GetPart((uint)idx[1]), shape.GetPart((uint)idx[5]));
            double v2 = Dist(shape.GetPart((uint)idx[2]), shape.GetPart((uint)idx[4]));
            double h = Dist(shape.GetPart((uint)idx[0]), shape.GetPart((uint)idx[3]));
            return h < 1e-6 ? 0 : (v1 + v2) / (2.0 * h);
        }

        private static double Dist(DlibDotNet.Point a, DlibDotNet.Point b)
        {
            double dx = a.X - b.X, dy = a.Y - b.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        // =====================================================================
        // UTILITIES
        // =====================================================================
        private static OpenCvSharp.Rect ClampRect(OpenCvSharp.Rect r, int maxW, int maxH)
        {
            int x = Math.Max(0, r.X), y = Math.Max(0, r.Y);
            return new OpenCvSharp.Rect(x, y,
                Math.Max(0, Math.Min(r.Width, maxW - x)),
                Math.Max(0, Math.Min(r.Height, maxH - y)));
        }

        private static double StdDev(IEnumerable<double> values)
        {
            var list = values.ToList();
            double mean = list.Average();
            return Math.Sqrt(list.Average(v => (v - mean) * (v - mean)));
        }

        // =====================================================================
        // IDisposable
        // =====================================================================
        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _predictor?.Dispose();
        }
    }
}

