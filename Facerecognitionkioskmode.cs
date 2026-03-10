
//using AForge.Video.DirectShow;
//using OpenCvSharp;
//using OpenCvSharp.Dnn;
//using OpenCvSharp.Extensions;
//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using Microsoft.ML.OnnxRuntime;
//using Microsoft.ML.OnnxRuntime.Tensors;
//using System.Data.SqlClient;

//using OcvSize = OpenCvSharp.Size;

//namespace Siticone_hrms
//{
//    public partial class Facerecognitionkioskmode : Form
//    {
//        // ====== REAL CLOCK ======
//        public DateTime CurrentTime { get; private set; }

//        // ====== Camera / DNN ======
//        private VideoCapture capture;
//        private PictureBox previewBox;
//        private volatile bool isCameraRunning = false;
//        private Task cameraTask;
//        private CancellationTokenSource cameraCts;
//        private Net faceNet;

//        // Face detection smoothing
//        private Rect smoothedFace = new Rect();
//        private bool hasFace = false;

//        // Power save thresholds
//        private readonly int dimThresholdSeconds = 20;
//        private readonly int sleepThresholdSeconds = 30;
//        private readonly int normalDetectionInterval = 5;
//        private readonly int dimDetectionInterval = 30;

//        private DateTime lastFaceTime;
//        private bool isDimMode = false;
//        private bool isSleepMode = false;
//        private bool isWakingUp = false;
//        private int detectionInterval;

//        private double wakeBrightness = 0.3;
//        private int wakeFaceCounter = 0;
//        private DateTime sleepStartTime;

//        // Attendance helpers
//        private Dictionary<int, string> LastAttendanceAction = new Dictionary<int, string>();

//        // Shift settings (updated to match clarified rules)
//        private readonly TimeSpan ShiftStart = new TimeSpan(8, 0, 0);
//        private readonly TimeSpan ShiftEnd = new TimeSpan(17, 0, 0);
//        private readonly TimeSpan EarliestTimeIn = new TimeSpan(7, 0, 0); // changed to 7:00 AM
//        private readonly TimeSpan LatestAllowedTimeIn = new TimeSpan(9, 0, 0); // changed to 9:00 AM
//        private readonly TimeSpan FullDayTimeoutWindowStart = new TimeSpan(15, 0, 0); // 3:00 PM (admin review)
//        private readonly TimeSpan FullDayTimeoutWindowEnd = new TimeSpan(16, 59, 59); // 4:59:59 PM
//        private readonly TimeSpan HalfDayTimeoutWindowStart = new TimeSpan(12, 0, 0); // 12:00 NN
//        private readonly TimeSpan HalfDayTimeoutWindowEnd = new TimeSpan(12, 30, 0); // 12:30 PM
//        private readonly TimeSpan GracePeriod = new TimeSpan(0, 10, 0);
//        // Attendance windows

//        private readonly TimeSpan OnTimeEnd = new TimeSpan(8, 10, 0);  // 8:10 AM
//        private readonly TimeSpan LateStart = new TimeSpan(8, 11, 0);  // 8:11 AM
//        private readonly TimeSpan LateEnd = new TimeSpan(9, 0, 0);  // 9:00 AM


//        private const string ConnString =
//            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;Integrated Security=True;Connect Timeout=30";


//        private readonly decimal PenaltyPerMinute = 1.00m;
//        private readonly decimal MissingLogPenalty = 50.00m;

//        public Facerecognitionkioskmode()
//        {
//            InitializeComponent();
//            this.Disposed += Facerecognitionkioskmode_Disposed;

//        }

//        public class EmployeeFaceData
//        {
//            public int EmployeeID { get; set; }
//            public string Name { get; set; }
//            public float[] Embedding { get; set; }
//        }


//        public void SetCurrentTime()
//        {
//            CurrentTime = DateTime.Now;

//        }
//        public void DisplaySystemTime()
//        {
//            Currenttime.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy | hh:mm:ss tt");
//        }
//        private void Facerecognitionkioskmode_Load(object sender, EventArgs e)
//        {

//            try
//            {
//                string modelDir = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release";
//                string modelFile = Path.Combine(modelDir, "res10_300x300_ssd_iter_140000_fp16.caffemodel");
//                string configFile = Path.Combine(modelDir, "deploy.prototxt");

//                if (!File.Exists(modelFile) || !File.Exists(configFile))
//                {
//                    MessageBox.Show(
//                        $"❌ DNN model or config file not found!\n\nExpected:\n{modelFile}\n{configFile}",
//                        "Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                faceNet = CvDnn.ReadNetFromCaffe(configFile, modelFile);


//                SetCurrentTime();
//                InitializeRealtimeClock();

//                lastFaceTime = DateTime.Now;
//                sleepStartTime = DateTime.Now;

//                InitializeCameraPreview();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error initializing DNN: " + ex.Message);
//            }
//        }


//        public void InitializeCameraPreview()
//        {
//            if (previewBox == null)
//            {
//                previewBox = new PictureBox
//                {
//                    Dock = DockStyle.Fill,
//                    BackColor = Color.Black,
//                    SizeMode = PictureBoxSizeMode.Zoom
//                };
//                Campanel.Controls.Add(previewBox);
//                Campanel.Controls.SetChildIndex(previewBox, 0);
//            }

//            int cameraIndex = GetCameraIndexByName("eMeet");
//            if (cameraIndex == -1)
//            {
//                MessageBox.Show("eMeet webcam not found. Please connect it first.");
//                return;
//            }

//            StartCamera(cameraIndex);
//        }

//        private int GetCameraIndexByName(string keyword)
//        {
//            var videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
//            for (int i = 0; i < videoDevices.Count; i++)
//            {
//                if (videoDevices[i].Name.ToLower().Contains(keyword.ToLower()))
//                    return i;
//            }
//            return -1;
//        }

//        private void StartCamera(int selectedCameraIndex)
//        {
//            try
//            {
//                StopCamera();

//                capture = new VideoCapture(selectedCameraIndex);
//                if (!capture.IsOpened())
//                {
//                    MessageBox.Show("Unable to open camera. Make sure your eMeet webcam is connected!");
//                    return;
//                }

//                capture.Set(VideoCaptureProperties.FrameWidth, 1280);
//                capture.Set(VideoCaptureProperties.FrameHeight, 720);
//                capture.Set(VideoCaptureProperties.Fps, 30);

//                detectionInterval = normalDetectionInterval;
//                smoothedFace = new Rect();
//                hasFace = false;
//                isDimMode = false;
//                isSleepMode = false;
//                isWakingUp = false;
//                lastFaceTime = DateTime.Now;
//                wakeBrightness = 1.0;
//                wakeFaceCounter = 0;

//                isCameraRunning = true;
//                cameraCts = new CancellationTokenSource();
//                var token = cameraCts.Token;

//                cameraTask = Task.Run(() => CameraLoop(token), token);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error starting camera: " + ex.Message);
//            }
//        }

//        private void CameraLoop(CancellationToken token)
//        {
//            Mat frame = new Mat();
//            int frameCount = 0;

//            try
//            {
//                while (!token.IsCancellationRequested && isCameraRunning)
//                {
//                    if (!capture.Read(frame) || frame.Empty())
//                    {
//                        Thread.Sleep(5);
//                        continue;
//                    }

//                    Cv2.Flip(frame, frame, FlipMode.Y);

//                    TimeSpan idleTime = DateTime.Now - lastFaceTime;

//                    if (!isSleepMode && idleTime.TotalSeconds > sleepThresholdSeconds)
//                    {
//                        isSleepMode = true;
//                        isDimMode = false;
//                        isWakingUp = false;
//                        detectionInterval = int.MaxValue;
//                        sleepStartTime = DateTime.Now;
//                        wakeFaceCounter = 0;
//                    }

//                    if (isSleepMode)
//                    {
//                        using (Mat sleepFrame = frame * 0.3)
//                        {
//                            PutCenteredText(sleepFrame, "SLEEP MODE");
//                            DisplayFrameForPreview(sleepFrame);

//                            if (frameCount % 60 == 0)
//                            {
//                                var faces = DetectFacesSafely(frame);
//                                if (faces.Length > 0)
//                                {
//                                    wakeFaceCounter++;
//                                    if (wakeFaceCounter >= 10 && (DateTime.Now - sleepStartTime).TotalSeconds > 3)
//                                    {
//                                        isSleepMode = false;
//                                        isWakingUp = true;
//                                        detectionInterval = normalDetectionInterval;
//                                        lastFaceTime = DateTime.Now;
//                                        wakeBrightness = 0.3;
//                                        wakeFaceCounter = 0;
//                                    }
//                                }
//                                else
//                                {
//                                    wakeFaceCounter = 0;
//                                }
//                            }
//                        }

//                        frameCount++;
//                        continue;
//                    }

//                    if (isWakingUp)
//                    {
//                        wakeBrightness += 0.05;
//                        if (wakeBrightness >= 1.0)
//                        {
//                            wakeBrightness = 1.0;
//                            isWakingUp = false;
//                        }
//                        frame *= wakeBrightness;
//                    }

//                    if (!isDimMode && idleTime.TotalSeconds > dimThresholdSeconds)
//                    {
//                        isDimMode = true;
//                        detectionInterval = dimDetectionInterval;
//                    }
//                    else if (isDimMode && idleTime.TotalSeconds <= dimThresholdSeconds)
//                    {
//                        isDimMode = false;
//                        detectionInterval = normalDetectionInterval;
//                    }

//                    if (isDimMode)
//                        frame *= 0.5;

//                    if (frameCount % Math.Max(1, detectionInterval) == 0)
//                    {
//                        var faces = DetectFacesSafely(frame);
//                        if (faces.Length > 0)
//                        {
//                            var largestFace = faces.OrderByDescending(f => f.Width * f.Height).First();

//                            if (hasFace)
//                            {
//                                largestFace.X = (largestFace.X + smoothedFace.X) / 2;
//                                largestFace.Y = (largestFace.Y + smoothedFace.Y) / 2;
//                                largestFace.Width = (largestFace.Width + smoothedFace.Width) / 2;
//                                largestFace.Height = (largestFace.Height + smoothedFace.Height) / 2;
//                            }

//                            smoothedFace = largestFace;
//                            hasFace = true;
//                            lastFaceTime = DateTime.Now;
//                        }
//                        else
//                        {
//                            hasFace = false;
//                        }
//                    }

//                    if (hasFace)
//                        Cv2.Rectangle(frame, smoothedFace, Scalar.LimeGreen, 3);

//                    DisplayFrameForPreview(frame);
//                    frameCount++;
//                    Thread.Sleep(1);
//                }
//            }
//            catch (Exception ex)
//            {
//                BeginInvoke((Action)(() => MessageBox.Show("Camera loop error: " + ex.Message)));
//            }
//            finally
//            {
//                frame?.Dispose();
//            }
//        }

//        private Rect[] DetectFacesSafely(Mat sourceFrame)
//        {
//            using (Mat frameClone = sourceFrame.Clone())
//            {
//                try
//                {
//                    using (Mat blob = CvDnn.BlobFromImage(frameClone, 1.0, new OcvSize(300, 300),
//                        new Scalar(104, 177, 123), false, false))
//                    {
//                        lock (faceNet)
//                        {
//                            faceNet.SetInput(blob);
//                            using (Mat detections = faceNet.Forward())
//                            {
//                                var faces = new List<Rect>();
//                                for (int i = 0; i < detections.Size(2); i++)
//                                {
//                                    float confidence = detections.At<float>(0, 0, i, 2);
//                                    if (confidence > 0.5f)
//                                    {
//                                        int x1 = (int)(detections.At<float>(0, 0, i, 3) * frameClone.Width);
//                                        int y1 = (int)(detections.At<float>(0, 0, i, 4) * frameClone.Height);
//                                        int x2 = (int)(detections.At<float>(0, 0, i, 5) * frameClone.Width);
//                                        int y2 = (int)(detections.At<float>(0, 0, i, 6) * frameClone.Height);
//                                        faces.Add(new Rect(x1, y1, x2 - x1, y2 - y1));
//                                    }
//                                }
//                                return faces.ToArray();
//                            }
//                        }
//                    }
//                }
//                catch
//                {
//                    return Array.Empty<Rect>();
//                }
//            }
//        }

//        private void DisplayFrameForPreview(Mat frame)
//        {
//            try
//            {
//                int targetW = Math.Max(160, previewBox.Width);
//                int targetH = Math.Max(120, previewBox.Height);

//                using (var resized = new Mat())
//                {
//                    Cv2.Resize(frame, resized, new OcvSize(targetW, targetH));
//                    Bitmap bmp = BitmapConverter.ToBitmap(resized);

//                    if (previewBox.IsHandleCreated)
//                    {
//                        previewBox.BeginInvoke((Action)(() =>
//                        {
//                            previewBox.Image?.Dispose();
//                            previewBox.Image = bmp;
//                        }));
//                    }
//                    else
//                    {
//                        bmp.Dispose();
//                    }
//                }
//            }
//            catch { }
//        }

//        private void PutCenteredText(Mat mat, string text)
//        {
//            Cv2.PutText(mat, text,
//                new OpenCvSharp.Point(mat.Width / 4, mat.Height / 2),
//                HersheyFonts.HersheySimplex, 1.2, Scalar.Red, 3);
//        }

//        private void Facerecognitionkioskmode_Disposed(object sender, EventArgs e)
//        {
//            StopCamera();
//            faceNet?.Dispose();
//        }

//        public void StopCamera()
//        {
//            try
//            {
//                isCameraRunning = false;
//                cameraCts?.Cancel();
//                cameraTask?.Wait(200);

//                capture?.Release();
//                capture?.Dispose();
//                capture = null;

//                if (previewBox?.Image != null)
//                {
//                    previewBox.Image.Dispose();
//                    previewBox.Image = null;
//                }
//            }
//            catch { }
//        }


//        private void InitializeRealtimeClock()
//        {
//            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 1000 };
//            timer.Tick += (s, e) => DisplaySystemTime();
//            timer.Start();
//        }

//        private void AdminAccess_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            using (var pinForm = new PinAuthenticationForm())
//            {
//                pinForm.ShowDialog();
//                if (pinForm.IsAuthenticated)
//                {
//                    PinAuthenticationForm kiosk = new PinAuthenticationForm();
//                    kiosk.Show();
//                }
//                else
//                {
//                    MessageBox.Show(
//                        "Super Admin verification failed. Access denied.",
//                        "Unauthorized Access",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Warning
//                    );
//                }
//            }
//        }

//        private void Campanel_Paint(object sender, PaintEventArgs e) { }
//        private void Currenttimelabel_Click(object sender, EventArgs e) { }


//        private async void CapturefaceBtn_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                if (capture == null || !capture.IsOpened())
//                {
//                    MessageBox.Show("Camera not initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                using (Mat frame = new Mat())
//                {
//                    if (!capture.Read(frame) || frame.Empty())
//                    {
//                        MessageBox.Show("No camera frame detected. Please check your webcam.", "Camera Error");
//                        return;
//                    }

//                    Cv2.Flip(frame, frame, FlipMode.Y);

//                    var registeredFaces = LoadAllEmployeeEmbeddings();
//                    if (registeredFaces.Count == 0)
//                    {
//                        MessageBox.Show("No registered face embeddings found in the database.", "Error");
//                        return;
//                    }

//                    float[] liveEmbedding = GenerateEmbedding(frame);
//                    if (liveEmbedding == null)
//                    {
//                        MessageBox.Show("Failed to generate embedding from live camera frame.", "Error");
//                        return;
//                    }

//                    float highestSimilarity = 0f;
//                    string matchedName = null;
//                    int matchedEmployeeID = 0;

//                    foreach (var emp in registeredFaces)
//                    {
//                        float similarity = CosineSimilarity(emp.Embedding, liveEmbedding);
//                        if (similarity > highestSimilarity)
//                        {
//                            highestSimilarity = similarity;
//                            matchedName = emp.Name;
//                            matchedEmployeeID = emp.EmployeeID;
//                        }
//                    }

//                    if (highestSimilarity >= 0.85f)
//                    {
//                        EmpIdLbl.Text = $"Employee ID: {matchedEmployeeID}";
//                        EmployeeName.Text = $"Name: {matchedName}";


//                        bool hasTimeIn = false;
//                        bool hasTimeOut = false;
//                        DateTime? dbTimeIn = null;

//                        using (SqlConnection conn = new SqlConnection(ConnString))
//                        {
//                            conn.Open();
//                            string query = "SELECT TimeIn, TimeOut FROM Attendance WHERE EmployeeID=@EmployeeID AND AttendanceDate=@Date";
//                            using (SqlCommand cmd = new SqlCommand(query, conn))
//                            {
//                                cmd.Parameters.AddWithValue("@EmployeeID", matchedEmployeeID);
//                                cmd.Parameters.AddWithValue("@Date", DateTime.Now.Date);

//                                using (var reader = cmd.ExecuteReader())
//                                {
//                                    if (reader.Read())
//                                    {
//                                        dbTimeIn = reader.IsDBNull(0) ? (DateTime?)null : reader.GetDateTime(0);
//                                        DateTime? dbTimeOut = reader.IsDBNull(1) ? (DateTime?)null : reader.GetDateTime(1);

//                                        hasTimeIn = dbTimeIn != null;
//                                        hasTimeOut = dbTimeOut != null;
//                                    }
//                                }
//                            }
//                        }

//                        DateTime now = DateTime.Now;
//                        TimeSpan nowTOD = now.TimeOfDay;


//                        if (!hasTimeIn)
//                        {

//                            if (nowTOD > LatestAllowedTimeIn)
//                            {
//                                AttendanceStatusLbl.Text = "❌ Latest allowed time-in is 9:00 AM. Please consult Super Admin.";
//                                AttendanceStatusLbl.ForeColor = Color.Red;
//                                return; 
//                            }


//                            RecordAttendance(matchedEmployeeID, "Time In");
//                        }
//                        else if (hasTimeIn && !hasTimeOut)
//                        {


//                            RecordAttendance(matchedEmployeeID, "Time Out");
//                        }
//                        else
//                        {

//                            AttendanceStatusLbl.Text = "✅ Attendance already completed for today.";
//                            AttendanceStatusLbl.ForeColor = Color.Green;
//                        }
//                    }
//                    else
//                    {
//                        EmpIdLbl.Text = "Employee ID: ---";
//                        EmployeeName.Text = "Name: Unknown";
//                        AttendanceStatusLbl.Text = "❌ Face Unmatched";
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error during face capture: " + ex.Message, "Error");
//            }
//        }


//        private float[] GenerateEmbedding(Mat faceImage)
//        {
//            try
//            {

//                Cv2.Resize(faceImage, faceImage, new OpenCvSharp.Size(112, 112));

//                var blob = new float[1 * 3 * 112 * 112];
//                int index = 0;
//                for (int y = 0; y < 112; y++)
//                {
//                    for (int x = 0; x < 112; x++)
//                    {
//                        var color = faceImage.At<Vec3b>(y, x);
//                        blob[index++] = color[2] / 255.0f; // R
//                        blob[index++] = color[1] / 255.0f; // G
//                        blob[index++] = color[0] / 255.0f; // B
//                    }
//                }

//                var inputTensor = new DenseTensor<float>(blob, new[] { 1, 3, 112, 112 });

//                string modelPath = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release\w600k_mbf.onnx";
//                using (var session = new InferenceSession(modelPath))
//                {
//                    var inputs = new List<NamedOnnxValue>
//                            {
//                                NamedOnnxValue.CreateFromTensor("input.1", inputTensor)
//                            };

//                    using (var results = session.Run(inputs))
//                    {
//                        var embedding = results.First().AsEnumerable<float>().ToArray();
//                        return embedding;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Embedding generation failed: " + ex.Message);
//                return null;
//            }
//        }

//        private float CosineSimilarity(float[] v1, float[] v2)
//        {
//            float dot = 0f, mag1 = 0f, mag2 = 0f;
//            int len = Math.Min(v1.Length, v2.Length);
//            for (int i = 0; i < len; i++)
//            {
//                dot += v1[i] * v2[i];
//                mag1 += v1[i] * v1[i];
//                mag2 += v2[i] * v2[i];
//            }
//            double denom = Math.Sqrt(mag1) * Math.Sqrt(mag2);
//            if (denom <= 1e-12) return 0f;
//            return (float)(dot / denom);
//        }

//        private List<EmployeeFaceData> LoadAllEmployeeEmbeddings()
//        {
//            var list = new List<EmployeeFaceData>();

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(ConnString))
//                {
//                    conn.Open();
//                    string query = "SELECT EmployeeID, FullName, FaceEmbedding FROM Employees WHERE FaceEmbedding IS NOT NULL";
//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    using (SqlDataReader reader = cmd.ExecuteReader())
//                    {
//                        while (reader.Read())
//                        {
//                            int id = reader.GetInt32(0);
//                            string name = reader.GetString(1);
//                            byte[] bytes = (byte[])reader["FaceEmbedding"];

//                            // Assuming float32 embeddings stored raw
//                            float[] embedding = new float[bytes.Length / 4];
//                            Buffer.BlockCopy(bytes, 0, embedding, 0, bytes.Length);

//                            list.Add(new EmployeeFaceData
//                            {
//                                EmployeeID = id,
//                                Name = name,
//                                Embedding = embedding
//                            });
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Database error: " + ex.Message);
//            }

//            return list;
//        }



//        private static readonly Dictionary<int, DateTime> LastScan = new Dictionary<int, DateTime>();

//        private void RecordAttendance(int employeeID, string action)
//        {
//            DateTime now = DateTime.Now;
//            DateTime todayDate = now.Date;
//            string attendanceStatus = "IN";
//            bool success = false;

//            // ---------------------------
//            // 1. BLOCK DOUBLE SCAN (30 seconds)
//            // ---------------------------
//            if (LastScan.ContainsKey(employeeID))
//            {
//                if ((now - LastScan[employeeID]).TotalSeconds < 30)
//                {
//                    MessageBox.Show("Scan ignored. Please wait a moment.", "Duplicate Scan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                    return;
//                }
//            }
//            LastScan[employeeID] = now;

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(ConnString))
//                {
//                    conn.Open();

//                    // ========================
//                    // CHECK EXISTING RECORD
//                    // ========================
//                    DateTime? existingTimeIn = null;
//                    DateTime? existingTimeOut = null;

//                    string checkSql = "SELECT TimeIn, TimeOut FROM Attendance WHERE EmployeeID=@EmployeeID AND AttendanceDate=@Date";
//                    using (SqlCommand chk = new SqlCommand(checkSql, conn))
//                    {
//                        chk.Parameters.AddWithValue("@EmployeeID", employeeID);
//                        chk.Parameters.AddWithValue("@Date", todayDate);
//                        using (SqlDataReader dr = chk.ExecuteReader())
//                        {
//                            if (dr.Read())
//                            {
//                                if (dr["TimeIn"] != DBNull.Value) existingTimeIn = Convert.ToDateTime(dr["TimeIn"]);
//                                if (dr["TimeOut"] != DBNull.Value) existingTimeOut = Convert.ToDateTime(dr["TimeOut"]);
//                            }
//                        }
//                    }

//                    // ==================================
//                    // 2. HANDLE TIME IN
//                    // ==================================
//                    if (action == "Time In")
//                    {
//                        // a. Prevent double Time In
//                        if (existingTimeIn != null)
//                        {
//                            MessageBox.Show("You already timed in today.", "Already Timed In", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                            return;
//                        }

//                        // b. Normal Time In Policy
//                        TimeSpan currentTime = now.TimeOfDay;

//                        if (currentTime > LatestAllowedTimeIn)
//                        {
//                            MessageBox.Show("Time In denied. You arrived after 9:00 AM.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                            return;
//                        }

//                        // Determine status
//                        if (currentTime <= OnTimeEnd + GracePeriod)
//                            attendanceStatus = "Present";
//                        else if (currentTime > OnTimeEnd + GracePeriod && currentTime <= LateEnd)
//                            attendanceStatus = "Late";
//                        else
//                            attendanceStatus = "Absent";

//                        // Insert Time In
//                        string sql = @"
//                    INSERT INTO Attendance (EmployeeID, AttendanceDate, TimeIn, Status)
//                    VALUES (@EmployeeID, @Date, @TimeIn, @Status)";

//                        using (SqlCommand cmd = new SqlCommand(sql, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                            cmd.Parameters.AddWithValue("@Date", todayDate);
//                            cmd.Parameters.AddWithValue("@TimeIn", now);
//                            cmd.Parameters.AddWithValue("@Status", attendanceStatus);

//                            success = cmd.ExecuteNonQuery() > 0;
//                        }

//                        UpdateStatusLabel(success, action, attendanceStatus);
//                        return;
//                    }

//                    // ==================================
//                    // 3. HANDLE TIME OUT
//                    // ==================================
//                    if (action == "Time Out")
//                    {
//                        // a. Prevent Time Out if no Time In
//                        if (existingTimeIn == null)
//                        {
//                            MessageBox.Show("No Time In record found. Please consult Super Admin.", "Cannot Time Out", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                            return;
//                        }

//                        // b. Prevent double Time Out
//                        if (existingTimeOut != null)
//                        {
//                            MessageBox.Show("You already timed out today.", "Already Timed Out", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                            return;
//                        }

//                        // c. Prevent TimeOut recorded at same minute as TimeIn
//                        if (Math.Abs((now - existingTimeIn.Value).TotalMinutes) < 1)
//                        {
//                            MessageBox.Show("Time Out too close to Time In. Please wait a moment.", "Invalid Time Out", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                            return;
//                        }

//                        // d. Continue to compute hours (your existing code untouched)
//                        DateTime realTimeIn = existingTimeIn.Value;
//                        DateTime realTimeOut = now;

//                        DateTime countedStart = new DateTime(todayDate.Year, todayDate.Month, todayDate.Day, 8, 0, 0);
//                        if (realTimeIn.TimeOfDay > new TimeSpan(8, 0, 0))
//                            countedStart = realTimeIn;

//                        DateTime countedEnd = realTimeOut;

//                        double totalHours = (countedEnd - countedStart).TotalHours;

//                        if (countedStart.TimeOfDay < new TimeSpan(12, 0, 0) &&
//                            countedEnd.TimeOfDay > new TimeSpan(13, 0, 0))
//                        {
//                            totalHours -= 1;
//                        }

//                        string finalStatus = "Present";

//                        if (totalHours >= 7)
//                            finalStatus = "Full Day";
//                        else if (totalHours >= 4)
//                        {
//                            if (realTimeIn.TimeOfDay >= new TimeSpan(8, 0, 0) &&
//                                realTimeIn.TimeOfDay <= new TimeSpan(9, 0, 0) &&
//                                realTimeOut.TimeOfDay <= new TimeSpan(12, 30, 0))
//                                finalStatus = "Half Day";
//                            else
//                                finalStatus = "Undertime";
//                        }
//                        else
//                            finalStatus = "Absent";

//                        if (realTimeOut.TimeOfDay >= FullDayTimeoutWindowStart &&
//                            realTimeOut.TimeOfDay <= FullDayTimeoutWindowEnd)
//                        {
//                            finalStatus = "PendingAdminReview";
//                        }

//                        // SAVE TIME OUT
//                        string updateSql = @"
//                    UPDATE Attendance
//                    SET TimeOut=@TimeOut, Status=@Status
//                    WHERE EmployeeID=@EmployeeID AND AttendanceDate=@Date";

//                        using (SqlCommand cmd = new SqlCommand(updateSql, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@TimeOut", realTimeOut);
//                            cmd.Parameters.AddWithValue("@Status", finalStatus);
//                            cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                            cmd.Parameters.AddWithValue("@Date", todayDate);

//                            success = cmd.ExecuteNonQuery() > 0;
//                        }

//                        // Save hours worked
//                        try
//                        {
//                            string hoursSql = @"UPDATE Attendance SET HoursWorked = @HoursWorked WHERE EmployeeID=@EmployeeID AND AttendanceDate=@Date";
//                            using (SqlCommand hcmd = new SqlCommand(hoursSql, conn))
//                            {
//                                hcmd.Parameters.AddWithValue("@HoursWorked", Math.Max(0, Math.Round(totalHours, 2)));
//                                hcmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                                hcmd.Parameters.AddWithValue("@Date", todayDate);
//                                hcmd.ExecuteNonQuery();
//                            }
//                        }
//                        catch { }

//                        UpdateStatusLabel(success, action, finalStatus);
//                        return;
//                    }
//                }
//            }
//            catch
//            {
//                UpdateStatusLabel(false, action, attendanceStatus);
//            }
//        }



//        private DateTime? PromptForManualTimeIn()
//        {
//            using (Form prompt = new Form())
//            {
//                prompt.Width = 350;
//                prompt.Height = 180;
//                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
//                prompt.Text = "Manual Time In";
//                prompt.StartPosition = FormStartPosition.CenterParent;

//                Label textLabel = new Label() { Left = 10, Top = 20, Text = "Enter Time In (HH:mm) for today:" };
//                TextBox inputBox = new TextBox() { Left = 10, Top = 50, Width = 300 };
//                inputBox.Text = DateTime.Now.ToString("HH:mm");

//                Button confirmation = new Button() { Text = "OK", Left = 160, Width = 70, Top = 90, DialogResult = DialogResult.OK };
//                Button cancel = new Button() { Text = "Cancel", Left = 240, Width = 70, Top = 90, DialogResult = DialogResult.Cancel };

//                prompt.Controls.Add(textLabel);
//                prompt.Controls.Add(inputBox);
//                prompt.Controls.Add(confirmation);
//                prompt.Controls.Add(cancel);
//                prompt.AcceptButton = confirmation;
//                prompt.CancelButton = cancel;

//                if (prompt.ShowDialog() == DialogResult.OK)
//                {
//                    if (TimeSpan.TryParse(inputBox.Text, out TimeSpan t))
//                    {
//                        DateTime today = DateTime.Now.Date + t;
//                        return today;
//                    }
//                    else
//                    {
//                        MessageBox.Show("Invalid time format. Please use HH:mm.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                        return null;
//                    }
//                }
//                else
//                {
//                    return null;
//                }
//            }
//        }

//        private void UpdateStatusLabel(bool success, string action, string attendanceStatus)
//        {
//            if (success)
//            {
//                AttendanceStatusLbl.ForeColor = Color.Green;
//                AttendanceStatusLbl.Text = $"{action} recorded successfully! Status: {attendanceStatus}";
//            }
//            else
//            {
//                AttendanceStatusLbl.ForeColor = Color.Red;
//                AttendanceStatusLbl.Text = $"{action} failed. Please try again.";
//            }
//        }


//    }
//}







//Gumagana complete attendance logic



//using AForge.Video.DirectShow;
//using OpenCvSharp;
//using OpenCvSharp.Dnn;
//using OpenCvSharp.Extensions;
//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using Microsoft.ML.OnnxRuntime;
//using Microsoft.ML.OnnxRuntime.Tensors;
//using System.Data.SqlClient;

//using OcvSize = OpenCvSharp.Size;

//namespace Siticone_hrms
//{
//    public partial class Facerecognitionkioskmode : Form
//    {
//        // ====== REAL CLOCK ======
//        public DateTime CurrentTime { get; private set; }

//        // ====== Camera / DNN ======
//        private VideoCapture capture;
//        private PictureBox previewBox;
//        private volatile bool isCameraRunning = false;
//        private Task cameraTask;
//        private CancellationTokenSource cameraCts;
//        private Net faceNet;

//        // Face detection smoothing
//        private Rect smoothedFace = new Rect();
//        private bool hasFace = false;

//        // Power save thresholds
//        private readonly int dimThresholdSeconds = 20;
//        private readonly int sleepThresholdSeconds = 30;
//        private readonly int normalDetectionInterval = 5;
//        private readonly int dimDetectionInterval = 30;

//        private DateTime lastFaceTime;
//        private bool isDimMode = false;
//        private bool isSleepMode = false;
//        private bool isWakingUp = false;
//        private int detectionInterval;

//        private double wakeBrightness = 0.3;
//        private int wakeFaceCounter = 0;
//        private DateTime sleepStartTime;

//        // Attendance helpers
//        private Dictionary<int, string> LastAttendanceAction = new Dictionary<int, string>();

//        // Shift settings (updated to match clarified rules)
//        private readonly TimeSpan ShiftStart = new TimeSpan(8, 0, 0);
//        private readonly TimeSpan ShiftEnd = new TimeSpan(17, 0, 0);
//        private readonly TimeSpan EarliestTimeIn = new TimeSpan(7, 0, 0); // changed to 7:00 AM
//        private readonly TimeSpan LatestAllowedTimeIn = new TimeSpan(9, 0, 0); // changed to 9:00 AM
//        private readonly TimeSpan FullDayTimeoutWindowStart = new TimeSpan(15, 0, 0); // 3:00 PM (admin review)
//        private readonly TimeSpan FullDayTimeoutWindowEnd = new TimeSpan(16, 59, 59); // 4:59:59 PM
//        private readonly TimeSpan HalfDayTimeoutWindowStart = new TimeSpan(12, 0, 0); // 12:00 NN
//        private readonly TimeSpan HalfDayTimeoutWindowEnd = new TimeSpan(12, 30, 0); // 12:30 PM
//        private readonly TimeSpan GracePeriod = new TimeSpan(0, 10, 0);
//        // Attendance windows

//        private readonly TimeSpan OnTimeEnd = new TimeSpan(8, 10, 0);  // 8:10 AM
//        private readonly TimeSpan LateStart = new TimeSpan(8, 11, 0);  // 8:11 AM
//        private readonly TimeSpan LateEnd = new TimeSpan(9, 0, 0);  // 9:00 AM


//        private const string ConnString =
//            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;Integrated Security=True;Connect Timeout=30";


//        private readonly decimal PenaltyPerMinute = 1.00m;
//        private readonly decimal MissingLogPenalty = 50.00m;

//        public Facerecognitionkioskmode()
//        {
//            InitializeComponent();
//            this.Disposed += Facerecognitionkioskmode_Disposed;

//        }

//        public class EmployeeFaceData
//        {
//            public int EmployeeID { get; set; }
//            public string Name { get; set; }
//            public float[] Embedding { get; set; }
//        }


//        public void SetCurrentTime()
//        {
//            CurrentTime = DateTime.Now;

//        }
//        public void DisplaySystemTime()
//        {
//            Currenttime.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy | hh:mm:ss tt");
//        }
//        private void Facerecognitionkioskmode_Load(object sender, EventArgs e)
//        {

//            try
//            {
//                string modelDir = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release";
//                string modelFile = Path.Combine(modelDir, "res10_300x300_ssd_iter_140000_fp16.caffemodel");
//                string configFile = Path.Combine(modelDir, "deploy.prototxt");

//                if (!File.Exists(modelFile) || !File.Exists(configFile))
//                {
//                    MessageBox.Show(
//                        $"❌ DNN model or config file not found!\n\nExpected:\n{modelFile}\n{configFile}",
//                        "Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                faceNet = CvDnn.ReadNetFromCaffe(configFile, modelFile);


//                SetCurrentTime();
//                InitializeRealtimeClock();

//                lastFaceTime = DateTime.Now;
//                sleepStartTime = DateTime.Now;

//                InitializeCameraPreview();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error initializing DNN: " + ex.Message);
//            }
//        }


//        public void InitializeCameraPreview()
//        {
//            if (previewBox == null)
//            {
//                previewBox = new PictureBox
//                {
//                    Dock = DockStyle.Fill,
//                    BackColor = Color.Black,
//                    SizeMode = PictureBoxSizeMode.Zoom
//                };
//                Campanel.Controls.Add(previewBox);
//                Campanel.Controls.SetChildIndex(previewBox, 0);
//            }

//            int cameraIndex = GetCameraIndexByName("eMeet");
//            if (cameraIndex == -1)
//            {
//                MessageBox.Show("eMeet webcam not found. Please connect it first.");
//                return;
//            }

//            StartCamera(cameraIndex);
//        }

//        private int GetCameraIndexByName(string keyword)
//        {
//            var videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
//            for (int i = 0; i < videoDevices.Count; i++)
//            {
//                if (videoDevices[i].Name.ToLower().Contains(keyword.ToLower()))
//                    return i;
//            }
//            return -1;
//        }

//        private void StartCamera(int selectedCameraIndex)
//        {
//            try
//            {
//                StopCamera();

//                capture = new VideoCapture(selectedCameraIndex);
//                if (!capture.IsOpened())
//                {
//                    MessageBox.Show("Unable to open camera. Make sure your eMeet webcam is connected!");
//                    return;
//                }

//                capture.Set(VideoCaptureProperties.FrameWidth, 1280);
//                capture.Set(VideoCaptureProperties.FrameHeight, 720);
//                capture.Set(VideoCaptureProperties.Fps, 30);

//                detectionInterval = normalDetectionInterval;
//                smoothedFace = new Rect();
//                hasFace = false;
//                isDimMode = false;
//                isSleepMode = false;
//                isWakingUp = false;
//                lastFaceTime = DateTime.Now;
//                wakeBrightness = 1.0;
//                wakeFaceCounter = 0;

//                isCameraRunning = true;
//                cameraCts = new CancellationTokenSource();
//                var token = cameraCts.Token;

//                cameraTask = Task.Run(() => CameraLoop(token), token);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error starting camera: " + ex.Message);
//            }
//        }

//        private void CameraLoop(CancellationToken token)
//        {
//            Mat frame = new Mat();
//            int frameCount = 0;

//            try
//            {
//                while (!token.IsCancellationRequested && isCameraRunning)
//                {
//                    if (!capture.Read(frame) || frame.Empty())
//                    {
//                        Thread.Sleep(5);
//                        continue;
//                    }

//                    Cv2.Flip(frame, frame, FlipMode.Y);

//                    TimeSpan idleTime = DateTime.Now - lastFaceTime;

//                    if (!isSleepMode && idleTime.TotalSeconds > sleepThresholdSeconds)
//                    {
//                        isSleepMode = true;
//                        isDimMode = false;
//                        isWakingUp = false;
//                        detectionInterval = int.MaxValue;
//                        sleepStartTime = DateTime.Now;
//                        wakeFaceCounter = 0;
//                    }

//                    if (isSleepMode)
//                    {
//                        using (Mat sleepFrame = frame * 0.3)
//                        {
//                            PutCenteredText(sleepFrame, "SLEEP MODE");
//                            DisplayFrameForPreview(sleepFrame);

//                            if (frameCount % 60 == 0)
//                            {
//                                var faces = DetectFacesSafely(frame);
//                                if (faces.Length > 0)
//                                {
//                                    wakeFaceCounter++;
//                                    if (wakeFaceCounter >= 10 && (DateTime.Now - sleepStartTime).TotalSeconds > 3)
//                                    {
//                                        isSleepMode = false;
//                                        isWakingUp = true;
//                                        detectionInterval = normalDetectionInterval;
//                                        lastFaceTime = DateTime.Now;
//                                        wakeBrightness = 0.3;
//                                        wakeFaceCounter = 0;
//                                    }
//                                }
//                                else
//                                {
//                                    wakeFaceCounter = 0;
//                                }
//                            }
//                        }

//                        frameCount++;
//                        continue;
//                    }

//                    if (isWakingUp)
//                    {
//                        wakeBrightness += 0.05;
//                        if (wakeBrightness >= 1.0)
//                        {
//                            wakeBrightness = 1.0;
//                            isWakingUp = false;
//                        }
//                        frame *= wakeBrightness;
//                    }

//                    if (!isDimMode && idleTime.TotalSeconds > dimThresholdSeconds)
//                    {
//                        isDimMode = true;
//                        detectionInterval = dimDetectionInterval;
//                    }
//                    else if (isDimMode && idleTime.TotalSeconds <= dimThresholdSeconds)
//                    {
//                        isDimMode = false;
//                        detectionInterval = normalDetectionInterval;
//                    }

//                    if (isDimMode)
//                        frame *= 0.5;

//                    if (frameCount % Math.Max(1, detectionInterval) == 0)
//                    {
//                        var faces = DetectFacesSafely(frame);
//                        if (faces.Length > 0)
//                        {
//                            var largestFace = faces.OrderByDescending(f => f.Width * f.Height).First();

//                            if (hasFace)
//                            {
//                                largestFace.X = (largestFace.X + smoothedFace.X) / 2;
//                                largestFace.Y = (largestFace.Y + smoothedFace.Y) / 2;
//                                largestFace.Width = (largestFace.Width + smoothedFace.Width) / 2;
//                                largestFace.Height = (largestFace.Height + smoothedFace.Height) / 2;
//                            }

//                            smoothedFace = largestFace;
//                            hasFace = true;
//                            lastFaceTime = DateTime.Now;
//                        }
//                        else
//                        {
//                            hasFace = false;
//                        }
//                    }

//                    if (hasFace)
//                        Cv2.Rectangle(frame, smoothedFace, Scalar.LimeGreen, 3);

//                    DisplayFrameForPreview(frame);
//                    frameCount++;
//                    Thread.Sleep(1);
//                }
//            }
//            catch (Exception ex)
//            {
//                BeginInvoke((Action)(() => MessageBox.Show("Camera loop error: " + ex.Message)));
//            }
//            finally
//            {
//                frame?.Dispose();
//            }
//        }

//        private Rect[] DetectFacesSafely(Mat sourceFrame)
//        {
//            using (Mat frameClone = sourceFrame.Clone())
//            {
//                try
//                {
//                    using (Mat blob = CvDnn.BlobFromImage(frameClone, 1.0, new OcvSize(300, 300),
//                        new Scalar(104, 177, 123), false, false))
//                    {
//                        lock (faceNet)
//                        {
//                            faceNet.SetInput(blob);
//                            using (Mat detections = faceNet.Forward())
//                            {
//                                var faces = new List<Rect>();
//                                for (int i = 0; i < detections.Size(2); i++)
//                                {
//                                    float confidence = detections.At<float>(0, 0, i, 2);
//                                    if (confidence > 0.5f)
//                                    {
//                                        int x1 = (int)(detections.At<float>(0, 0, i, 3) * frameClone.Width);
//                                        int y1 = (int)(detections.At<float>(0, 0, i, 4) * frameClone.Height);
//                                        int x2 = (int)(detections.At<float>(0, 0, i, 5) * frameClone.Width);
//                                        int y2 = (int)(detections.At<float>(0, 0, i, 6) * frameClone.Height);
//                                        faces.Add(new Rect(x1, y1, x2 - x1, y2 - y1));
//                                    }
//                                }
//                                return faces.ToArray();
//                            }
//                        }
//                    }
//                }
//                catch
//                {
//                    return Array.Empty<Rect>();
//                }
//            }
//        }

//        private void DisplayFrameForPreview(Mat frame)
//        {
//            try
//            {
//                int targetW = Math.Max(160, previewBox.Width);
//                int targetH = Math.Max(120, previewBox.Height);

//                using (var resized = new Mat())
//                {
//                    Cv2.Resize(frame, resized, new OcvSize(targetW, targetH));
//                    Bitmap bmp = BitmapConverter.ToBitmap(resized);

//                    if (previewBox.IsHandleCreated)
//                    {
//                        previewBox.BeginInvoke((Action)(() =>
//                        {
//                            previewBox.Image?.Dispose();
//                            previewBox.Image = bmp;
//                        }));
//                    }
//                    else
//                    {
//                        bmp.Dispose();
//                    }
//                }
//            }
//            catch { }
//        }

//        private void PutCenteredText(Mat mat, string text)
//        {
//            Cv2.PutText(mat, text,
//                new OpenCvSharp.Point(mat.Width / 4, mat.Height / 2),
//                HersheyFonts.HersheySimplex, 1.2, Scalar.Red, 3);
//        }

//        private void Facerecognitionkioskmode_Disposed(object sender, EventArgs e)
//        {
//            StopCamera();
//            faceNet?.Dispose();
//        }

//        public void StopCamera()
//        {
//            try
//            {
//                isCameraRunning = false;
//                cameraCts?.Cancel();
//                cameraTask?.Wait(200);

//                capture?.Release();
//                capture?.Dispose();
//                capture = null;

//                if (previewBox?.Image != null)
//                {
//                    previewBox.Image.Dispose();
//                    previewBox.Image = null;
//                }
//            }
//            catch { }
//        }


//        private void InitializeRealtimeClock()
//        {
//            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 1000 };
//            timer.Tick += (s, e) => DisplaySystemTime();
//            timer.Start();
//        }

//        private void AdminAccess_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            using (var pinForm = new PinAuthenticationForm())
//            {
//                pinForm.ShowDialog();
//                if (pinForm.IsAuthenticated)
//                {
//                    PinAuthenticationForm kiosk = new PinAuthenticationForm();
//                    kiosk.Show();
//                }
//                else
//                {
//                    MessageBox.Show(
//                        "Super Admin verification failed. Access denied.",
//                        "Unauthorized Access",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Warning
//                    );
//                }
//            }
//        }

//        private void Campanel_Paint(object sender, PaintEventArgs e) { }
//        private void Currenttimelabel_Click(object sender, EventArgs e) { }


//        private async void CapturefaceBtn_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                if (capture == null || !capture.IsOpened())
//                {
//                    MessageBox.Show("Camera not initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                using (Mat frame = new Mat())
//                {
//                    if (!capture.Read(frame) || frame.Empty())
//                    {
//                        MessageBox.Show("No camera frame detected. Please check your webcam.", "Camera Error");
//                        return;
//                    }

//                    Cv2.Flip(frame, frame, FlipMode.Y);

//                    var registeredFaces = LoadAllEmployeeEmbeddings();
//                    if (registeredFaces.Count == 0)
//                    {
//                        MessageBox.Show("No registered face embeddings found in the database.", "Error");
//                        return;
//                    }

//                    float[] liveEmbedding = GenerateEmbedding(frame);
//                    if (liveEmbedding == null)
//                    {
//                        MessageBox.Show("Failed to generate embedding from live camera frame.", "Error");
//                        return;
//                    }

//                    float highestSimilarity = 0f;
//                    string matchedName = null;
//                    int matchedEmployeeID = 0;

//                    foreach (var emp in registeredFaces)
//                    {
//                        float similarity = CosineSimilarity(emp.Embedding, liveEmbedding);
//                        if (similarity > highestSimilarity)
//                        {
//                            highestSimilarity = similarity;
//                            matchedName = emp.Name;
//                            matchedEmployeeID = emp.EmployeeID;
//                        }
//                    }

//                    if (highestSimilarity >= 0.85f)
//                    {
//                        EmpIdLbl.Text = $"Employee ID: {matchedEmployeeID}";
//                        EmployeeName.Text = $"Name: {matchedName}";


//                        bool hasTimeIn = false;
//                        bool hasTimeOut = false;
//                        DateTime? dbTimeIn = null;

//                        using (SqlConnection conn = new SqlConnection(ConnString))
//                        {
//                            conn.Open();
//                            string query = "SELECT TimeIn, TimeOut FROM Attendance WHERE EmployeeID=@EmployeeID AND AttendanceDate=@Date";
//                            using (SqlCommand cmd = new SqlCommand(query, conn))
//                            {
//                                cmd.Parameters.AddWithValue("@EmployeeID", matchedEmployeeID);
//                                cmd.Parameters.AddWithValue("@Date", DateTime.Now.Date);

//                                using (var reader = cmd.ExecuteReader())
//                                {
//                                    if (reader.Read())
//                                    {
//                                        dbTimeIn = reader.IsDBNull(0) ? (DateTime?)null : reader.GetDateTime(0);
//                                        DateTime? dbTimeOut = reader.IsDBNull(1) ? (DateTime?)null : reader.GetDateTime(1);

//                                        hasTimeIn = dbTimeIn != null;
//                                        hasTimeOut = dbTimeOut != null;
//                                    }
//                                }
//                            }
//                        }

//                        DateTime now = DateTime.Now;
//                        TimeSpan nowTOD = now.TimeOfDay;


//                        if (!hasTimeIn)
//                        {

//                            if (nowTOD > LatestAllowedTimeIn)
//                            {
//                                AttendanceStatusLbl.Text = "❌ Latest allowed time-in is 9:00 AM. Please consult Super Admin.";
//                                AttendanceStatusLbl.ForeColor = Color.Red;
//                                return;
//                            }


//                            RecordAttendance(matchedEmployeeID, "Time In");
//                        }
//                        else if (hasTimeIn && !hasTimeOut)
//                        {


//                            RecordAttendance(matchedEmployeeID, "Time Out");
//                        }
//                        else
//                        {

//                            AttendanceStatusLbl.Text = "✅ Attendance already completed for today.";
//                            AttendanceStatusLbl.ForeColor = Color.Green;
//                        }
//                    }
//                    else
//                    {
//                        EmpIdLbl.Text = "Employee ID: ---";
//                        EmployeeName.Text = "Name: Unknown";
//                        AttendanceStatusLbl.Text = "❌ Face Unmatched";
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error during face capture: " + ex.Message, "Error");
//            }
//        }


//        private float[] GenerateEmbedding(Mat faceImage)
//        {
//            try
//            {

//                Cv2.Resize(faceImage, faceImage, new OpenCvSharp.Size(112, 112));

//                var blob = new float[1 * 3 * 112 * 112];
//                int index = 0;
//                for (int y = 0; y < 112; y++)
//                {
//                    for (int x = 0; x < 112; x++)
//                    {
//                        var color = faceImage.At<Vec3b>(y, x);
//                        blob[index++] = color[2] / 255.0f; // R
//                        blob[index++] = color[1] / 255.0f; // G
//                        blob[index++] = color[0] / 255.0f; // B
//                    }
//                }

//                var inputTensor = new DenseTensor<float>(blob, new[] { 1, 3, 112, 112 });

//                string modelPath = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release\w600k_mbf.onnx";
//                using (var session = new InferenceSession(modelPath))
//                {
//                    var inputs = new List<NamedOnnxValue>
//                            {
//                                NamedOnnxValue.CreateFromTensor("input.1", inputTensor)
//                            };

//                    using (var results = session.Run(inputs))
//                    {
//                        var embedding = results.First().AsEnumerable<float>().ToArray();
//                        return embedding;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Embedding generation failed: " + ex.Message);
//                return null;
//            }
//        }

//        private float CosineSimilarity(float[] v1, float[] v2)
//        {
//            float dot = 0f, mag1 = 0f, mag2 = 0f;
//            int len = Math.Min(v1.Length, v2.Length);
//            for (int i = 0; i < len; i++)
//            {
//                dot += v1[i] * v2[i];
//                mag1 += v1[i] * v1[i];
//                mag2 += v2[i] * v2[i];
//            }
//            double denom = Math.Sqrt(mag1) * Math.Sqrt(mag2);
//            if (denom <= 1e-12) return 0f;
//            return (float)(dot / denom);
//        }

//        private List<EmployeeFaceData> LoadAllEmployeeEmbeddings()
//        {
//            var list = new List<EmployeeFaceData>();

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(ConnString))
//                {
//                    conn.Open();
//                    string query = "SELECT EmployeeID, FullName, FaceEmbedding FROM Employees WHERE FaceEmbedding IS NOT NULL";
//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    using (SqlDataReader reader = cmd.ExecuteReader())
//                    {
//                        while (reader.Read())
//                        {
//                            int id = reader.GetInt32(0);
//                            string name = reader.GetString(1);
//                            byte[] bytes = (byte[])reader["FaceEmbedding"];

//                            // Assuming float32 embeddings stored raw
//                            float[] embedding = new float[bytes.Length / 4];
//                            Buffer.BlockCopy(bytes, 0, embedding, 0, bytes.Length);

//                            list.Add(new EmployeeFaceData
//                            {
//                                EmployeeID = id,
//                                Name = name,
//                                Embedding = embedding
//                            });
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Database error: " + ex.Message);
//            }

//            return list;
//        }



//        private static readonly Dictionary<int, DateTime> LastScan = new Dictionary<int, DateTime>();

//        private void RecordAttendance(int employeeID, string action)
//        {
//            DateTime now = DateTime.Now;
//            DateTime todayDate = now.Date;
//            string attendanceStatus = "";
//            string remarks = "";
//            bool success = false;

//            // Prevent accidental double scan within 30 seconds
//            if (LastScan.ContainsKey(employeeID) && (now - LastScan[employeeID]).TotalSeconds < 30)
//            {
//                MessageBox.Show("You're already Time In.", "Duplicate Scan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }
//            LastScan[employeeID] = now;

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(ConnString))
//                {
//                    conn.Open();

//                    // Fetch existing record for today
//                    DateTime? existingTimeIn = null;
//                    DateTime? existingTimeOut = null;

//                    string checkSql = "SELECT TimeIn, TimeOut FROM Attendance WHERE EmployeeID=@EmployeeID AND AttendanceDate=@Date";
//                    using (SqlCommand chk = new SqlCommand(checkSql, conn))
//                    {
//                        chk.Parameters.AddWithValue("@EmployeeID", employeeID);
//                        chk.Parameters.AddWithValue("@Date", todayDate);

//                        using (SqlDataReader dr = chk.ExecuteReader())
//                        {
//                            if (dr.Read())
//                            {
//                                if (dr["TimeIn"] != DBNull.Value) existingTimeIn = Convert.ToDateTime(dr["TimeIn"]);
//                                if (dr["TimeOut"] != DBNull.Value) existingTimeOut = Convert.ToDateTime(dr["TimeOut"]);
//                            }
//                        }
//                    }

//                    // =======================
//                    // HANDLE TIME IN
//                    // =======================
//                    if (action == "Time In")
//                    {
//                        if (existingTimeIn != null)
//                        {
//                            MessageBox.Show("You already timed in today.", "Already Timed In", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                            return;
//                        }

//                        TimeSpan currentTime = now.TimeOfDay;

//                        if (currentTime < new TimeSpan(7, 0, 0))
//                        {
//                            MessageBox.Show("Cannot Time In before 7:00 AM.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                            return;
//                        }
//                        else if (currentTime <= new TimeSpan(8, 0, 0))
//                            attendanceStatus = "On time/working";
//                        else if (currentTime <= new TimeSpan(9, 0, 0))
//                            attendanceStatus = "Late/working";
//                        else
//                        {
//                            MessageBox.Show("Time In denied. Please consult Super Admin.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                            return;
//                        }

//                        string sql = @"INSERT INTO Attendance (EmployeeID, AttendanceDate, TimeIn, Status) 
//                               VALUES (@EmployeeID,@Date,@TimeIn,@Status)";
//                        using (SqlCommand cmd = new SqlCommand(sql, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                            cmd.Parameters.AddWithValue("@Date", todayDate);
//                            cmd.Parameters.AddWithValue("@TimeIn", now);
//                            cmd.Parameters.AddWithValue("@Status", attendanceStatus);
//                            cmd.Parameters.AddWithValue("@Remarks", remarks);

//                            success = cmd.ExecuteNonQuery() > 0;
//                        }

//                        UpdateStatusLabel(success, action, attendanceStatus);
//                        return;
//                    }

//                    // =======================
//                    // HANDLE TIME OUT
//                    // =======================
//                    if (action == "Time Out")
//                    {
//                        // Restrict Time Out only between 9:01 AM – 6:00 PM
//                        if (now.TimeOfDay < new TimeSpan(9, 1, 0) || now.TimeOfDay > new TimeSpan(18, 0, 0))
//                        {
//                            MessageBox.Show("Time Out is only allowed between 9:01 AM and 6:00 PM.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                            return;
//                        }

//                        if (existingTimeOut != null)
//                        {
//                            MessageBox.Show("You already timed out today.", "Already Timed Out", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                            return;
//                        }

//                        // Partial/absent scenario if no Time In
//                        if (existingTimeIn == null)
//                        {
//                            attendanceStatus = "Partial/absent";
//                            remarks = "No Time In recorded";
//                            string sqlPartial = @"INSERT INTO Attendance (EmployeeID, AttendanceDate, TimeOut, Status, Remarks) 
//                                          VALUES (@EmployeeID,@Date,@TimeOut,@Status,@Remarks)";
//                            using (SqlCommand cmd = new SqlCommand(sqlPartial, conn))
//                            {
//                                cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                                cmd.Parameters.AddWithValue("@Date", todayDate);
//                                cmd.Parameters.AddWithValue("@TimeOut", now);
//                                cmd.Parameters.AddWithValue("@Status", attendanceStatus);
//                                cmd.Parameters.AddWithValue("@Remarks", remarks);

//                                success = cmd.ExecuteNonQuery() > 0;
//                            }

//                            UpdateStatusLabel(success, action, attendanceStatus);
//                            return;
//                        }

//                        // Compute hours for normal Time Out
//                        DateTime realTimeIn = existingTimeIn.Value;
//                        DateTime realTimeOut = now;

//                        if ((realTimeOut - realTimeIn).TotalMinutes < 1)
//                        {
//                            MessageBox.Show("Time Out too close to Time In. Please wait a moment.", "Invalid Time Out", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                            return;
//                        }

//                        DateTime countedStart = realTimeIn.TimeOfDay > new TimeSpan(8, 0, 0)
//                            ? realTimeIn
//                            : new DateTime(todayDate.Year, todayDate.Month, todayDate.Day, 8, 0, 0);

//                        DateTime countedEnd = realTimeOut;
//                        double totalHours = (countedEnd - countedStart).TotalHours;

//                        // Lunch deduction (12:00 PM - 1:00 PM)
//                        if (countedStart.TimeOfDay < new TimeSpan(12, 0, 0) && countedEnd.TimeOfDay > new TimeSpan(13, 0, 0))
//                            totalHours -= 1;

//                        // Determine final status based on worked hours
//                        if (totalHours >= 7)
//                            attendanceStatus = "Full Day";
//                        else if (totalHours >= 4)
//                            attendanceStatus = "Half Day";
//                        else
//                            attendanceStatus = "Undertime";

//                        remarks = "Time Out recorded";

//                        string updateSql = @"UPDATE Attendance 
//                                     SET TimeOut=@TimeOut, Status=@Status, TotalHoursWorked=@HoursWorked, Remarks=@Remarks
//                                     WHERE EmployeeID=@EmployeeID AND AttendanceDate=@Date";
//                        using (SqlCommand cmd = new SqlCommand(updateSql, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@TimeOut", realTimeOut);
//                            cmd.Parameters.AddWithValue("@Status", attendanceStatus);
//                            cmd.Parameters.AddWithValue("@HoursWorked", Math.Round(totalHours, 2));
//                            cmd.Parameters.AddWithValue("@Remarks", remarks);
//                            cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                            cmd.Parameters.AddWithValue("@Date", todayDate);

//                            success = cmd.ExecuteNonQuery() > 0;
//                        }

//                        UpdateStatusLabel(success, action, attendanceStatus);
//                        return;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                UpdateStatusLabel(false, action, "");
//                MessageBox.Show("Error recording attendance: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private DateTime? PromptForManualTimeIn()
//        {
//            using (Form prompt = new Form())
//            {
//                prompt.Width = 350;
//                prompt.Height = 180;
//                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
//                prompt.Text = "Manual Time In";
//                prompt.StartPosition = FormStartPosition.CenterParent;

//                Label textLabel = new Label() { Left = 10, Top = 20, Text = "Enter Time In (HH:mm) for today:" };
//                TextBox inputBox = new TextBox() { Left = 10, Top = 50, Width = 300 };
//                inputBox.Text = DateTime.Now.ToString("HH:mm");

//                Button confirmation = new Button() { Text = "OK", Left = 160, Width = 70, Top = 90, DialogResult = DialogResult.OK };
//                Button cancel = new Button() { Text = "Cancel", Left = 240, Width = 70, Top = 90, DialogResult = DialogResult.Cancel };

//                prompt.Controls.Add(textLabel);
//                prompt.Controls.Add(inputBox);
//                prompt.Controls.Add(confirmation);
//                prompt.Controls.Add(cancel);
//                prompt.AcceptButton = confirmation;
//                prompt.CancelButton = cancel;

//                if (prompt.ShowDialog() == DialogResult.OK)
//                {
//                    if (TimeSpan.TryParse(inputBox.Text, out TimeSpan t))
//                    {
//                        DateTime today = DateTime.Now.Date + t;
//                        return today;
//                    }
//                    else
//                    {
//                        MessageBox.Show("Invalid time format. Please use HH:mm.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                        return null;
//                    }
//                }
//                else
//                {
//                    return null;
//                }
//            }
//        }

//        private void UpdateStatusLabel(bool success, string action, string attendanceStatus)
//        {
//            if (success)
//            {
//                AttendanceStatusLbl.ForeColor = Color.Green;
//                AttendanceStatusLbl.Text = $"{action} recorded successfully! Status: {attendanceStatus}";
//            }
//            else
//            {
//                AttendanceStatusLbl.ForeColor = Color.Red;
//                AttendanceStatusLbl.Text = $"{action} failed. Please try again.";
//            }
//        }


//    }
//}









//using AForge.Video.DirectShow;
//using OpenCvSharp;
//using OpenCvSharp.Dnn;
//using OpenCvSharp.Extensions;
//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using Microsoft.ML.OnnxRuntime;
//using Microsoft.ML.OnnxRuntime.Tensors;
//using System.Data.SqlClient;

//using OcvSize = OpenCvSharp.Size;

//namespace Siticone_hrms
//{
//    public partial class Facerecognitionkioskmode : Form
//    {
//        // ====== REAL CLOCK ======
//        public DateTime CurrentTime { get; private set; }

//        // ====== Camera / DNN ======
//        private VideoCapture capture;
//        private PictureBox previewBox;
//        private volatile bool isCameraRunning = false;
//        private Task cameraTask;
//        private CancellationTokenSource cameraCts;
//        private Net faceNet;

//        // Face detection smoothing
//        private Rect smoothedFace = new Rect();
//        private bool hasFace = false;

//        // Power save thresholds
//        private readonly int dimThresholdSeconds = 20;
//        private readonly int sleepThresholdSeconds = 30;
//        private readonly int normalDetectionInterval = 5;
//        private readonly int dimDetectionInterval = 30;

//        private DateTime lastFaceTime;
//        private bool isDimMode = false;
//        private bool isSleepMode = false;
//        private bool isWakingUp = false;
//        private int detectionInterval;

//        private double wakeBrightness = 0.3;
//        private int wakeFaceCounter = 0;
//        private DateTime sleepStartTime;

//        // Attendance helpers
//        private Dictionary<int, string> LastAttendanceAction = new Dictionary<int, string>();

//        // Shift settings (updated to match clarified rules)
//        private readonly TimeSpan ShiftStart = new TimeSpan(8, 0, 0);
//        private readonly TimeSpan ShiftEnd = new TimeSpan(17, 0, 0);
//        private readonly TimeSpan EarliestTimeIn = new TimeSpan(7, 0, 0); // changed to 7:00 AM
//        private readonly TimeSpan LatestAllowedTimeIn = new TimeSpan(9, 0, 0); // changed to 9:00 AM
//        private readonly TimeSpan FullDayTimeoutWindowStart = new TimeSpan(15, 0, 0); // 3:00 PM (admin review)
//        private readonly TimeSpan FullDayTimeoutWindowEnd = new TimeSpan(16, 59, 59); // 4:59:59 PM
//        private readonly TimeSpan HalfDayTimeoutWindowStart = new TimeSpan(12, 0, 0); // 12:00 NN
//        private readonly TimeSpan HalfDayTimeoutWindowEnd = new TimeSpan(12, 30, 0); // 12:30 PM
//        private readonly TimeSpan GracePeriod = new TimeSpan(0, 10, 0);
//        // Attendance windows

//        private readonly TimeSpan OnTimeEnd = new TimeSpan(8, 10, 0);  // 8:10 AM
//        private readonly TimeSpan LateStart = new TimeSpan(8, 11, 0);  // 8:11 AM
//        private readonly TimeSpan LateEnd = new TimeSpan(9, 0, 0);  // 9:00 AM


//        private const string ConnString =
//            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;Integrated Security=True;Connect Timeout=30";


//        private readonly decimal PenaltyPerMinute = 1.00m;
//        private readonly decimal MissingLogPenalty = 50.00m;

//        public Facerecognitionkioskmode()
//        {
//            InitializeComponent();
//            this.Disposed += Facerecognitionkioskmode_Disposed;

//        }

//        public class EmployeeFaceData
//        {
//            public int EmployeeID { get; set; }
//            public string Name { get; set; }
//            public float[] Embedding { get; set; }
//        }


//        public void SetCurrentTime()
//        {
//            CurrentTime = DateTime.Now;

//        }
//        public void DisplaySystemTime()
//        {
//            Currenttime.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy | hh:mm:ss tt");
//        }
//        private void Facerecognitionkioskmode_Load(object sender, EventArgs e)
//        {

//            try
//            {
//                string modelDir = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release";
//                string modelFile = Path.Combine(modelDir, "res10_300x300_ssd_iter_140000_fp16.caffemodel");
//                string configFile = Path.Combine(modelDir, "deploy.prototxt");

//                if (!File.Exists(modelFile) || !File.Exists(configFile))
//                {
//                    MessageBox.Show(
//                        $"❌ DNN model or config file not found!\n\nExpected:\n{modelFile}\n{configFile}",
//                        "Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                faceNet = CvDnn.ReadNetFromCaffe(configFile, modelFile);


//                SetCurrentTime();
//                InitializeRealtimeClock();

//                lastFaceTime = DateTime.Now;
//                sleepStartTime = DateTime.Now;

//                InitializeCameraPreview();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error initializing DNN: " + ex.Message);
//            }
//        }


//        public void InitializeCameraPreview()
//        {
//            if (previewBox == null)
//            {
//                previewBox = new PictureBox
//                {
//                    Dock = DockStyle.Fill,
//                    BackColor = Color.Black,
//                    SizeMode = PictureBoxSizeMode.Zoom
//                };
//                Campanel.Controls.Add(previewBox);
//                Campanel.Controls.SetChildIndex(previewBox, 0);
//            }

//            int cameraIndex = GetCameraIndexByName("eMeet");
//            if (cameraIndex == -1)
//            {
//                MessageBox.Show("eMeet webcam not found. Please connect it first.");
//                return;
//            }

//            StartCamera(cameraIndex);
//        }

//        private int GetCameraIndexByName(string keyword)
//        {
//            var videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
//            for (int i = 0; i < videoDevices.Count; i++)
//            {
//                if (videoDevices[i].Name.ToLower().Contains(keyword.ToLower()))
//                    return i;
//            }
//            return -1;
//        }

//        private void StartCamera(int selectedCameraIndex)
//        {
//            try
//            {
//                StopCamera();

//                capture = new VideoCapture(selectedCameraIndex);
//                if (!capture.IsOpened())
//                {
//                    MessageBox.Show("Unable to open camera. Make sure your eMeet webcam is connected!");
//                    return;
//                }

//                capture.Set(VideoCaptureProperties.FrameWidth, 1280);
//                capture.Set(VideoCaptureProperties.FrameHeight, 720);
//                capture.Set(VideoCaptureProperties.Fps, 30);

//                detectionInterval = normalDetectionInterval;
//                smoothedFace = new Rect();
//                hasFace = false;
//                isDimMode = false;
//                isSleepMode = false;
//                isWakingUp = false;
//                lastFaceTime = DateTime.Now;
//                wakeBrightness = 1.0;
//                wakeFaceCounter = 0;

//                isCameraRunning = true;
//                cameraCts = new CancellationTokenSource();
//                var token = cameraCts.Token;

//                cameraTask = Task.Run(() => CameraLoop(token), token);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error starting camera: " + ex.Message);
//            }
//        }

//        private void CameraLoop(CancellationToken token)
//        {
//            Mat frame = new Mat();
//            int frameCount = 0;

//            try
//            {
//                while (!token.IsCancellationRequested && isCameraRunning)
//                {
//                    if (!capture.Read(frame) || frame.Empty())
//                    {
//                        Thread.Sleep(5);
//                        continue;
//                    }

//                    Cv2.Flip(frame, frame, FlipMode.Y);

//                    TimeSpan idleTime = DateTime.Now - lastFaceTime;

//                    if (!isSleepMode && idleTime.TotalSeconds > sleepThresholdSeconds)
//                    {
//                        isSleepMode = true;
//                        isDimMode = false;
//                        isWakingUp = false;
//                        detectionInterval = int.MaxValue;
//                        sleepStartTime = DateTime.Now;
//                        wakeFaceCounter = 0;
//                    }

//                    if (isSleepMode)
//                    {
//                        using (Mat sleepFrame = frame * 0.3)
//                        {
//                            PutCenteredText(sleepFrame, "SLEEP MODE");
//                            DisplayFrameForPreview(sleepFrame);

//                            if (frameCount % 60 == 0)
//                            {
//                                var faces = DetectFacesSafely(frame);
//                                if (faces.Length > 0)
//                                {
//                                    wakeFaceCounter++;
//                                    if (wakeFaceCounter >= 10 && (DateTime.Now - sleepStartTime).TotalSeconds > 3)
//                                    {
//                                        isSleepMode = false;
//                                        isWakingUp = true;
//                                        detectionInterval = normalDetectionInterval;
//                                        lastFaceTime = DateTime.Now;
//                                        wakeBrightness = 0.3;
//                                        wakeFaceCounter = 0;
//                                    }
//                                }
//                                else
//                                {
//                                    wakeFaceCounter = 0;
//                                }
//                            }
//                        }

//                        frameCount++;
//                        continue;
//                    }

//                    if (isWakingUp)
//                    {
//                        wakeBrightness += 0.05;
//                        if (wakeBrightness >= 1.0)
//                        {
//                            wakeBrightness = 1.0;
//                            isWakingUp = false;
//                        }
//                        frame *= wakeBrightness;
//                    }

//                    if (!isDimMode && idleTime.TotalSeconds > dimThresholdSeconds)
//                    {
//                        isDimMode = true;
//                        detectionInterval = dimDetectionInterval;
//                    }
//                    else if (isDimMode && idleTime.TotalSeconds <= dimThresholdSeconds)
//                    {
//                        isDimMode = false;
//                        detectionInterval = normalDetectionInterval;
//                    }

//                    if (isDimMode)
//                        frame *= 0.5;

//                    if (frameCount % Math.Max(1, detectionInterval) == 0)
//                    {
//                        var faces = DetectFacesSafely(frame);
//                        if (faces.Length > 0)
//                        {
//                            var largestFace = faces.OrderByDescending(f => f.Width * f.Height).First();

//                            if (hasFace)
//                            {
//                                largestFace.X = (largestFace.X + smoothedFace.X) / 2;
//                                largestFace.Y = (largestFace.Y + smoothedFace.Y) / 2;
//                                largestFace.Width = (largestFace.Width + smoothedFace.Width) / 2;
//                                largestFace.Height = (largestFace.Height + smoothedFace.Height) / 2;
//                            }

//                            smoothedFace = largestFace;
//                            hasFace = true;
//                            lastFaceTime = DateTime.Now;
//                        }
//                        else
//                        {
//                            hasFace = false;
//                        }
//                    }

//                    if (hasFace)
//                        Cv2.Rectangle(frame, smoothedFace, Scalar.LimeGreen, 3);

//                    DisplayFrameForPreview(frame);
//                    frameCount++;
//                    Thread.Sleep(1);
//                }
//            }
//            catch (Exception ex)
//            {
//                BeginInvoke((Action)(() => MessageBox.Show("Camera loop error: " + ex.Message)));
//            }
//            finally
//            {
//                frame?.Dispose();
//            }
//        }

//        private Rect[] DetectFacesSafely(Mat sourceFrame)
//        {
//            using (Mat frameClone = sourceFrame.Clone())
//            {
//                try
//                {
//                    using (Mat blob = CvDnn.BlobFromImage(frameClone, 1.0, new OcvSize(300, 300),
//                        new Scalar(104, 177, 123), false, false))
//                    {
//                        lock (faceNet)
//                        {
//                            faceNet.SetInput(blob);
//                            using (Mat detections = faceNet.Forward())
//                            {
//                                var faces = new List<Rect>();
//                                for (int i = 0; i < detections.Size(2); i++)
//                                {
//                                    float confidence = detections.At<float>(0, 0, i, 2);
//                                    if (confidence > 0.5f)
//                                    {
//                                        int x1 = (int)(detections.At<float>(0, 0, i, 3) * frameClone.Width);
//                                        int y1 = (int)(detections.At<float>(0, 0, i, 4) * frameClone.Height);
//                                        int x2 = (int)(detections.At<float>(0, 0, i, 5) * frameClone.Width);
//                                        int y2 = (int)(detections.At<float>(0, 0, i, 6) * frameClone.Height);
//                                        faces.Add(new Rect(x1, y1, x2 - x1, y2 - y1));
//                                    }
//                                }
//                                return faces.ToArray();
//                            }
//                        }
//                    }
//                }
//                catch
//                {
//                    return Array.Empty<Rect>();
//                }
//            }
//        }

//        private void DisplayFrameForPreview(Mat frame)
//        {
//            try
//            {
//                int targetW = Math.Max(160, previewBox.Width);
//                int targetH = Math.Max(120, previewBox.Height);

//                using (var resized = new Mat())
//                {
//                    Cv2.Resize(frame, resized, new OcvSize(targetW, targetH));
//                    Bitmap bmp = BitmapConverter.ToBitmap(resized);

//                    if (previewBox.IsHandleCreated)
//                    {
//                        previewBox.BeginInvoke((Action)(() =>
//                        {
//                            previewBox.Image?.Dispose();
//                            previewBox.Image = bmp;
//                        }));
//                    }
//                    else
//                    {
//                        bmp.Dispose();
//                    }
//                }
//            }
//            catch { }
//        }

//        private void PutCenteredText(Mat mat, string text)
//        {
//            Cv2.PutText(mat, text,
//                new OpenCvSharp.Point(mat.Width / 4, mat.Height / 2),
//                HersheyFonts.HersheySimplex, 1.2, Scalar.Red, 3);
//        }

//        private void Facerecognitionkioskmode_Disposed(object sender, EventArgs e)
//        {
//            StopCamera();
//            faceNet?.Dispose();
//        }

//        public void StopCamera()
//        {
//            try
//            {
//                isCameraRunning = false;
//                cameraCts?.Cancel();
//                cameraTask?.Wait(200);

//                capture?.Release();
//                capture?.Dispose();
//                capture = null;

//                if (previewBox?.Image != null)
//                {
//                    previewBox.Image.Dispose();
//                    previewBox.Image = null;
//                }
//            }
//            catch { }
//        }


//        private void InitializeRealtimeClock()
//        {
//            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 1000 };
//            timer.Tick += (s, e) => DisplaySystemTime();
//            timer.Start();
//        }

//        private void AdminAccess_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            using (var pinForm = new PinAuthenticationForm())
//            {
//                pinForm.ShowDialog();
//                if (pinForm.IsAuthenticated)
//                {
//                    PinAuthenticationForm kiosk = new PinAuthenticationForm();
//                    kiosk.Show();
//                }
//                else
//                {
//                    MessageBox.Show(
//                        "Super Admin verification failed. Access denied.",
//                        "Unauthorized Access",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Warning
//                    );
//                }
//            }
//        }

//        private void Campanel_Paint(object sender, PaintEventArgs e) { }
//        private void Currenttimelabel_Click(object sender, EventArgs e) { }


//        private async void CapturefaceBtn_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                if (capture == null || !capture.IsOpened())
//                {
//                    MessageBox.Show("Camera not initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                using (Mat frame = new Mat())
//                {
//                    if (!capture.Read(frame) || frame.Empty())
//                    {
//                        MessageBox.Show("No camera frame detected. Please check your webcam.", "Camera Error");
//                        return;
//                    }

//                    Cv2.Flip(frame, frame, FlipMode.Y);

//                    var registeredFaces = LoadAllEmployeeEmbeddings();
//                    if (registeredFaces.Count == 0)
//                    {
//                        MessageBox.Show("No registered face embeddings found in the database.", "Error");
//                        return;
//                    }

//                    float[] liveEmbedding = GenerateEmbedding(frame);
//                    if (liveEmbedding == null)
//                    {
//                        MessageBox.Show("Failed to generate embedding from live camera frame.", "Error");
//                        return;
//                    }

//                    float highestSimilarity = 0f;
//                    string matchedName = null;
//                    int matchedEmployeeID = 0;

//                    foreach (var emp in registeredFaces)
//                    {
//                        float similarity = CosineSimilarity(emp.Embedding, liveEmbedding);
//                        if (similarity > highestSimilarity)
//                        {
//                            highestSimilarity = similarity;
//                            matchedName = emp.Name;
//                            matchedEmployeeID = emp.EmployeeID;
//                        }
//                    }

//                    if (highestSimilarity >= 0.85f)
//                    {
//                        EmpIdLbl.Text = $"Employee ID: {matchedEmployeeID}";
//                        EmployeeName.Text = $"Name: {matchedName}";


//                        bool hasTimeIn = false;
//                        bool hasTimeOut = false;
//                        DateTime? dbTimeIn = null;

//                        using (SqlConnection conn = new SqlConnection(ConnString))
//                        {
//                            conn.Open();
//                            string query = "SELECT TimeIn, TimeOut FROM Attendance WHERE EmployeeID=@EmployeeID AND AttendanceDate=@Date";
//                            using (SqlCommand cmd = new SqlCommand(query, conn))
//                            {
//                                cmd.Parameters.AddWithValue("@EmployeeID", matchedEmployeeID);
//                                cmd.Parameters.AddWithValue("@Date", DateTime.Now.Date);

//                                using (var reader = cmd.ExecuteReader())
//                                {
//                                    if (reader.Read())
//                                    {
//                                        dbTimeIn = reader.IsDBNull(0) ? (DateTime?)null : reader.GetDateTime(0);
//                                        DateTime? dbTimeOut = reader.IsDBNull(1) ? (DateTime?)null : reader.GetDateTime(1);

//                                        hasTimeIn = dbTimeIn != null;
//                                        hasTimeOut = dbTimeOut != null;
//                                    }
//                                }
//                            }
//                        }

//                        DateTime now = DateTime.Now;
//                        TimeSpan nowTOD = now.TimeOfDay;


//                        if (!hasTimeIn)
//                        {

//                            if (nowTOD > LatestAllowedTimeIn)
//                            {
//                                AttendanceStatusLbl.Text = "❌ Latest allowed time-in is 9:00 AM. Please consult Super Admin.";
//                                AttendanceStatusLbl.ForeColor = Color.Red;
//                                return;
//                            }


//                            RecordAttendance(matchedEmployeeID, "Time In");
//                        }
//                        else if (hasTimeIn && !hasTimeOut)
//                        {


//                            RecordAttendance(matchedEmployeeID, "Time Out");
//                        }
//                        else
//                        {

//                            AttendanceStatusLbl.Text = "✅ Attendance already completed for today.";
//                            AttendanceStatusLbl.ForeColor = Color.Green;
//                        }
//                    }
//                    else
//                    {
//                        EmpIdLbl.Text = "Employee ID: ---";
//                        EmployeeName.Text = "Name: Unknown";
//                        AttendanceStatusLbl.Text = "❌ Face Unmatched";
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error during face capture: " + ex.Message, "Error");
//            }
//        }


//        private float[] GenerateEmbedding(Mat faceImage)
//        {
//            try
//            {

//                Cv2.Resize(faceImage, faceImage, new OpenCvSharp.Size(112, 112));

//                var blob = new float[1 * 3 * 112 * 112];
//                int index = 0;
//                for (int y = 0; y < 112; y++)
//                {
//                    for (int x = 0; x < 112; x++)
//                    {
//                        var color = faceImage.At<Vec3b>(y, x);
//                        blob[index++] = color[2] / 255.0f; // R
//                        blob[index++] = color[1] / 255.0f; // G
//                        blob[index++] = color[0] / 255.0f; // B
//                    }
//                }

//                var inputTensor = new DenseTensor<float>(blob, new[] { 1, 3, 112, 112 });

//                string modelPath = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release\w600k_mbf.onnx";
//                using (var session = new InferenceSession(modelPath))
//                {
//                    var inputs = new List<NamedOnnxValue>
//                            {
//                                NamedOnnxValue.CreateFromTensor("input.1", inputTensor)
//                            };

//                    using (var results = session.Run(inputs))
//                    {
//                        var embedding = results.First().AsEnumerable<float>().ToArray();
//                        return embedding;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Embedding generation failed: " + ex.Message);
//                return null;
//            }
//        }

//        private float CosineSimilarity(float[] v1, float[] v2)
//        {
//            float dot = 0f, mag1 = 0f, mag2 = 0f;
//            int len = Math.Min(v1.Length, v2.Length);
//            for (int i = 0; i < len; i++)
//            {
//                dot += v1[i] * v2[i];
//                mag1 += v1[i] * v1[i];
//                mag2 += v2[i] * v2[i];
//            }
//            double denom = Math.Sqrt(mag1) * Math.Sqrt(mag2);
//            if (denom <= 1e-12) return 0f;
//            return (float)(dot / denom);
//        }

//        private List<EmployeeFaceData> LoadAllEmployeeEmbeddings()
//        {
//            var list = new List<EmployeeFaceData>();

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(ConnString))
//                {
//                    conn.Open();
//                    string query = "SELECT EmployeeID, FullName, FaceEmbedding FROM Employees WHERE FaceEmbedding IS NOT NULL";
//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    using (SqlDataReader reader = cmd.ExecuteReader())
//                    {
//                        while (reader.Read())
//                        {
//                            int id = reader.GetInt32(0);
//                            string name = reader.GetString(1);
//                            byte[] bytes = (byte[])reader["FaceEmbedding"];

//                            // Assuming float32 embeddings stored raw
//                            float[] embedding = new float[bytes.Length / 4];
//                            Buffer.BlockCopy(bytes, 0, embedding, 0, bytes.Length);

//                            list.Add(new EmployeeFaceData
//                            {
//                                EmployeeID = id,
//                                Name = name,
//                                Embedding = embedding
//                            });
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Database error: " + ex.Message);
//            }

//            return list;
//        }



//        private static readonly Dictionary<int, DateTime> LastScan = new Dictionary<int, DateTime>();

//        private void RecordAttendance(int employeeID, string action)
//        {
//            DateTime now = DateTime.Now;
//            DateTime todayDate = now.Date;
//            string attendanceStatus = "";
//            string remarks = "";
//            bool success = false;

//            // Prevent accidental double scan within 30 seconds
//            if (LastScan.ContainsKey(employeeID) && (now - LastScan[employeeID]).TotalSeconds < 30)
//            {
//                MessageBox.Show("You're already Time In.", "Duplicate Scan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }
//            LastScan[employeeID] = now;

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(ConnString))
//                {
//                    conn.Open();

//                    // Fetch existing record for today
//                    DateTime? existingTimeIn = null;
//                    DateTime? existingTimeOut = null;

//                    string checkSql = "SELECT TimeIn, TimeOut FROM Attendance WHERE EmployeeID=@EmployeeID AND AttendanceDate=@Date";
//                    using (SqlCommand chk = new SqlCommand(checkSql, conn))
//                    {
//                        chk.Parameters.AddWithValue("@EmployeeID", employeeID);
//                        chk.Parameters.AddWithValue("@Date", todayDate);

//                        using (SqlDataReader dr = chk.ExecuteReader())
//                        {
//                            if (dr.Read())
//                            {
//                                if (dr["TimeIn"] != DBNull.Value) existingTimeIn = Convert.ToDateTime(dr["TimeIn"]);
//                                if (dr["TimeOut"] != DBNull.Value) existingTimeOut = Convert.ToDateTime(dr["TimeOut"]);
//                            }
//                        }
//                    }

//                    // =======================
//                    // HANDLE TIME IN
//                    // =======================
//                    if (action == "Time In")
//                    {
//                        if (existingTimeIn != null)
//                        {
//                            MessageBox.Show("You already timed in today.", "Already Timed In", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                            return;
//                        }

//                        TimeSpan currentTime = now.TimeOfDay;

//                        if (currentTime < new TimeSpan(7, 0, 0))
//                        {
//                            MessageBox.Show("Cannot Time In before 7:00 AM.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                            return;
//                        }
//                        else if (currentTime <= new TimeSpan(8, 0, 0))
//                            attendanceStatus = "On time/working";
//                        else if (currentTime <= new TimeSpan(9, 0, 0))
//                            attendanceStatus = "Late/working";
//                        else
//                        {
//                            MessageBox.Show("Time In denied. Please consult Super Admin.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                            return;
//                        }

//                        string sql = @"INSERT INTO Attendance (EmployeeID, AttendanceDate, TimeIn, Status) 
//                               VALUES (@EmployeeID,@Date,@TimeIn,@Status)";
//                        using (SqlCommand cmd = new SqlCommand(sql, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                            cmd.Parameters.AddWithValue("@Date", todayDate);
//                            cmd.Parameters.AddWithValue("@TimeIn", now);
//                            cmd.Parameters.AddWithValue("@Status", attendanceStatus);
//                            cmd.Parameters.AddWithValue("@Remarks", remarks);

//                            success = cmd.ExecuteNonQuery() > 0;
//                        }

//                        UpdateStatusLabel(success, action, attendanceStatus);
//                        return;
//                    }

//                    // =======================
//                    // HANDLE TIME OUT
//                    // =======================
//                    if (action == "Time Out")
//                    {
//                        // Restrict Time Out only between 9:01 AM – 6:00 PM
//                        if (now.TimeOfDay < new TimeSpan(9, 1, 0) || now.TimeOfDay > new TimeSpan(18, 0, 0))
//                        {
//                            MessageBox.Show("Time Out is only allowed between 9:01 AM and 6:00 PM.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                            return;
//                        }

//                        if (existingTimeOut != null)
//                        {
//                            MessageBox.Show("You already timed out today.", "Already Timed Out", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                            return;
//                        }

//                        // Partial/absent scenario if no Time In
//                        if (existingTimeIn == null)
//                        {
//                            attendanceStatus = "Partial/absent";
//                            remarks = "No Time In recorded";
//                            string sqlPartial = @"INSERT INTO Attendance (EmployeeID, AttendanceDate, TimeOut, Status, Remarks) 
//                                          VALUES (@EmployeeID,@Date,@TimeOut,@Status,@Remarks)";
//                            using (SqlCommand cmd = new SqlCommand(sqlPartial, conn))
//                            {
//                                cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                                cmd.Parameters.AddWithValue("@Date", todayDate);
//                                cmd.Parameters.AddWithValue("@TimeOut", now);
//                                cmd.Parameters.AddWithValue("@Status", attendanceStatus);
//                                cmd.Parameters.AddWithValue("@Remarks", remarks);

//                                success = cmd.ExecuteNonQuery() > 0;
//                            }

//                            UpdateStatusLabel(success, action, attendanceStatus);
//                            return;
//                        }

//                        // Compute hours for normal Time Out
//                        DateTime realTimeIn = existingTimeIn.Value;
//                        DateTime realTimeOut = now;

//                        if ((realTimeOut - realTimeIn).TotalMinutes < 1)
//                        {
//                            MessageBox.Show("Time Out too close to Time In. Please wait a moment.", "Invalid Time Out", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                            return;
//                        }

//                        DateTime countedStart = realTimeIn.TimeOfDay > new TimeSpan(8, 0, 0)
//                            ? realTimeIn
//                            : new DateTime(todayDate.Year, todayDate.Month, todayDate.Day, 8, 0, 0);

//                        DateTime countedEnd = realTimeOut;
//                        double totalHours = (countedEnd - countedStart).TotalHours;

//                        // Lunch deduction (12:00 PM - 1:00 PM)
//                        if (countedStart.TimeOfDay < new TimeSpan(12, 0, 0) && countedEnd.TimeOfDay > new TimeSpan(13, 0, 0))
//                            totalHours -= 1;

//                        // Determine final status based on worked hours
//                        if (totalHours >= 7)
//                            attendanceStatus = "Full Day";
//                        else if (totalHours >= 4)
//                            attendanceStatus = "Half Day";
//                        else
//                            attendanceStatus = "Undertime";

//                        remarks = "Time Out recorded";

//                        string updateSql = @"UPDATE Attendance 
//                                     SET TimeOut=@TimeOut, Status=@Status, TotalHoursWorked=@HoursWorked, Remarks=@Remarks
//                                     WHERE EmployeeID=@EmployeeID AND AttendanceDate=@Date";
//                        using (SqlCommand cmd = new SqlCommand(updateSql, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@TimeOut", realTimeOut);
//                            cmd.Parameters.AddWithValue("@Status", attendanceStatus);
//                            cmd.Parameters.AddWithValue("@HoursWorked", Math.Round(totalHours, 2));
//                            cmd.Parameters.AddWithValue("@Remarks", remarks);
//                            cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
//                            cmd.Parameters.AddWithValue("@Date", todayDate);

//                            success = cmd.ExecuteNonQuery() > 0;
//                        }

//                        UpdateStatusLabel(success, action, attendanceStatus);
//                        return;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                UpdateStatusLabel(false, action, "");
//                MessageBox.Show("Error recording attendance: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }
//        private DateTime? PromptForManualTimeIn()
//        {
//            using (Form prompt = new Form())
//            {
//                prompt.Width = 350;
//                prompt.Height = 180;
//                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
//                prompt.Text = "Manual Time In";
//                prompt.StartPosition = FormStartPosition.CenterParent;

//                Label textLabel = new Label() { Left = 10, Top = 20, Text = "Enter Time In (HH:mm) for today:" };
//                TextBox inputBox = new TextBox() { Left = 10, Top = 50, Width = 300 };
//                inputBox.Text = DateTime.Now.ToString("HH:mm");

//                Button confirmation = new Button() { Text = "OK", Left = 160, Width = 70, Top = 90, DialogResult = DialogResult.OK };
//                Button cancel = new Button() { Text = "Cancel", Left = 240, Width = 70, Top = 90, DialogResult = DialogResult.Cancel };

//                prompt.Controls.Add(textLabel);
//                prompt.Controls.Add(inputBox);
//                prompt.Controls.Add(confirmation);
//                prompt.Controls.Add(cancel);
//                prompt.AcceptButton = confirmation;
//                prompt.CancelButton = cancel;

//                if (prompt.ShowDialog() == DialogResult.OK)
//                {
//                    if (TimeSpan.TryParse(inputBox.Text, out TimeSpan t))
//                    {
//                        DateTime today = DateTime.Now.Date + t;
//                        return today;
//                    }
//                    else
//                    {
//                        MessageBox.Show("Invalid time format. Please use HH:mm.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                        return null;
//                    }
//                }
//                else
//                {
//                    return null;
//                }
//            }
//        }
//        private void UpdateStatusLabel(bool success, string action, string attendanceStatus)
//        {
//            if (success)
//            {
//                AttendanceStatusLbl.ForeColor = Color.Green;
//                AttendanceStatusLbl.Text = $"{action} recorded successfully! Status: {attendanceStatus}";
//            }
//            else
//            {
//                AttendanceStatusLbl.ForeColor = Color.Red;
//                AttendanceStatusLbl.Text = $"{action} failed. Please try again.";
//            }
//        }
//    }
//}




//working before the status and remarks integration is done

//using AForge.Video.DirectShow;
//using OpenCvSharp;
//using OpenCvSharp.Dnn;
//using OpenCvSharp.Extensions;
//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using Microsoft.ML.OnnxRuntime;
//using Microsoft.ML.OnnxRuntime.Tensors;
//using System.Data.SqlClient;

//using OcvSize = OpenCvSharp.Size;

//namespace Siticone_hrms
//{
//    public partial class Facerecognitionkioskmode : Form
//    {
//        // ====== REAL CLOCK ======
//        public DateTime CurrentTime { get; private set; }

//        // ====== Camera / DNN ======
//        private VideoCapture capture;
//        private PictureBox previewBox;
//        private volatile bool isCameraRunning = false;
//        private Task cameraTask;
//        private CancellationTokenSource cameraCts;
//        private Net faceNet;

//        // Face detection smoothing
//        private Rect smoothedFace = new Rect();
//        private bool hasFace = false;

//        // Power save thresholds
//        private readonly int dimThresholdSeconds = 15;
//        private readonly int sleepThresholdSeconds = 30;
//        private readonly int normalDetectionInterval = 5;
//        private readonly int dimDetectionInterval = 30;

//        private DateTime lastFaceTime;
//        private bool isDimMode = false;
//        private bool isSleepMode = false;
//        private bool isWakingUp = false;
//        private int detectionInterval;

//        private double wakeBrightness = 0.3;
//        private int wakeFaceCounter = 0;
//        private DateTime sleepStartTime;

//        // Attendance helpers
//        private Dictionary<int, string> LastAttendanceAction = new Dictionary<int, string>();

//        // Shift settings (updated to match clarified rules)
//        private readonly TimeSpan ShiftStart = new TimeSpan(8, 0, 0);
//        private readonly TimeSpan ShiftEnd = new TimeSpan(17, 0, 0);
//        private readonly TimeSpan EarliestTimeIn = new TimeSpan(7, 0, 0); // changed to 7:00 AM
//        private readonly TimeSpan LatestAllowedTimeIn = new TimeSpan(9, 0, 0); // changed to 9:00 AM
//        private readonly TimeSpan FullDayTimeoutWindowStart = new TimeSpan(15, 0, 0); // 3:00 PM (admin review)
//        private readonly TimeSpan FullDayTimeoutWindowEnd = new TimeSpan(16, 59, 59); // 4:59:59 PM
//        private readonly TimeSpan HalfDayTimeoutWindowStart = new TimeSpan(12, 0, 0); // 12:00 NN
//        private readonly TimeSpan HalfDayTimeoutWindowEnd = new TimeSpan(12, 30, 0); // 12:30 PM
//        private readonly TimeSpan GracePeriod = new TimeSpan(0, 10, 0);
//        // Attendance windows

//        private readonly TimeSpan OnTimeEnd = new TimeSpan(8, 10, 0);  // 8:10 AM
//        private readonly TimeSpan LateStart = new TimeSpan(8, 11, 0);  // 8:11 AM
//        private readonly TimeSpan LateEnd = new TimeSpan(9, 0, 0);  // 9:00 AM


//        private const string ConnString =
//            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;Integrated Security=True;Connect Timeout=30";


//        private readonly decimal PenaltyPerMinute = 1.00m;
//        private readonly decimal MissingLogPenalty = 50.00m;

//        public Facerecognitionkioskmode()
//        {
//            InitializeComponent();
//            this.Disposed += Facerecognitionkioskmode_Disposed;

//        }
//        public enum AttendanceAction
//        {
//            TimeIn,        // Employee should Time In
//            TimeOut,       // Employee should Time Out
//            AdminReview,   // Requires admin approval for late or exceptions
//            Block          // Already completed / scanning blocked
//        }

//        public enum AttendanceState
//        {
//            None = 0,

//            // --- Logging states ---
//            NoLog = 1,           // No Time lly timed inIn / No Time Out
//            TimedIn = 2,         // Successfu
//            TimedOut = 3,        // Successfully timed out

//            // --- Attendance results ---
//            Completed = 4,       // Full day completed
//            HalfDay = 5,
//            Undertime = 6,

//            // --- Exception states ---
//            MissingTimeIn = 7,   // Time Out without Time In
//            AdminReview = 8,     // 9:01–10:00 AM window
//            Blocked = 9          // Past allowed arrival
//        }

//        private AttendanceAction DecideAttendanceAction(AttendanceState state, TimeSpan now)
//        {
//            // ⏱ Normalize seconds
//            now = new TimeSpan(now.Hours, now.Minutes, 0);

//            TimeSpan latestTimeIn = new TimeSpan(9, 0, 0);   // 9:00 AM
//            TimeSpan adminCutoff = new TimeSpan(10, 0, 0);   // 10:00 AM

//            switch (state)
//            {
//                case AttendanceState.NoLog:

//                    // ✅ Allowed Time In (On-time & Late)
//                    if (now <= latestTimeIn)
//                        return AttendanceAction.TimeIn;

//                    // ⚠️ Admin Approval Window (9:01–10:00)
//                    if (now > latestTimeIn && now <= adminCutoff)
//                        return AttendanceAction.AdminReview;

//                    // ⛔ 10:01 AM onward → Time Out (Admin Approval)
//                    return AttendanceAction.TimeOut;

//                case AttendanceState.TimedIn:
//                    return AttendanceAction.TimeOut;

//                case AttendanceState.Completed:
//                    return AttendanceAction.Block;

//                default:
//                    return AttendanceAction.Block;
//            }
//        }

//        public class EmployeeFaceData
//        {
//            public int EmployeeID { get; set; }
//            public string Name { get; set; }
//            public float[] Embedding { get; set; }
//        }
//        public void SetCurrentTime()
//        {
//            CurrentTime = DateTime.Now;

//        }
//        public void DisplaySystemTime()
//        {
//            Currenttime.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy | hh:mm:ss tt");
//        }
//        private void Facerecognitionkioskmode_Load(object sender, EventArgs e)
//        {

//            try
//            {
//                string modelDir = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release";
//                string modelFile = Path.Combine(modelDir, "res10_300x300_ssd_iter_140000_fp16.caffemodel");
//                string configFile = Path.Combine(modelDir, "deploy.prototxt");

//                if (!File.Exists(modelFile) || !File.Exists(configFile))
//                {
//                    MessageBox.Show(
//                        $"❌ DNN model or config file not found!\n\nExpected:\n{modelFile}\n{configFile}",
//                        "Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                faceNet = CvDnn.ReadNetFromCaffe(configFile, modelFile);


//                SetCurrentTime();
//                InitializeRealtimeClock();

//                lastFaceTime = DateTime.Now;
//                sleepStartTime = DateTime.Now;

//                InitializeCameraPreview();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error initializing DNN: " + ex.Message);
//            }
//        }


//        public void InitializeCameraPreview()
//        {
//            if (previewBox == null)
//            {
//                previewBox = new PictureBox
//                {
//                    Dock = DockStyle.Fill,
//                    BackColor = Color.Black,
//                    SizeMode = PictureBoxSizeMode.Zoom
//                };
//                Campanel.Controls.Add(previewBox);
//                Campanel.Controls.SetChildIndex(previewBox, 0);
//            }

//            int cameraIndex = GetCameraIndexByName("eMeet");
//            if (cameraIndex == -1)
//            {
//                MessageBox.Show("eMeet webcam not found. Please connect it first.");
//                return;
//            }

//            StartCamera(cameraIndex);
//        }

//        private int GetCameraIndexByName(string keyword)
//        {
//            var videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
//            for (int i = 0; i < videoDevices.Count; i++)
//            {
//                if (videoDevices[i].Name.ToLower().Contains(keyword.ToLower()))
//                    return i;
//            }
//            return -1;
//        }

//        private void StartCamera(int selectedCameraIndex)
//        {
//            try
//            {
//                StopCamera();

//                capture = new VideoCapture(selectedCameraIndex);
//                if (!capture.IsOpened())
//                {
//                    MessageBox.Show("Unable to open camera. Make sure your eMeet webcam is connected!");
//                    return;
//                }

//                capture.Set(VideoCaptureProperties.FrameWidth, 1280);
//                capture.Set(VideoCaptureProperties.FrameHeight, 720);
//                capture.Set(VideoCaptureProperties.Fps, 30);

//                detectionInterval = normalDetectionInterval;
//                smoothedFace = new Rect();
//                hasFace = false;
//                isDimMode = false;
//                isSleepMode = false;
//                isWakingUp = false;
//                lastFaceTime = DateTime.Now;
//                wakeBrightness = 1.0;
//                wakeFaceCounter = 0;

//                isCameraRunning = true;
//                cameraCts = new CancellationTokenSource();
//                var token = cameraCts.Token;

//                cameraTask = Task.Run(() => CameraLoop(token), token);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error starting camera: " + ex.Message);
//            }
//        }

//        private void CameraLoop(CancellationToken token)
//        {
//            Mat frame = new Mat();
//            int frameCount = 0;

//            try
//            {
//                while (!token.IsCancellationRequested && isCameraRunning)
//                {
//                    if (!capture.Read(frame) || frame.Empty())
//                    {
//                        Thread.Sleep(5);
//                        continue;
//                    }

//                    Cv2.Flip(frame, frame, FlipMode.Y);

//                    TimeSpan idleTime = DateTime.Now - lastFaceTime;

//                    // ======= Dim / Sleep Logic =======
//                    if (!isDimMode && idleTime.TotalSeconds > dimThresholdSeconds && idleTime.TotalSeconds <= sleepThresholdSeconds)
//                    {
//                        isDimMode = true;
//                        isSleepMode = false;
//                        detectionInterval = dimDetectionInterval;
//                    }
//                    else if (isDimMode && idleTime.TotalSeconds <= dimThresholdSeconds)
//                    {
//                        isDimMode = false;
//                        detectionInterval = normalDetectionInterval;
//                    }
//                    else if (!isSleepMode && idleTime.TotalSeconds > sleepThresholdSeconds)
//                    {
//                        isSleepMode = true;
//                        isDimMode = false;
//                        detectionInterval = int.MaxValue; // skip detection while deep sleep
//                        sleepStartTime = DateTime.Now;
//                    }

//                    // ======= Face Detection in Sleep/Dim Mode =======
//                    var faces = DetectFacesSafely(frame);
//                    if (faces.Length > 0)
//                    {
//                        // Face detected → instantly wake up
//                        isSleepMode = false;
//                        isDimMode = false;
//                        detectionInterval = normalDetectionInterval;
//                        lastFaceTime = DateTime.Now;
//                        wakeBrightness = 1.0;
//                    }

//                    // ======= Apply Visual Effects =======
//                    Mat displayFrame = frame.Clone();

//                    if (isSleepMode)
//                    {
//                        displayFrame *= 0.3;
//                        PutCenteredText(displayFrame, "SLEEP MODE");
//                    }
//                    else if (isDimMode)
//                    {
//                        displayFrame *= 0.5;
//                    }

//                    if (isWakingUp)
//                    {
//                        wakeBrightness += 0.05;
//                        if (wakeBrightness >= 1.0)
//                        {
//                            wakeBrightness = 1.0;
//                            isWakingUp = false;
//                        }
//                        displayFrame *= wakeBrightness;
//                    }

//                    // ======= Face Smoothing =======
//                    if (faces.Length > 0)
//                    {
//                        var largestFace = faces.OrderByDescending(f => f.Width * f.Height).First();

//                        if (hasFace)
//                        {
//                            largestFace.X = (largestFace.X + smoothedFace.X) / 2;
//                            largestFace.Y = (largestFace.Y + smoothedFace.Y) / 2;
//                            largestFace.Width = (largestFace.Width + smoothedFace.Width) / 2;
//                            largestFace.Height = (largestFace.Height + smoothedFace.Height) / 2;
//                        }

//                        smoothedFace = largestFace;
//                        hasFace = true;
//                        lastFaceTime = DateTime.Now;
//                    }
//                    else
//                    {
//                        hasFace = false;
//                    }

//                    // Draw face rectangle if detected
//                    if (hasFace)
//                        Cv2.Rectangle(displayFrame, smoothedFace, Scalar.LimeGreen, 3);

//                    // ======= Show Frame =======
//                    DisplayFrameForPreview(displayFrame);

//                    displayFrame.Dispose();
//                    frameCount++;
//                    Thread.Sleep(1);
//                }
//            }
//            catch (Exception ex)
//            {
//                BeginInvoke((Action)(() => MessageBox.Show("Camera loop error: " + ex.Message)));
//            }
//            finally
//            {
//                frame?.Dispose();
//            }
//        }


//        private Rect[] DetectFacesSafely(Mat sourceFrame)
//        {
//            using (Mat frameClone = sourceFrame.Clone())
//            {
//                try
//                {
//                    using (Mat blob = CvDnn.BlobFromImage(frameClone, 1.0, new OcvSize(300, 300),
//                        new Scalar(104, 177, 123), false, false))
//                    {
//                        lock (faceNet)
//                        {
//                            faceNet.SetInput(blob);
//                            using (Mat detections = faceNet.Forward())
//                            {
//                                var faces = new List<Rect>();
//                                for (int i = 0; i < detections.Size(2); i++)
//                                {
//                                    float confidence = detections.At<float>(0, 0, i, 2);
//                                    if (confidence > 0.5f)
//                                    {
//                                        int x1 = (int)(detections.At<float>(0, 0, i, 3) * frameClone.Width);
//                                        int y1 = (int)(detections.At<float>(0, 0, i, 4) * frameClone.Height);
//                                        int x2 = (int)(detections.At<float>(0, 0, i, 5) * frameClone.Width);
//                                        int y2 = (int)(detections.At<float>(0, 0, i, 6) * frameClone.Height);
//                                        faces.Add(new Rect(x1, y1, x2 - x1, y2 - y1));
//                                    }
//                                }
//                                return faces.ToArray();
//                            }
//                        }
//                    }
//                }
//                catch
//                {
//                    return Array.Empty<Rect>();
//                }
//            }
//        }

//        private void DisplayFrameForPreview(Mat frame)
//        {
//            try
//            {
//                int targetW = Math.Max(160, previewBox.Width);
//                int targetH = Math.Max(120, previewBox.Height);

//                using (var resized = new Mat())
//                {
//                    Cv2.Resize(frame, resized, new OcvSize(targetW, targetH));
//                    Bitmap bmp = BitmapConverter.ToBitmap(resized);

//                    if (previewBox.IsHandleCreated)
//                    {
//                        previewBox.BeginInvoke((Action)(() =>
//                        {
//                            previewBox.Image?.Dispose();
//                            previewBox.Image = bmp;
//                        }));
//                    }
//                    else
//                    {
//                        bmp.Dispose();
//                    }
//                }
//            }
//            catch { }
//        }

//        private void PutCenteredText(Mat mat, string text)
//        {
//            Cv2.PutText(mat, text,
//                new OpenCvSharp.Point(mat.Width / 4, mat.Height / 2),
//                HersheyFonts.HersheySimplex, 1.2, Scalar.Red, 3);
//        }

//        private void Facerecognitionkioskmode_Disposed(object sender, EventArgs e)
//        {
//            StopCamera();
//            faceNet?.Dispose();
//        }

//        public void StopCamera()
//        {
//            try
//            {
//                isCameraRunning = false;
//                cameraCts?.Cancel();
//                cameraTask?.Wait(200);

//                capture?.Release();
//                capture?.Dispose();
//                capture = null;

//                if (previewBox?.Image != null)
//                {
//                    previewBox.Image.Dispose();
//                    previewBox.Image = null;
//                }
//            }
//            catch { }
//        }


//        private void InitializeRealtimeClock()
//        {
//            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 1000 };
//            timer.Tick += (s, e) => DisplaySystemTime();
//            timer.Start();
//        }

//        private void AdminAccess_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            using (AdminLoginForm loginForm = new AdminLoginForm())
//            {
//                loginForm.ShowDialog(); // Opens the login form as modal
//            }

//            // After login form closes, check the static properties
//            if (AdminLoginForm.IsAuthenticated &&
//                (AdminLoginForm.LoggedInRole == "SuperAdmin" || AdminLoginForm.LoggedInRole == "Admin"))
//            {
//                // Open HRMS Form1 without closing Facerecognitionkioskmode
//                Form1 hrms = new Form1();
//                hrms.Show();
//            }
//            else
//            {
//                MessageBox.Show(
//                    "Super Admin verification failed. Access denied.",
//                    "Unauthorized Access",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Warning
//                );
//            }
//        }





//        private void Campanel_Paint(object sender, PaintEventArgs e) { }
//        private void Currenttimelabel_Click(object sender, EventArgs e) { }


//        private async void CapturefaceBtn_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                if (capture == null || !capture.IsOpened())
//                {
//                    MessageBox.Show("Camera not initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                using (Mat frame = new Mat())
//                {
//                    if (!capture.Read(frame) || frame.Empty())
//                    {
//                        MessageBox.Show("No camera frame detected.", "Camera Error");
//                        return;
//                    }

//                    Cv2.Flip(frame, frame, FlipMode.Y);

//                    var registeredFaces = LoadAllEmployeeEmbeddings();
//                    if (registeredFaces.Count == 0)
//                    {
//                        MessageBox.Show("No registered face embeddings found.", "Error");
//                        return;
//                    }

//                    float[] liveEmbedding = GenerateEmbedding(frame);
//                    if (liveEmbedding == null) return;

//                    float highestSimilarity = 0f;
//                    int matchedEmployeeID = 0;
//                    string matchedName = null;

//                    foreach (var emp in registeredFaces)
//                    {
//                        float sim = CosineSimilarity(emp.Embedding, liveEmbedding);
//                        if (sim > highestSimilarity)
//                        {
//                            highestSimilarity = sim;
//                            matchedEmployeeID = emp.EmployeeID;
//                            matchedName = emp.Name;
//                        }
//                    }

//                    if (highestSimilarity < 0.85f)
//                    {
//                        AttendanceStatusLbl.Text = "❌ Face Unmatched";
//                        AttendanceStatusLbl.ForeColor = Color.Red;
//                        return;
//                    }

//                    EmpIdLbl.Text = $"Employee ID: {matchedEmployeeID}";
//                    EmployeeName.Text = $"Name: {matchedName}";

//                    bool hasTimeIn = false;
//                    bool hasTimeOut = false;

//                    using (SqlConnection conn = new SqlConnection(ConnString))
//                    {
//                        conn.Open();
//                        string q = @"SELECT TimeIn, TimeOut FROM Attendance
//                             WHERE EmployeeID=@id AND AttendanceDate=@d";

//                        using (SqlCommand cmd = new SqlCommand(q, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@id", matchedEmployeeID);
//                            cmd.Parameters.AddWithValue("@d", DateTime.Today);

//                            using (var r = cmd.ExecuteReader())
//                            {
//                                if (r.Read())
//                                {
//                                    hasTimeIn = !r.IsDBNull(0);
//                                    hasTimeOut = !r.IsDBNull(1);
//                                }
//                            }
//                        }
//                    }

//                    // ==========================
//                    // ATTENDANCE STATE (FACT)
//                    // ==========================
//                    AttendanceState state =
//                        !hasTimeIn && !hasTimeOut ? AttendanceState.NoLog :
//                        hasTimeIn && !hasTimeOut ? AttendanceState.TimedIn :
//                        AttendanceState.Completed;

//                    TimeSpan now = DateTime.Now.TimeOfDay;
//                    // ==========================
//                    // DECIDE ATTENDANCE ACTION
//                    // ==========================
//                    AttendanceAction action = DecideAttendanceAction(state, now);

//                    switch (action)
//                    {
//                        case AttendanceAction.TimeIn:
//                            RecordAttendance(matchedEmployeeID, "Time In");
//                            AttendanceStatusLbl.Text = "✅ Time In recorded.";
//                            AttendanceStatusLbl.ForeColor = Color.Green;
//                            break;

//                        case AttendanceAction.TimeOut:
//                            RecordAttendance(matchedEmployeeID, "Time Out");
//                            AttendanceStatusLbl.Text = "✅ Time Out recorded.";
//                            AttendanceStatusLbl.ForeColor = Color.Green;
//                            break;

//                        case AttendanceAction.AdminReview:
//                            AttendanceStatusLbl.Text =
//                                "❌ Latest allowed Time In is 9:00 AM.\n" +
//                                "Please consult the Super Admin for manual encoding.";
//                            AttendanceStatusLbl.ForeColor = Color.Orange;
//                            return; // ⛔ STOP — no DB write

//                        case AttendanceAction.Block:
//                            AttendanceStatusLbl.Text = "⚠ Attendance already completed.";
//                            AttendanceStatusLbl.ForeColor = Color.RoyalBlue;
//                            return;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error: " + ex.Message);
//            }
//        }
//        private float[] GenerateEmbedding(Mat faceImage)
//        {
//            try
//            {

//                Cv2.Resize(faceImage, faceImage, new OpenCvSharp.Size(112, 112));

//                var blob = new float[1 * 3 * 112 * 112];
//                int index = 0;
//                for (int y = 0; y < 112; y++)
//                {
//                    for (int x = 0; x < 112; x++)
//                    {
//                        var color = faceImage.At<Vec3b>(y, x);
//                        blob[index++] = color[2] / 255.0f; // R
//                        blob[index++] = color[1] / 255.0f; // G
//                        blob[index++] = color[0] / 255.0f; // B
//                    }
//                }

//                var inputTensor = new DenseTensor<float>(blob, new[] { 1, 3, 112, 112 });

//                string modelPath = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release\w600k_mbf.onnx";
//                using (var session = new InferenceSession(modelPath))
//                {
//                    var inputs = new List<NamedOnnxValue>
//                            {
//                                NamedOnnxValue.CreateFromTensor("input.1", inputTensor)
//                            };

//                    using (var results = session.Run(inputs))
//                    {
//                        var embedding = results.First().AsEnumerable<float>().ToArray();
//                        return embedding;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Embedding generation failed: " + ex.Message);
//                return null;
//            }
//        }

//        private float CosineSimilarity(float[] v1, float[] v2)
//        {
//            float dot = 0f, mag1 = 0f, mag2 = 0f;
//            int len = Math.Min(v1.Length, v2.Length);
//            for (int i = 0; i < len; i++)
//            {
//                dot += v1[i] * v2[i];
//                mag1 += v1[i] * v1[i];
//                mag2 += v2[i] * v2[i];
//            }
//            double denom = Math.Sqrt(mag1) * Math.Sqrt(mag2);
//            if (denom <= 1e-12) return 0f;
//            return (float)(dot / denom);
//        }

//        private List<EmployeeFaceData> LoadAllEmployeeEmbeddings()
//        {
//            var list = new List<EmployeeFaceData>();

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(ConnString))
//                {
//                    conn.Open();
//                    string query = "SELECT EmployeeID, FullName, FaceEmbedding FROM Employees WHERE FaceEmbedding IS NOT NULL";
//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    using (SqlDataReader reader = cmd.ExecuteReader())
//                    {
//                        while (reader.Read())
//                        {
//                            int id = reader.GetInt32(0);
//                            string name = reader.GetString(1);
//                            byte[] bytes = (byte[])reader["FaceEmbedding"];

//                            // Assuming float32 embeddings stored raw
//                            float[] embedding = new float[bytes.Length / 4];
//                            Buffer.BlockCopy(bytes, 0, embedding, 0, bytes.Length);

//                            list.Add(new EmployeeFaceData
//                            {
//                                EmployeeID = id,
//                                Name = name,
//                                Embedding = embedding
//                            });
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Database error: " + ex.Message);
//            }

//            return list;
//        }



//        private static readonly Dictionary<int, DateTime> LastScan = new Dictionary<int, DateTime>();

//        private void RecordAttendance(int employeeID, string action)
//        {
//            DateTime now = DateTime.Now;
//            DateTime today = now.Date;

//            if (LastScan.ContainsKey(employeeID) &&
//                (now - LastScan[employeeID]).TotalSeconds < 30)
//            {
//                MessageBox.Show("Duplicate scan detected.");
//                return;
//            }
//            LastScan[employeeID] = now;

//            using (SqlConnection conn = new SqlConnection(ConnString))
//            {
//                conn.Open();

//                DateTime? timeIn = null;
//                DateTime? timeOut = null;

//                string check = @"SELECT TimeIn, TimeOut FROM Attendance
//                         WHERE EmployeeID=@id AND AttendanceDate=@d";

//                using (SqlCommand c = new SqlCommand(check, conn))
//                {
//                    c.Parameters.AddWithValue("@id", employeeID);
//                    c.Parameters.AddWithValue("@d", today);

//                    using (var r = c.ExecuteReader())
//                    {
//                        if (r.Read())
//                        {
//                            if (!r.IsDBNull(0)) timeIn = r.GetDateTime(0);
//                            if (!r.IsDBNull(1)) timeOut = r.GetDateTime(1);
//                        }
//                    }
//                }

//                // ======================
//                // TIME IN
//                // ======================
//                if (action == "Time In")
//                {
//                    if (timeIn != null)
//                    {
//                        MessageBox.Show("Already timed in.");
//                        return;
//                    }

//                    string status =
//                        now.TimeOfDay <= new TimeSpan(8, 0, 0) ? "On Time" : "Late";

//                    string insert = @"INSERT INTO Attendance
//                (EmployeeID, AttendanceDate, TimeIn, Status)
//                VALUES (@id, @d, @t, @s)";

//                    using (SqlCommand cmd = new SqlCommand(insert, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@id", employeeID);
//                        cmd.Parameters.AddWithValue("@d", today);
//                        cmd.Parameters.AddWithValue("@t", now);
//                        cmd.Parameters.AddWithValue("@s", status);
//                        cmd.ExecuteNonQuery();
//                    }

//                    UpdateStatusLabel(true, "Time In", status);
//                    return;
//                }

//                // ======================
//                // TIME OUT
//                // ======================
//                if (action == "Time Out")
//                {
//                    if (timeOut != null)
//                    {
//                        MessageBox.Show("Already timed out.");
//                        return;
//                    }

//                    // Missing Time In → Admin Review
//                    if (timeIn == null)
//                    {
//                        string insert = @"INSERT INTO Attendance
//                    (EmployeeID, AttendanceDate, TimeOut, Status, Remarks)
//                    VALUES (@id, @d, @t, 'No Time In', 'Admin Review Required')";

//                        using (SqlCommand cmd = new SqlCommand(insert, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@id", employeeID);
//                            cmd.Parameters.AddWithValue("@d", today);
//                            cmd.Parameters.AddWithValue("@t", now);
//                            cmd.ExecuteNonQuery();
//                        }

//                        UpdateStatusLabel(true, "Time Out", "No Time In");
//                        return;
//                    }

//                    // Normal computation
//                    DateTime start = timeIn.Value < today.AddHours(8)
//                        ? today.AddHours(8)
//                        : timeIn.Value;

//                    double hours = (now - start).TotalHours;

//                    if (start.TimeOfDay < new TimeSpan(12, 0, 0) &&
//                        now.TimeOfDay > new TimeSpan(13, 0, 0))
//                        hours -= 1;

//                    string finalStatus =
//                        hours >= 7 ? "Full Day" :
//                        hours >= 4 ? "Half Day" : "Undertime";

//                    string update = @"UPDATE Attendance
//                SET TimeOut=@o, Status=@s, TotalHoursWorked=@h, Remarks='Completed'
//                WHERE EmployeeID=@id AND AttendanceDate=@d";

//                    using (SqlCommand cmd = new SqlCommand(update, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@o", now);
//                        cmd.Parameters.AddWithValue("@s", finalStatus);
//                        cmd.Parameters.AddWithValue("@h", Math.Round(hours, 2));
//                        cmd.Parameters.AddWithValue("@id", employeeID);
//                        cmd.Parameters.AddWithValue("@d", today);
//                        cmd.ExecuteNonQuery();
//                    }

//                    UpdateStatusLabel(true, "Time Out", finalStatus);
//                }
//            }
//        }




//        private DateTime? PromptForManualTimeIn()
//        {
//            using (Form prompt = new Form())
//            {
//                prompt.Width = 350;
//                prompt.Height = 180;
//                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
//                prompt.Text = "Manual Time In";
//                prompt.StartPosition = FormStartPosition.CenterParent;

//                Label textLabel = new Label() { Left = 10, Top = 20, Text = "Enter Time In (HH:mm) for today:" };
//                TextBox inputBox = new TextBox() { Left = 10, Top = 50, Width = 300 };
//                inputBox.Text = DateTime.Now.ToString("HH:mm");

//                Button confirmation = new Button() { Text = "OK", Left = 160, Width = 70, Top = 90, DialogResult = DialogResult.OK };
//                Button cancel = new Button() { Text = "Cancel", Left = 240, Width = 70, Top = 90, DialogResult = DialogResult.Cancel };

//                prompt.Controls.Add(textLabel);
//                prompt.Controls.Add(inputBox);
//                prompt.Controls.Add(confirmation);
//                prompt.Controls.Add(cancel);
//                prompt.AcceptButton = confirmation;
//                prompt.CancelButton = cancel;

//                if (prompt.ShowDialog() == DialogResult.OK)
//                {
//                    if (TimeSpan.TryParse(inputBox.Text, out TimeSpan t))
//                    {
//                        DateTime today = DateTime.Now.Date + t;
//                        return today;
//                    }
//                    else
//                    {
//                        MessageBox.Show("Invalid time format. Please use HH:mm.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                        return null;
//                    }
//                }
//                else
//                {
//                    return null;
//                }
//            }
//        }
//        private void UpdateStatusLabel(bool success, string action, string attendanceStatus)
//        {
//            if (success)
//            {
//                AttendanceStatusLbl.ForeColor = Color.Green;
//                AttendanceStatusLbl.Text = $"{action} recorded successfully! Status: {attendanceStatus}";
//            }
//            else
//            {
//                AttendanceStatusLbl.ForeColor = Color.Red;
//                AttendanceStatusLbl.Text = $"{action} failed. Please try again.";
//            }
//        }
//    }
//}




//ito un ggumagana lahat message lang na welcome 

//using AForge.Video.DirectShow;
//using OpenCvSharp;
//using OpenCvSharp.Dnn;
//using OpenCvSharp.Extensions;
//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using Microsoft.ML.OnnxRuntime;
//using Microsoft.ML.OnnxRuntime.Tensors;
//using System.Data.SqlClient;

//using OcvSize = OpenCvSharp.Size;

//namespace Siticone_hrms
//{
//    public partial class Facerecognitionkioskmode : Form
//    {
//        // ====== REAL CLOCK ======
//        public DateTime CurrentTime { get; private set; }

//        // ====== Camera / DNN ======
//        private VideoCapture capture;
//        private PictureBox previewBox;
//        private volatile bool isCameraRunning = false;
//        private Task cameraTask;
//        private CancellationTokenSource cameraCts;
//        private Net faceNet;

//        // Face detection smoothing
//        private Rect smoothedFace = new Rect();
//        private bool hasFace = false;

//        // Power save thresholds
//        private readonly int dimThresholdSeconds = 15;
//        private readonly int sleepThresholdSeconds = 30;
//        private readonly int normalDetectionInterval = 5;
//        private readonly int dimDetectionInterval = 30;

//        private DateTime lastFaceTime;
//        private bool isDimMode = false;
//        private bool isSleepMode = false;
//        private bool isWakingUp = false;
//        private int detectionInterval;

//        private double wakeBrightness = 0.3;
//        private int wakeFaceCounter = 0;
//        private DateTime sleepStartTime;

//        // Attendance helpers
//        private Dictionary<int, string> LastAttendanceAction = new Dictionary<int, string>();

//        // Shift settings (updated to match clarified rules)
//        private readonly TimeSpan ShiftStart = new TimeSpan(8, 0, 0);
//        private readonly TimeSpan ShiftEnd = new TimeSpan(17, 0, 0);
//        private readonly TimeSpan EarliestTimeIn = new TimeSpan(7, 0, 0); // changed to 7:00 AM
//        private readonly TimeSpan LatestAllowedTimeIn = new TimeSpan(9, 0, 0); // changed to 9:00 AM
//        private readonly TimeSpan FullDayTimeoutWindowStart = new TimeSpan(15, 0, 0); // 3:00 PM (admin review)
//        private readonly TimeSpan FullDayTimeoutWindowEnd = new TimeSpan(16, 59, 59); // 4:59:59 PM
//        private readonly TimeSpan HalfDayTimeoutWindowStart = new TimeSpan(12, 0, 0); // 12:00 NN
//        private readonly TimeSpan HalfDayTimeoutWindowEnd = new TimeSpan(12, 30, 0); // 12:30 PM
//        private readonly TimeSpan GracePeriod = new TimeSpan(0, 10, 0);
//        // Attendance windows

//        private readonly TimeSpan OnTimeEnd = new TimeSpan(8, 10, 0);  // 8:10 AM
//        private readonly TimeSpan LateStart = new TimeSpan(8, 11, 0);  // 8:11 AM
//        private readonly TimeSpan LateEnd = new TimeSpan(9, 0, 0);  // 9:00 AM


//        private const string ConnString =
//            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;Integrated Security=True;Connect Timeout=30";


//        private readonly decimal PenaltyPerMinute = 1.00m;
//        private readonly decimal MissingLogPenalty = 50.00m;

//        public Facerecognitionkioskmode()
//        {
//            InitializeComponent();
//            this.Disposed += Facerecognitionkioskmode_Disposed;

//        }
//        public enum AttendanceAction
//        {
//            TimeIn,        // Employee should Time In
//            TimeOut,       // Employee should Time Out
//            AdminReview,   // Requires admin approval for late or exceptions
//            Block          // Already completed / scanning blocked
//        }

//        public enum AttendanceState
//        {
//            None = 0,

//            // --- Logging states ---
//            NoLog = 1,           // No Time lly timed inIn / No Time Out
//            TimedIn = 2,         // Successfu
//            TimedOut = 3,        // Successfully timed out

//            // --- Attendance results ---
//            Completed = 4,       // Full day completed
//            HalfDay = 5,
//            Undertime = 6,

//            // --- Exception states ---
//            MissingTimeIn = 7,   // Time Out without Time In
//            AdminReview = 8,     // 9:01–10:00 AM window
//            Blocked = 9          // Past allowed arrival
//        }

//        private AttendanceAction DecideAttendanceAction(AttendanceState state, TimeSpan now)
//        {
//            // ⏱ Normalize seconds
//            now = new TimeSpan(now.Hours, now.Minutes, 0);

//            TimeSpan latestTimeIn = new TimeSpan(9, 0, 0);   // 9:00 AM
//            TimeSpan adminCutoff = new TimeSpan(10, 0, 0);   // 10:00 AM

//            switch (state)
//            {
//                case AttendanceState.NoLog:

//                    // ✅ Allowed Time In (On-time & Late)
//                    if (now <= latestTimeIn)
//                        return AttendanceAction.TimeIn;

//                    // ⚠️ Admin Approval Window (9:01–10:00)
//                    if (now > latestTimeIn && now <= adminCutoff)
//                        return AttendanceAction.AdminReview;

//                    // ⛔ 10:01 AM onward → Time Out (Admin Approval)
//                    return AttendanceAction.TimeOut;

//                case AttendanceState.TimedIn:
//                    return AttendanceAction.TimeOut;

//                case AttendanceState.Completed:
//                    return AttendanceAction.Block;

//                default:
//                    return AttendanceAction.Block;
//            }
//        }

//        public class EmployeeFaceData
//        {
//            public int EmployeeID { get; set; }
//            public string Name { get; set; }
//            public float[] Embedding { get; set; }
//        }
//        public void SetCurrentTime()
//        {
//            CurrentTime = DateTime.Now;

//        }
//        public void DisplaySystemTime()
//        {
//            Currenttime.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy | hh:mm:ss tt");
//        }
//        private void Facerecognitionkioskmode_Load(object sender, EventArgs e)
//        {

//            try
//            {
//                string modelDir = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release";
//                string modelFile = Path.Combine(modelDir, "res10_300x300_ssd_iter_140000_fp16.caffemodel");
//                string configFile = Path.Combine(modelDir, "deploy.prototxt");

//                if (!File.Exists(modelFile) || !File.Exists(configFile))
//                {
//                    MessageBox.Show(
//                        $"❌ DNN model or config file not found!\n\nExpected:\n{modelFile}\n{configFile}",
//                        "Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                faceNet = CvDnn.ReadNetFromCaffe(configFile, modelFile);


//                SetCurrentTime();
//                InitializeRealtimeClock();

//                lastFaceTime = DateTime.Now;
//                sleepStartTime = DateTime.Now;

//                InitializeCameraPreview();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error initializing DNN: " + ex.Message);
//            }
//        }


//        public void InitializeCameraPreview()
//        {
//            if (previewBox == null)
//            {
//                previewBox = new PictureBox
//                {
//                    Dock = DockStyle.Fill,
//                    BackColor = Color.Black,
//                    SizeMode = PictureBoxSizeMode.Zoom
//                };
//                Campanel.Controls.Add(previewBox);
//                Campanel.Controls.SetChildIndex(previewBox, 0);
//            }

//            int cameraIndex = GetCameraIndexByName("eMeet");
//            if (cameraIndex == -1)
//            {
//                MessageBox.Show("eMeet webcam not found. Please connect it first.");
//                return;
//            }

//            StartCamera(cameraIndex);
//        }

//        private int GetCameraIndexByName(string keyword)
//        {
//            var videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
//            for (int i = 0; i < videoDevices.Count; i++)
//            {
//                if (videoDevices[i].Name.ToLower().Contains(keyword.ToLower()))
//                    return i;
//            }
//            return -1;
//        }

//        private void StartCamera(int selectedCameraIndex)
//        {
//            try
//            {
//                StopCamera();

//                capture = new VideoCapture(selectedCameraIndex);
//                if (!capture.IsOpened())
//                {
//                    MessageBox.Show("Unable to open camera. Make sure your eMeet webcam is connected!");
//                    return;
//                }

//                capture.Set(VideoCaptureProperties.FrameWidth, 1280);
//                capture.Set(VideoCaptureProperties.FrameHeight, 720);
//                capture.Set(VideoCaptureProperties.Fps, 30);

//                detectionInterval = normalDetectionInterval;
//                smoothedFace = new Rect();
//                hasFace = false;
//                isDimMode = false;
//                isSleepMode = false;
//                isWakingUp = false;
//                lastFaceTime = DateTime.Now;
//                wakeBrightness = 1.0;
//                wakeFaceCounter = 0;

//                isCameraRunning = true;
//                cameraCts = new CancellationTokenSource();
//                var token = cameraCts.Token;

//                cameraTask = Task.Run(() => CameraLoop(token), token);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error starting camera: " + ex.Message);
//            }
//        }

//        private void CameraLoop(CancellationToken token)
//        {
//            Mat frame = new Mat();
//            int frameCount = 0;

//            try
//            {
//                while (!token.IsCancellationRequested && isCameraRunning)
//                {
//                    if (!capture.Read(frame) || frame.Empty())
//                    {
//                        Thread.Sleep(5);
//                        continue;
//                    }

//                    Cv2.Flip(frame, frame, FlipMode.Y);

//                    TimeSpan idleTime = DateTime.Now - lastFaceTime;

//                    // ======= Dim / Sleep Logic =======
//                    if (!isDimMode && idleTime.TotalSeconds > dimThresholdSeconds && idleTime.TotalSeconds <= sleepThresholdSeconds)
//                    {
//                        isDimMode = true;
//                        isSleepMode = false;
//                        detectionInterval = dimDetectionInterval;
//                    }
//                    else if (isDimMode && idleTime.TotalSeconds <= dimThresholdSeconds)
//                    {
//                        isDimMode = false;
//                        detectionInterval = normalDetectionInterval;
//                    }
//                    else if (!isSleepMode && idleTime.TotalSeconds > sleepThresholdSeconds)
//                    {
//                        isSleepMode = true;
//                        isDimMode = false;
//                        detectionInterval = int.MaxValue; // skip detection while deep sleep
//                        sleepStartTime = DateTime.Now;
//                    }

//                    // ======= Face Detection in Sleep/Dim Mode =======
//                    var faces = DetectFacesSafely(frame);
//                    if (faces.Length > 0)
//                    {
//                        // Face detected → instantly wake up
//                        isSleepMode = false;
//                        isDimMode = false;
//                        detectionInterval = normalDetectionInterval;
//                        lastFaceTime = DateTime.Now;
//                        wakeBrightness = 1.0;
//                    }

//                    // ======= Apply Visual Effects =======
//                    Mat displayFrame = frame.Clone();

//                    if (isSleepMode)
//                    {
//                        displayFrame *= 0.3;
//                        PutCenteredText(displayFrame, "SLEEP MODE");
//                    }
//                    else if (isDimMode)
//                    {
//                        displayFrame *= 0.5;
//                    }

//                    if (isWakingUp)
//                    {
//                        wakeBrightness += 0.05;
//                        if (wakeBrightness >= 1.0)
//                        {
//                            wakeBrightness = 1.0;
//                            isWakingUp = false;
//                        }
//                        displayFrame *= wakeBrightness;
//                    }

//                    // ======= Face Smoothing =======
//                    if (faces.Length > 0)
//                    {
//                        var largestFace = faces.OrderByDescending(f => f.Width * f.Height).First();

//                        if (hasFace)
//                        {
//                            largestFace.X = (largestFace.X + smoothedFace.X) / 2;
//                            largestFace.Y = (largestFace.Y + smoothedFace.Y) / 2;
//                            largestFace.Width = (largestFace.Width + smoothedFace.Width) / 2;
//                            largestFace.Height = (largestFace.Height + smoothedFace.Height) / 2;
//                        }

//                        smoothedFace = largestFace;
//                        hasFace = true;
//                        lastFaceTime = DateTime.Now;
//                    }
//                    else
//                    {
//                        hasFace = false;
//                    }

//                    // Draw face rectangle if detected
//                    if (hasFace)
//                        Cv2.Rectangle(displayFrame, smoothedFace, Scalar.LimeGreen, 3);

//                    // ======= Show Frame =======
//                    DisplayFrameForPreview(displayFrame);

//                    displayFrame.Dispose();
//                    frameCount++;
//                    Thread.Sleep(1);
//                }
//            }
//            catch (Exception ex)
//            {
//                BeginInvoke((Action)(() => MessageBox.Show("Camera loop error: " + ex.Message)));
//            }
//            finally
//            {
//                frame?.Dispose();
//            }
//        }


//        private Rect[] DetectFacesSafely(Mat sourceFrame)
//        {
//            using (Mat frameClone = sourceFrame.Clone())
//            {
//                try
//                {
//                    using (Mat blob = CvDnn.BlobFromImage(frameClone, 1.0, new OcvSize(300, 300),
//                        new Scalar(104, 177, 123), false, false))
//                    {
//                        lock (faceNet)
//                        {
//                            faceNet.SetInput(blob);
//                            using (Mat detections = faceNet.Forward())
//                            {
//                                var faces = new List<Rect>();
//                                for (int i = 0; i < detections.Size(2); i++)
//                                {
//                                    float confidence = detections.At<float>(0, 0, i, 2);
//                                    if (confidence > 0.5f)
//                                    {
//                                        int x1 = (int)(detections.At<float>(0, 0, i, 3) * frameClone.Width);
//                                        int y1 = (int)(detections.At<float>(0, 0, i, 4) * frameClone.Height);
//                                        int x2 = (int)(detections.At<float>(0, 0, i, 5) * frameClone.Width);
//                                        int y2 = (int)(detections.At<float>(0, 0, i, 6) * frameClone.Height);
//                                        faces.Add(new Rect(x1, y1, x2 - x1, y2 - y1));
//                                    }
//                                }
//                                return faces.ToArray();
//                            }
//                        }
//                    }
//                }
//                catch
//                {
//                    return Array.Empty<Rect>();
//                }
//            }
//        }

//        private void DisplayFrameForPreview(Mat frame)
//        {
//            try
//            {
//                int targetW = Math.Max(160, previewBox.Width);
//                int targetH = Math.Max(120, previewBox.Height);

//                using (var resized = new Mat())
//                {
//                    Cv2.Resize(frame, resized, new OcvSize(targetW, targetH));
//                    Bitmap bmp = BitmapConverter.ToBitmap(resized);

//                    if (previewBox.IsHandleCreated)
//                    {
//                        previewBox.BeginInvoke((Action)(() =>
//                        {
//                            previewBox.Image?.Dispose();
//                            previewBox.Image = bmp;
//                        }));
//                    }
//                    else
//                    {
//                        bmp.Dispose();
//                    }
//                }
//            }
//            catch { }
//        }

//        private void PutCenteredText(Mat mat, string text)
//        {
//            Cv2.PutText(mat, text,
//                new OpenCvSharp.Point(mat.Width / 4, mat.Height / 2),
//                HersheyFonts.HersheySimplex, 1.2, Scalar.Red, 3);
//        }

//        private void Facerecognitionkioskmode_Disposed(object sender, EventArgs e)
//        {
//            StopCamera();
//            faceNet?.Dispose();
//        }

//        public void StopCamera()
//        {
//            try
//            {
//                isCameraRunning = false;
//                cameraCts?.Cancel();
//                cameraTask?.Wait(200);

//                capture?.Release();
//                capture?.Dispose();
//                capture = null;

//                if (previewBox?.Image != null)
//                {
//                    previewBox.Image.Dispose();
//                    previewBox.Image = null;
//                }
//            }
//            catch { }
//        }


//        private void InitializeRealtimeClock()
//        {
//            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 1000 };
//            timer.Tick += (s, e) => DisplaySystemTime();
//            timer.Start();
//        }

//        private void AdminAccess_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            using (AdminLoginForm loginForm = new AdminLoginForm())
//            {
//                loginForm.ShowDialog(); // Opens the login form as modal
//            }

//            // After login form closes, check the static properties
//            if (AdminLoginForm.IsAuthenticated &&
//                (AdminLoginForm.LoggedInRole == "SuperAdmin" || AdminLoginForm.LoggedInRole == "Admin"))
//            {
//                // Open HRMS Form1 without closing Facerecognitionkioskmode
//                Form1 hrms = new Form1();
//                hrms.Show();
//            }
//            else
//            {
//                MessageBox.Show(
//                    "Super Admin verification failed. Access denied.",
//                    "Unauthorized Access",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Warning
//                );
//            }
//        }





//        private void Campanel_Paint(object sender, PaintEventArgs e) { }
//        private void Currenttimelabel_Click(object sender, EventArgs e) { }


//        private async void CapturefaceBtn_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                if (capture == null || !capture.IsOpened())
//                {
//                    MessageBox.Show("Camera not initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                using (Mat frame = new Mat())
//                {
//                    if (!capture.Read(frame) || frame.Empty())
//                    {
//                        MessageBox.Show("No camera frame detected.", "Camera Error");
//                        return;
//                    }

//                    Cv2.Flip(frame, frame, FlipMode.Y);

//                    var registeredFaces = LoadAllEmployeeEmbeddings();
//                    if (registeredFaces.Count == 0)
//                    {
//                        MessageBox.Show("No registered face embeddings found.", "Error");
//                        return;
//                    }

//                    float[] liveEmbedding = GenerateEmbedding(frame);
//                    if (liveEmbedding == null) return;

//                    float highestSimilarity = 0f;
//                    int matchedEmployeeID = 0;
//                    string matchedName = null;

//                    foreach (var emp in registeredFaces)
//                    {
//                        float sim = CosineSimilarity(emp.Embedding, liveEmbedding);
//                        if (sim > highestSimilarity)
//                        {
//                            highestSimilarity = sim;
//                            matchedEmployeeID = emp.EmployeeID;
//                            matchedName = emp.Name;
//                        }
//                    }

//                    if (highestSimilarity < 0.85f)
//                    {
//                        AttendanceStatusLbl.Text = "❌ Face Unmatched";
//                        AttendanceStatusLbl.ForeColor = Color.Red;
//                        return;
//                    }

//                    EmpIdLbl.Text = $"Employee ID: {matchedEmployeeID}";
//                    EmployeeName.Text = $"Name: {matchedName}";

//                    bool hasTimeIn = false;
//                    bool hasTimeOut = false;

//                    using (SqlConnection conn = new SqlConnection(ConnString))
//                    {
//                        conn.Open();
//                        string q = @"SELECT TimeIn, TimeOut FROM Attendance
//                             WHERE EmployeeID=@id AND AttendanceDate=@d";

//                        using (SqlCommand cmd = new SqlCommand(q, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@id", matchedEmployeeID);
//                            cmd.Parameters.AddWithValue("@d", DateTime.Today);

//                            using (var r = cmd.ExecuteReader())
//                            {
//                                if (r.Read())
//                                {
//                                    hasTimeIn = !r.IsDBNull(0);
//                                    hasTimeOut = !r.IsDBNull(1);
//                                }
//                            }
//                        }
//                    }

//                    // ==========================
//                    // ATTENDANCE STATE (FACT)
//                    // ==========================
//                    AttendanceState state =
//                        !hasTimeIn && !hasTimeOut ? AttendanceState.NoLog :
//                        hasTimeIn && !hasTimeOut ? AttendanceState.TimedIn :
//                        AttendanceState.Completed;

//                    TimeSpan now = DateTime.Now.TimeOfDay;
//                    // ==========================
//                    // DECIDE ATTENDANCE ACTION
//                    // ==========================
//                    AttendanceAction action = DecideAttendanceAction(state, now);

//                    switch (action)
//                    {
//                        case AttendanceAction.TimeIn:
//                            RecordAttendance(matchedEmployeeID, "Time In");
//                            AttendanceStatusLbl.Text = "✅ Time In recorded.";
//                            AttendanceStatusLbl.ForeColor = Color.Green;
//                            break;

//                        case AttendanceAction.TimeOut:
//                            RecordAttendance(matchedEmployeeID, "Time Out");
//                            AttendanceStatusLbl.Text = "✅ Time Out recorded.";
//                            AttendanceStatusLbl.ForeColor = Color.Green;
//                            break;

//                        case AttendanceAction.AdminReview:
//                            AttendanceStatusLbl.Text =
//                                "❌ Latest allowed Time In is 9:00 AM.\n" +
//                                "Please consult the Super Admin for manual encoding.";
//                            AttendanceStatusLbl.ForeColor = Color.Orange;
//                            return; // ⛔ STOP — no DB write

//                        case AttendanceAction.Block:
//                            AttendanceStatusLbl.Text = "⚠ Attendance already completed.";
//                            AttendanceStatusLbl.ForeColor = Color.RoyalBlue;
//                            return;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error: " + ex.Message);
//            }
//        }
//        private float[] GenerateEmbedding(Mat faceImage)
//        {
//            try
//            {

//                Cv2.Resize(faceImage, faceImage, new OpenCvSharp.Size(112, 112));

//                var blob = new float[1 * 3 * 112 * 112];
//                int index = 0;
//                for (int y = 0; y < 112; y++)
//                {
//                    for (int x = 0; x < 112; x++)
//                    {
//                        var color = faceImage.At<Vec3b>(y, x);
//                        blob[index++] = color[2] / 255.0f; // R
//                        blob[index++] = color[1] / 255.0f; // G
//                        blob[index++] = color[0] / 255.0f; // B
//                    }
//                }

//                var inputTensor = new DenseTensor<float>(blob, new[] { 1, 3, 112, 112 });

//                string modelPath = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release\w600k_mbf.onnx";
//                using (var session = new InferenceSession(modelPath))
//                {
//                    var inputs = new List<NamedOnnxValue>
//                            {
//                                NamedOnnxValue.CreateFromTensor("input.1", inputTensor)
//                            };

//                    using (var results = session.Run(inputs))
//                    {
//                        var embedding = results.First().AsEnumerable<float>().ToArray();
//                        return embedding;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Embedding generation failed: " + ex.Message);
//                return null;
//            }
//        }

//        private float CosineSimilarity(float[] v1, float[] v2)
//        {
//            float dot = 0f, mag1 = 0f, mag2 = 0f;
//            int len = Math.Min(v1.Length, v2.Length);
//            for (int i = 0; i < len; i++)
//            {
//                dot += v1[i] * v2[i];
//                mag1 += v1[i] * v1[i];
//                mag2 += v2[i] * v2[i];
//            }
//            double denom = Math.Sqrt(mag1) * Math.Sqrt(mag2);
//            if (denom <= 1e-12) return 0f;
//            return (float)(dot / denom);
//        }

//        private List<EmployeeFaceData> LoadAllEmployeeEmbeddings()
//        {
//            var list = new List<EmployeeFaceData>();

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(ConnString))
//                {
//                    conn.Open();
//                    string query = "SELECT EmployeeID, FullName, FaceEmbedding FROM Employees WHERE FaceEmbedding IS NOT NULL";
//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    using (SqlDataReader reader = cmd.ExecuteReader())
//                    {
//                        while (reader.Read())
//                        {
//                            int id = reader.GetInt32(0);
//                            string name = reader.GetString(1);
//                            byte[] bytes = (byte[])reader["FaceEmbedding"];

//                            // Assuming float32 embeddings stored raw
//                            float[] embedding = new float[bytes.Length / 4];
//                            Buffer.BlockCopy(bytes, 0, embedding, 0, bytes.Length);

//                            list.Add(new EmployeeFaceData
//                            {
//                                EmployeeID = id,
//                                Name = name,
//                                Embedding = embedding
//                            });
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Database error: " + ex.Message);
//            }

//            return list;
//        }



//        private static readonly Dictionary<int, DateTime> LastScan = new Dictionary<int, DateTime>();

//        private void RecordAttendance(int employeeID, string action)
//        {
//            DateTime now = DateTime.Now;
//            DateTime today = now.Date;
//            TimeSpan shiftStart = new TimeSpan(8, 0, 0);
//            TimeSpan shiftEnd = new TimeSpan(17, 0, 0);
//            TimeSpan lunchStart = new TimeSpan(12, 0, 0);
//            TimeSpan lunchEnd = new TimeSpan(13, 0, 0);

//            // Prevent duplicate scans within 30 seconds
//            if (LastScan.ContainsKey(employeeID) &&
//                (now - LastScan[employeeID]).TotalSeconds < 30)
//            {
//                MessageBox.Show("Duplicate scan detected.");
//                return;
//            }
//            LastScan[employeeID] = now;

//            using (SqlConnection conn = new SqlConnection(ConnString))
//            {
//                conn.Open();

//                DateTime? timeIn = null;
//                DateTime? timeOut = null;
//                bool recordExists = false;

//                // Check if attendance row already exists
//                string check = @"SELECT TimeIn, TimeOut FROM Attendance
//                 WHERE EmployeeID=@id AND AttendanceDate=@d";

//                using (SqlCommand c = new SqlCommand(check, conn))
//                {
//                    c.Parameters.AddWithValue("@id", employeeID);
//                    c.Parameters.AddWithValue("@d", today);

//                    using (var r = c.ExecuteReader())
//                    {
//                        if (r.Read())
//                        {
//                            recordExists = true;
//                            if (!r.IsDBNull(0)) timeIn = r.GetDateTime(0);
//                            if (!r.IsDBNull(1)) timeOut = r.GetDateTime(1);
//                        }
//                    }
//                }

//                // ======================
//                // TIME IN
//                // ======================
//                if (action == "Time In")
//                {
//                    if (timeIn != null)
//                    {
//                        MessageBox.Show("Already timed in.");
//                        return;
//                    }

//                    // Partial status at Time In
//                    string status = now.TimeOfDay <= shiftStart ? "Present" : "Late";
//                    string remarks = status == "Present" ? "On time" : $"Late by {(now.TimeOfDay - shiftStart).Minutes} min/s";

//                    if (recordExists)
//                    {
//                        // Update existing row with TimeIn
//                        string update = @"UPDATE Attendance
//                          SET TimeIn=@t, Status=@s, Remarks=@r
//                          WHERE EmployeeID=@id AND AttendanceDate=@d";
//                        using (SqlCommand cmd = new SqlCommand(update, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@t", now);
//                            cmd.Parameters.AddWithValue("@s", status);
//                            cmd.Parameters.AddWithValue("@r", remarks);
//                            cmd.Parameters.AddWithValue("@id", employeeID);
//                            cmd.Parameters.AddWithValue("@d", today);
//                            cmd.ExecuteNonQuery();
//                        }
//                    }
//                    else
//                    {
//                        // Insert new row
//                        string insert = @"INSERT INTO Attendance
//                          (EmployeeID, AttendanceDate, TimeIn, Status, Remarks)
//                          VALUES (@id, @d, @t, @s, @r)";
//                        using (SqlCommand cmd = new SqlCommand(insert, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@id", employeeID);
//                            cmd.Parameters.AddWithValue("@d", today);
//                            cmd.Parameters.AddWithValue("@t", now);
//                            cmd.Parameters.AddWithValue("@s", status);
//                            cmd.Parameters.AddWithValue("@r", remarks);
//                            cmd.ExecuteNonQuery();
//                        }
//                    }

//                    UpdateStatusLabel(true, "Time In", status);
//                    return;
//                }

//                // ======================
//                // TIME OUT
//                // ======================
//                if (action == "Time Out")
//                {
//                    if (timeOut != null)
//                    {
//                        MessageBox.Show("Already timed out.");
//                        return;
//                    }

//                    // Missing Time In → Admin Review
//                    if (timeIn == null)
//                    {
//                        string missingTimeInStatus = "Admin Verification Required";
//                        string missingTimeInRemarks = "Missing Time In – For Verification";

//                        if (recordExists)
//                        {
//                            string update = @"UPDATE Attendance
//                                      SET TimeOut=@t, Status=@s, Remarks=@r
//                                      WHERE EmployeeID=@id AND AttendanceDate=@d";
//                            using (SqlCommand cmd = new SqlCommand(update, conn))
//                            {
//                                cmd.Parameters.AddWithValue("@t", now);
//                                cmd.Parameters.AddWithValue("@s", missingTimeInStatus);
//                                cmd.Parameters.AddWithValue("@r", missingTimeInRemarks);
//                                cmd.Parameters.AddWithValue("@id", employeeID);
//                                cmd.Parameters.AddWithValue("@d", today);
//                                cmd.ExecuteNonQuery();
//                            }
//                        }
//                        else
//                        {
//                            string insert = @"INSERT INTO Attendance
//                                      (EmployeeID, AttendanceDate, TimeOut, Status, Remarks)
//                                      VALUES (@id, @d, @t, @s, @r)";
//                            using (SqlCommand cmd = new SqlCommand(insert, conn))
//                            {
//                                cmd.Parameters.AddWithValue("@id", employeeID);
//                                cmd.Parameters.AddWithValue("@d", today);
//                                cmd.Parameters.AddWithValue("@t", now);
//                                cmd.Parameters.AddWithValue("@s", missingTimeInStatus);
//                                cmd.Parameters.AddWithValue("@r", missingTimeInRemarks);
//                                cmd.ExecuteNonQuery();
//                            }
//                        }

//                        UpdateStatusLabel(true, "Time Out", missingTimeInStatus);
//                        return;
//                    }

//                    // Compute final status and remarks
//                    var (status, remarks, totalHours) = ComputeAttendanceStatus(timeIn, now, shiftStart, shiftEnd, lunchStart, lunchEnd);

//                    // Update attendance record
//                    string updateOut = @"UPDATE Attendance
//                         SET TimeOut=@o, Status=@s, TotalHoursWorked=@h, Remarks=@r
//                         WHERE EmployeeID=@id AND AttendanceDate=@d";
//                    using (SqlCommand cmd = new SqlCommand(updateOut, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@o", now);
//                        cmd.Parameters.AddWithValue("@s", status);
//                        cmd.Parameters.AddWithValue("@h", totalHours);
//                        cmd.Parameters.AddWithValue("@r", remarks);
//                        cmd.Parameters.AddWithValue("@id", employeeID);
//                        cmd.Parameters.AddWithValue("@d", today);
//                        cmd.ExecuteNonQuery();
//                    }

//                    UpdateStatusLabel(true, "Time Out", status);
//                }
//            }
//        }

//        // Updated ComputeAttendanceStatus with total hours calculation (shift 8-5, 1h lunch, no early/OT)
//        private (string status, string remarks, double totalHoursWorked) ComputeAttendanceStatus(
//            DateTime? timeIn, DateTime? timeOut, TimeSpan shiftStart, TimeSpan shiftEnd, TimeSpan lunchStart, TimeSpan lunchEnd)
//        {
//            if (!timeIn.HasValue && !timeOut.HasValue)
//                return ("Absent", "No Time In/Out recorded", 0);

//            if (!timeIn.HasValue && timeOut.HasValue)
//                return ("Admin Verification Required", "Missing Time In – For Verification", 0);

//            if (timeIn.HasValue && !timeOut.HasValue)
//                return ("Admin Verification Required", "Missing Time Out – For Verification", 0);

//            // Adjust timeIn and timeOut to shift boundaries
//            DateTime adjustedTimeIn = timeIn.Value < timeIn.Value.Date + shiftStart ? timeIn.Value.Date + shiftStart : timeIn.Value;
//            DateTime adjustedTimeOut = timeOut.Value > timeOut.Value.Date + shiftEnd ? timeOut.Value.Date + shiftEnd : timeOut.Value;

//            // Calculate worked hours
//            double hoursWorked = (adjustedTimeOut - adjustedTimeIn).TotalHours;

//            // Deduct lunch if applicable
//            if (adjustedTimeIn.TimeOfDay < lunchStart && adjustedTimeOut.TimeOfDay > lunchEnd)
//            {
//                hoursWorked -= 1;
//            }

//            hoursWorked = Math.Max(0, hoursWorked);

//            // Status and remarks
//            bool isLate = timeIn.Value.TimeOfDay > shiftStart;
//            bool isUndertime = timeOut.Value.TimeOfDay < shiftEnd;

//            bool isHalfDay = hoursWorked < 4;

//            if (!isLate && !isUndertime && hoursWorked >= 7)
//                return ("Present", "On time / Full Day – Completed 8 hours", hoursWorked);

//            if (isLate && !isUndertime && hoursWorked >= 7)
//            {
//                TimeSpan lateBy = timeIn.Value.TimeOfDay - shiftStart;
//                return ("Late", $"Late by {lateBy.Hours} hr/s {lateBy.Minutes} min/s", hoursWorked);
//            }

//            if (!isLate && isUndertime && hoursWorked >= 4)
//            {
//                TimeSpan undertimeBy = shiftEnd - timeOut.Value.TimeOfDay;
//                return ("Present / Undertime", $"Undertime by {undertimeBy.Hours} hr/s {undertimeBy.Minutes} min/s", hoursWorked);
//            }

//            if (isLate && isUndertime && hoursWorked >= 4)
//            {
//                TimeSpan lateBy = timeIn.Value.TimeOfDay - shiftStart;
//                TimeSpan undertimeBy = shiftEnd - timeOut.Value.TimeOfDay;
//                return ("Late / Undertime", $"Late by {lateBy.Minutes} min/s, Undertime by {undertimeBy.Hours} hr/s {undertimeBy.Minutes} min/s", hoursWorked);
//            }

//            if (isHalfDay && !isLate)
//                return ("Half-Day – Admin Adjustment Required", $"Half-Day – Worked {Math.Round(hoursWorked, 2)} hrs", hoursWorked);

//            if (isHalfDay && isLate)
//            {
//                TimeSpan lateBy = timeIn.Value.TimeOfDay - shiftStart;
//                return ("Half-Day – Admin Adjustment Required", $"Late by {lateBy.Minutes} min/s, Half-Day – Worked {Math.Round(hoursWorked, 2)} hrs", hoursWorked);
//            }

//            return ("Present", "Attendance recorded", hoursWorked);
//        }





//        private DateTime? PromptForManualTimeIn()
//        {
//            using (Form prompt = new Form())
//            {
//                prompt.Width = 350;
//                prompt.Height = 180;
//                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
//                prompt.Text = "Manual Time In";
//                prompt.StartPosition = FormStartPosition.CenterParent;

//                Label textLabel = new Label() { Left = 10, Top = 20, Text = "Enter Time In (HH:mm) for today:" };
//                TextBox inputBox = new TextBox() { Left = 10, Top = 50, Width = 300 };
//                inputBox.Text = DateTime.Now.ToString("HH:mm");

//                Button confirmation = new Button() { Text = "OK", Left = 160, Width = 70, Top = 90, DialogResult = DialogResult.OK };
//                Button cancel = new Button() { Text = "Cancel", Left = 240, Width = 70, Top = 90, DialogResult = DialogResult.Cancel };

//                prompt.Controls.Add(textLabel);
//                prompt.Controls.Add(inputBox);
//                prompt.Controls.Add(confirmation);
//                prompt.Controls.Add(cancel);
//                prompt.AcceptButton = confirmation;
//                prompt.CancelButton = cancel;

//                if (prompt.ShowDialog() == DialogResult.OK)
//                {
//                    if (TimeSpan.TryParse(inputBox.Text, out TimeSpan t))
//                    {
//                        DateTime today = DateTime.Now.Date + t;
//                        return today;
//                    }
//                    else
//                    {
//                        MessageBox.Show("Invalid time format. Please use HH:mm.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                        return null;
//                    }
//                }
//                else
//                {
//                    return null;
//                }
//            }
//        }
//        private void UpdateStatusLabel(bool success, string action, string attendanceStatus)
//        {
//            if (success)
//            {
//                AttendanceStatusLbl.ForeColor = Color.Green;
//                AttendanceStatusLbl.Text = $"{action} recorded successfully! Status: {attendanceStatus}";
//            }
//            else
//            {
//                AttendanceStatusLbl.ForeColor = Color.Red;
//                AttendanceStatusLbl.Text = $"{action} failed. Please try again.";
//            }
//        }
//    }
//}




//okay na okay pati visual message for time in and time out

//using AForge.Video.DirectShow;
//using OpenCvSharp;
//using OpenCvSharp.Dnn;
//using OpenCvSharp.Extensions;
//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using Microsoft.ML.OnnxRuntime;
//using Microsoft.ML.OnnxRuntime.Tensors;
//using System.Data.SqlClient;

//using OcvSize = OpenCvSharp.Size;

//namespace Siticone_hrms
//{
//    public partial class Facerecognitionkioskmode : Form
//    {
//        // ====== REAL CLOCK ======
//        public DateTime CurrentTime { get; private set; }

//        // ====== Camera / DNN ======
//        private VideoCapture capture;
//        private PictureBox previewBox;
//        private volatile bool isCameraRunning = false;
//        private Task cameraTask;
//        private CancellationTokenSource cameraCts;
//        private Net faceNet;

//        // Face detection smoothing
//        private Rect smoothedFace = new Rect();
//        private bool hasFace = false;

//        // Power save thresholds
//        private readonly int dimThresholdSeconds = 15;
//        private readonly int sleepThresholdSeconds = 30;
//        private readonly int normalDetectionInterval = 5;
//        private readonly int dimDetectionInterval = 30;

//        private DateTime lastFaceTime;
//        private bool isDimMode = false;
//        private bool isSleepMode = false;
//        private bool isWakingUp = false;
//        private int detectionInterval;

//        private double wakeBrightness = 0.3;
//        private int wakeFaceCounter = 0;
//        private DateTime sleepStartTime;

//        // Attendance helpers
//        private Dictionary<int, string> LastAttendanceAction = new Dictionary<int, string>();

//        // Shift settings (updated to match clarified rules)
//        private readonly TimeSpan ShiftStart = new TimeSpan(8, 0, 0);
//        private readonly TimeSpan ShiftEnd = new TimeSpan(17, 0, 0);
//        private readonly TimeSpan EarliestTimeIn = new TimeSpan(7, 0, 0); // changed to 7:00 AM
//        private readonly TimeSpan LatestAllowedTimeIn = new TimeSpan(9, 0, 0); // changed to 9:00 AM
//        private readonly TimeSpan FullDayTimeoutWindowStart = new TimeSpan(15, 0, 0); // 3:00 PM (admin review)
//        private readonly TimeSpan FullDayTimeoutWindowEnd = new TimeSpan(16, 59, 59); // 4:59:59 PM
//        private readonly TimeSpan HalfDayTimeoutWindowStart = new TimeSpan(12, 0, 0); // 12:00 NN
//        private readonly TimeSpan HalfDayTimeoutWindowEnd = new TimeSpan(12, 30, 0); // 12:30 PM
//        private readonly TimeSpan GracePeriod = new TimeSpan(0, 10, 0);
//        // Attendance windows

//        private readonly TimeSpan OnTimeEnd = new TimeSpan(8, 10, 0);  // 8:10 AM
//        private readonly TimeSpan LateStart = new TimeSpan(8, 11, 0);  // 8:11 AM
//        private readonly TimeSpan LateEnd = new TimeSpan(9, 0, 0);  // 9:00 AM


//        private const string ConnString =
//            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;Integrated Security=True;Connect Timeout=30";


//        private readonly decimal PenaltyPerMinute = 1.00m;
//        private readonly decimal MissingLogPenalty = 50.00m;

//        public Facerecognitionkioskmode()
//        {
//            InitializeComponent();
//            this.Disposed += Facerecognitionkioskmode_Disposed;

//        }
//        public enum AttendanceAction
//        {
//            TimeIn,        // Employee should Time In
//            TimeOut,       // Employee should Time Out
//            AdminReview,   // Requires admin approval for late or exceptions
//            Block          // Already completed / scanning blocked
//        }

//        public enum AttendanceState
//        {
//            None = 0,

//            // --- Logging states ---
//            NoLog = 1,           // No Time lly timed inIn / No Time Out
//            TimedIn = 2,         // Successfu
//            TimedOut = 3,        // Successfully timed out

//            // --- Attendance results ---
//            Completed = 4,       // Full day completed
//            HalfDay = 5,
//            Undertime = 6,

//            // --- Exception states ---
//            MissingTimeIn = 7,   // Time Out without Time In
//            AdminReview = 8,     // 9:01–10:00 AM window
//            Blocked = 9          // Past allowed arrival
//        }

//        private AttendanceAction DecideAttendanceAction(AttendanceState state, TimeSpan now)
//        {
//            // ⏱ Normalize seconds
//            now = new TimeSpan(now.Hours, now.Minutes, 0);

//            TimeSpan latestTimeIn = new TimeSpan(9, 0, 0);   // 9:00 AM
//            TimeSpan adminCutoff = new TimeSpan(10, 0, 0);   // 10:00 AM

//            switch (state)
//            {
//                case AttendanceState.NoLog:

//                    // ✅ Allowed Time In (On-time & Late)
//                    if (now <= latestTimeIn)
//                        return AttendanceAction.TimeIn;

//                    // ⚠️ Admin Approval Window (9:01–10:00)
//                    if (now > latestTimeIn && now <= adminCutoff)
//                        return AttendanceAction.AdminReview;

//                    // ⛔ 10:01 AM onward → Time Out (Admin Approval)
//                    return AttendanceAction.TimeOut;

//                case AttendanceState.TimedIn:
//                    return AttendanceAction.TimeOut;

//                case AttendanceState.Completed:
//                    return AttendanceAction.Block;

//                default:
//                    return AttendanceAction.Block;
//            }
//        }

//        public class EmployeeFaceData
//        {
//            public int EmployeeID { get; set; }
//            public string Name { get; set; }
//            public float[] Embedding { get; set; }
//        }
//        public void SetCurrentTime()
//        {
//            CurrentTime = DateTime.Now;

//        }
//        public void DisplaySystemTime()
//        {
//            Currenttime.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy | hh:mm:ss tt");
//        }
//        private void Facerecognitionkioskmode_Load(object sender, EventArgs e)
//        {

//            try
//            {
//                string modelDir = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release";
//                string modelFile = Path.Combine(modelDir, "res10_300x300_ssd_iter_140000_fp16.caffemodel");
//                string configFile = Path.Combine(modelDir, "deploy.prototxt");

//                if (!File.Exists(modelFile) || !File.Exists(configFile))
//                {
//                    MessageBox.Show(
//                        $"❌ DNN model or config file not found!\n\nExpected:\n{modelFile}\n{configFile}",
//                        "Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                faceNet = CvDnn.ReadNetFromCaffe(configFile, modelFile);


//                SetCurrentTime();
//                InitializeRealtimeClock();

//                lastFaceTime = DateTime.Now;
//                sleepStartTime = DateTime.Now;

//                InitializeCameraPreview();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error initializing DNN: " + ex.Message);
//            }
//        }


//        public void InitializeCameraPreview()
//        {
//            if (previewBox == null)
//            {
//                previewBox = new PictureBox
//                {
//                    Dock = DockStyle.Fill,
//                    BackColor = Color.Black,
//                    SizeMode = PictureBoxSizeMode.Zoom
//                };
//                Campanel.Controls.Add(previewBox);
//                Campanel.Controls.SetChildIndex(previewBox, 0);
//            }

//            int cameraIndex = GetCameraIndexByName("eMeet");
//            if (cameraIndex == -1)
//            {
//                MessageBox.Show("eMeet webcam not found. Please connect it first.");
//                return;
//            }

//            StartCamera(cameraIndex);
//        }

//        private int GetCameraIndexByName(string keyword)
//        {
//            var videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
//            for (int i = 0; i < videoDevices.Count; i++)
//            {
//                if (videoDevices[i].Name.ToLower().Contains(keyword.ToLower()))
//                    return i;
//            }
//            return -1;
//        }

//        private void StartCamera(int selectedCameraIndex)
//        {
//            try
//            {
//                StopCamera();

//                capture = new VideoCapture(selectedCameraIndex);
//                if (!capture.IsOpened())
//                {
//                    MessageBox.Show("Unable to open camera. Make sure your eMeet webcam is connected!");
//                    return;
//                }

//                capture.Set(VideoCaptureProperties.FrameWidth, 1280);
//                capture.Set(VideoCaptureProperties.FrameHeight, 720);
//                capture.Set(VideoCaptureProperties.Fps, 30);

//                detectionInterval = normalDetectionInterval;
//                smoothedFace = new Rect();
//                hasFace = false;
//                isDimMode = false;
//                isSleepMode = false;
//                isWakingUp = false;
//                lastFaceTime = DateTime.Now;
//                wakeBrightness = 1.0;
//                wakeFaceCounter = 0;

//                isCameraRunning = true;
//                cameraCts = new CancellationTokenSource();
//                var token = cameraCts.Token;

//                cameraTask = Task.Run(() => CameraLoop(token), token);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error starting camera: " + ex.Message);
//            }
//        }

//        private void CameraLoop(CancellationToken token)
//        {
//            Mat frame = new Mat();
//            int frameCount = 0;

//            try
//            {
//                while (!token.IsCancellationRequested && isCameraRunning)
//                {
//                    if (!capture.Read(frame) || frame.Empty())
//                    {
//                        Thread.Sleep(5);
//                        continue;
//                    }

//                    Cv2.Flip(frame, frame, FlipMode.Y);

//                    TimeSpan idleTime = DateTime.Now - lastFaceTime;

//                    // ======= Dim / Sleep Logic =======
//                    if (!isDimMode && idleTime.TotalSeconds > dimThresholdSeconds && idleTime.TotalSeconds <= sleepThresholdSeconds)
//                    {
//                        isDimMode = true;
//                        isSleepMode = false;
//                        detectionInterval = dimDetectionInterval;
//                    }
//                    else if (isDimMode && idleTime.TotalSeconds <= dimThresholdSeconds)
//                    {
//                        isDimMode = false;
//                        detectionInterval = normalDetectionInterval;
//                    }
//                    else if (!isSleepMode && idleTime.TotalSeconds > sleepThresholdSeconds)
//                    {
//                        isSleepMode = true;
//                        isDimMode = false;
//                        detectionInterval = int.MaxValue; // skip detection while deep sleep
//                        sleepStartTime = DateTime.Now;
//                    }

//                    // ======= Face Detection in Sleep/Dim Mode =======
//                    var faces = DetectFacesSafely(frame);
//                    if (faces.Length > 0)
//                    {
//                        // Face detected → instantly wake up
//                        isSleepMode = false;
//                        isDimMode = false;
//                        detectionInterval = normalDetectionInterval;
//                        lastFaceTime = DateTime.Now;
//                        wakeBrightness = 1.0;
//                    }

//                    // ======= Apply Visual Effects =======
//                    Mat displayFrame = frame.Clone();

//                    if (isSleepMode)
//                    {
//                        displayFrame *= 0.3;
//                        PutCenteredText(displayFrame, "SLEEP MODE");
//                    }
//                    else if (isDimMode)
//                    {
//                        displayFrame *= 0.5;
//                    }

//                    if (isWakingUp)
//                    {
//                        wakeBrightness += 0.05;
//                        if (wakeBrightness >= 1.0)
//                        {
//                            wakeBrightness = 1.0;
//                            isWakingUp = false;
//                        }
//                        displayFrame *= wakeBrightness;
//                    }

//                    // ======= Face Smoothing =======
//                    if (faces.Length > 0)
//                    {
//                        var largestFace = faces.OrderByDescending(f => f.Width * f.Height).First();

//                        if (hasFace)
//                        {
//                            largestFace.X = (largestFace.X + smoothedFace.X) / 2;
//                            largestFace.Y = (largestFace.Y + smoothedFace.Y) / 2;
//                            largestFace.Width = (largestFace.Width + smoothedFace.Width) / 2;
//                            largestFace.Height = (largestFace.Height + smoothedFace.Height) / 2;
//                        }

//                        smoothedFace = largestFace;
//                        hasFace = true;
//                        lastFaceTime = DateTime.Now;
//                    }
//                    else
//                    {
//                        hasFace = false;
//                    }

//                    // Draw face rectangle if detected
//                    if (hasFace)
//                        Cv2.Rectangle(displayFrame, smoothedFace, Scalar.LimeGreen, 3);

//                    // ======= Show Frame =======
//                    DisplayFrameForPreview(displayFrame);

//                    displayFrame.Dispose();
//                    frameCount++;
//                    Thread.Sleep(1);
//                }
//            }
//            catch (Exception ex)
//            {
//                BeginInvoke((Action)(() => MessageBox.Show("Camera loop error: " + ex.Message)));
//            }
//            finally
//            {
//                frame?.Dispose();
//            }
//        }


//        private Rect[] DetectFacesSafely(Mat sourceFrame)
//        {
//            using (Mat frameClone = sourceFrame.Clone())
//            {
//                try
//                {
//                    using (Mat blob = CvDnn.BlobFromImage(frameClone, 1.0, new OcvSize(300, 300),
//                        new Scalar(104, 177, 123), false, false))
//                    {
//                        lock (faceNet)
//                        {
//                            faceNet.SetInput(blob);
//                            using (Mat detections = faceNet.Forward())
//                            {
//                                var faces = new List<Rect>();
//                                for (int i = 0; i < detections.Size(2); i++)
//                                {
//                                    float confidence = detections.At<float>(0, 0, i, 2);
//                                    if (confidence > 0.5f)
//                                    {
//                                        int x1 = (int)(detections.At<float>(0, 0, i, 3) * frameClone.Width);
//                                        int y1 = (int)(detections.At<float>(0, 0, i, 4) * frameClone.Height);
//                                        int x2 = (int)(detections.At<float>(0, 0, i, 5) * frameClone.Width);
//                                        int y2 = (int)(detections.At<float>(0, 0, i, 6) * frameClone.Height);
//                                        faces.Add(new Rect(x1, y1, x2 - x1, y2 - y1));
//                                    }
//                                }
//                                return faces.ToArray();
//                            }
//                        }
//                    }
//                }
//                catch
//                {
//                    return Array.Empty<Rect>();
//                }
//            }
//        }

//        private void DisplayFrameForPreview(Mat frame)
//        {
//            try
//            {
//                int targetW = Math.Max(160, previewBox.Width);
//                int targetH = Math.Max(120, previewBox.Height);

//                using (var resized = new Mat())
//                {
//                    Cv2.Resize(frame, resized, new OcvSize(targetW, targetH));
//                    Bitmap bmp = BitmapConverter.ToBitmap(resized);

//                    if (previewBox.IsHandleCreated)
//                    {
//                        previewBox.BeginInvoke((Action)(() =>
//                        {
//                            previewBox.Image?.Dispose();
//                            previewBox.Image = bmp;
//                        }));
//                    }
//                    else
//                    {
//                        bmp.Dispose();
//                    }
//                }
//            }
//            catch { }
//        }

//        private void PutCenteredText(Mat mat, string text)
//        {
//            Cv2.PutText(mat, text,
//                new OpenCvSharp.Point(mat.Width / 4, mat.Height / 2),
//                HersheyFonts.HersheySimplex, 1.2, Scalar.Red, 3);
//        }

//        private void Facerecognitionkioskmode_Disposed(object sender, EventArgs e)
//        {
//            StopCamera();
//            faceNet?.Dispose();
//        }

//        public void StopCamera()
//        {
//            try
//            {
//                isCameraRunning = false;
//                cameraCts?.Cancel();
//                cameraTask?.Wait(200);

//                capture?.Release();
//                capture?.Dispose();
//                capture = null;

//                if (previewBox?.Image != null)
//                {
//                    previewBox.Image.Dispose();
//                    previewBox.Image = null;
//                }
//            }
//            catch { }
//        }


//        private void InitializeRealtimeClock()
//        {
//            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 1000 };
//            timer.Tick += (s, e) => DisplaySystemTime();
//            timer.Start();
//        }

//        private void AdminAccess_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            using (AdminLoginForm loginForm = new AdminLoginForm())
//            {
//                loginForm.ShowDialog(); // Opens the login form as modal
//            }

//            // After login form closes, check the static properties
//            if (AdminLoginForm.IsAuthenticated &&
//                (AdminLoginForm.LoggedInRole == "SuperAdmin" || AdminLoginForm.LoggedInRole == "Admin"))
//            {
//                // Open HRMS Form1 without closing Facerecognitionkioskmode
//                Form1 hrms = new Form1();
//                hrms.Show();
//            }
//            else
//            {
//                MessageBox.Show(
//                    "Super Admin verification failed. Access denied.",
//                    "Unauthorized Access",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Warning
//                );
//            }
//        }





//        private void Campanel_Paint(object sender, PaintEventArgs e) { }
//        private void Currenttimelabel_Click(object sender, EventArgs e) { }


//        private async void CapturefaceBtn_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                if (capture == null || !capture.IsOpened())
//                {
//                    MessageBox.Show("Camera not initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                using (Mat frame = new Mat())
//                {
//                    if (!capture.Read(frame) || frame.Empty())
//                    {
//                        MessageBox.Show("No camera frame detected.", "Camera Error");
//                        return;
//                    }

//                    Cv2.Flip(frame, frame, FlipMode.Y);

//                    var registeredFaces = LoadAllEmployeeEmbeddings();
//                    if (registeredFaces.Count == 0)
//                    {
//                        MessageBox.Show("No registered face embeddings found.", "Error");
//                        return;
//                    }

//                    float[] liveEmbedding = GenerateEmbedding(frame);
//                    if (liveEmbedding == null) return;

//                    float highestSimilarity = 0f;
//                    int matchedEmployeeID = 0;
//                    string matchedName = null;

//                    foreach (var emp in registeredFaces)
//                    {
//                        float sim = CosineSimilarity(emp.Embedding, liveEmbedding);
//                        if (sim > highestSimilarity)
//                        {
//                            highestSimilarity = sim;
//                            matchedEmployeeID = emp.EmployeeID;
//                            matchedName = emp.Name;
//                        }
//                    }

//                    if (highestSimilarity < 0.85f)
//                    {
//                        AttendanceStatusLbl.Text = "❌ Face Unmatched";
//                        AttendanceStatusLbl.ForeColor = Color.Red;
//                        return;
//                    }

//                    EmpIdLbl.Text = $"Employee ID: {matchedEmployeeID}";
//                    EmployeeName.Text = $"Name: {matchedName}";

//                    bool hasTimeIn = false;
//                    bool hasTimeOut = false;

//                    using (SqlConnection conn = new SqlConnection(ConnString))
//                    {
//                        conn.Open();
//                        string q = @"SELECT TimeIn, TimeOut FROM Attendance
//                             WHERE EmployeeID=@id AND AttendanceDate=@d";

//                        using (SqlCommand cmd = new SqlCommand(q, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@id", matchedEmployeeID);
//                            cmd.Parameters.AddWithValue("@d", DateTime.Today);

//                            using (var r = cmd.ExecuteReader())
//                            {
//                                if (r.Read())
//                                {
//                                    hasTimeIn = !r.IsDBNull(0);
//                                    hasTimeOut = !r.IsDBNull(1);
//                                }
//                            }
//                        }
//                    }

//                    // ==========================
//                    // ATTENDANCE STATE (FACT)
//                    // ==========================
//                    AttendanceState state =
//                        !hasTimeIn && !hasTimeOut ? AttendanceState.NoLog :
//                        hasTimeIn && !hasTimeOut ? AttendanceState.TimedIn :
//                        AttendanceState.Completed;

//                    TimeSpan now = DateTime.Now.TimeOfDay;
//                    // ==========================
//                    // DECIDE ATTENDANCE ACTION
//                    // ==========================
//                    AttendanceAction action = DecideAttendanceAction(state, now);

//                    switch (action)
//                    {
//                        case AttendanceAction.TimeIn:
//                            RecordAttendance(matchedEmployeeID, "Time In");
//                            AttendanceStatusLbl.Text = "✅ Time In recorded.";
//                            AttendanceStatusLbl.ForeColor = Color.Green;
//                            break;

//                        case AttendanceAction.TimeOut:
//                            RecordAttendance(matchedEmployeeID, "Time Out");
//                            AttendanceStatusLbl.Text = "✅ Time Out recorded.";
//                            AttendanceStatusLbl.ForeColor = Color.Green;
//                            break;

//                        case AttendanceAction.AdminReview:
//                            AttendanceStatusLbl.Text =
//                                "❌ Latest allowed Time In is 9:00 AM.\n" +
//                                "Please consult the Super Admin for manual encoding.";
//                            AttendanceStatusLbl.ForeColor = Color.Orange;
//                            return; // ⛔ STOP — no DB write

//                        case AttendanceAction.Block:
//                            AttendanceStatusLbl.Text = "⚠ Attendance already completed.";
//                            AttendanceStatusLbl.ForeColor = Color.RoyalBlue;
//                            return;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error: " + ex.Message);
//            }
//        }
//        private float[] GenerateEmbedding(Mat faceImage)
//        {
//            try
//            {

//                Cv2.Resize(faceImage, faceImage, new OpenCvSharp.Size(112, 112));

//                var blob = new float[1 * 3 * 112 * 112];
//                int index = 0;
//                for (int y = 0; y < 112; y++)
//                {
//                    for (int x = 0; x < 112; x++)
//                    {
//                        var color = faceImage.At<Vec3b>(y, x);
//                        blob[index++] = color[2] / 255.0f; // R
//                        blob[index++] = color[1] / 255.0f; // G
//                        blob[index++] = color[0] / 255.0f; // B
//                    }
//                }

//                var inputTensor = new DenseTensor<float>(blob, new[] { 1, 3, 112, 112 });

//                string modelPath = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release\w600k_mbf.onnx";
//                using (var session = new InferenceSession(modelPath))
//                {
//                    var inputs = new List<NamedOnnxValue>
//                            {
//                                NamedOnnxValue.CreateFromTensor("input.1", inputTensor)
//                            };

//                    using (var results = session.Run(inputs))
//                    {
//                        var embedding = results.First().AsEnumerable<float>().ToArray();
//                        return embedding;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Embedding generation failed: " + ex.Message);
//                return null;
//            }
//        }

//        private float CosineSimilarity(float[] v1, float[] v2)
//        {
//            float dot = 0f, mag1 = 0f, mag2 = 0f;
//            int len = Math.Min(v1.Length, v2.Length);
//            for (int i = 0; i < len; i++)
//            {
//                dot += v1[i] * v2[i];
//                mag1 += v1[i] * v1[i];
//                mag2 += v2[i] * v2[i];
//            }
//            double denom = Math.Sqrt(mag1) * Math.Sqrt(mag2);
//            if (denom <= 1e-12) return 0f;
//            return (float)(dot / denom);
//        }

//        private List<EmployeeFaceData> LoadAllEmployeeEmbeddings()
//        {
//            var list = new List<EmployeeFaceData>();

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(ConnString))
//                {
//                    conn.Open();
//                    string query = "SELECT EmployeeID, FullName, FaceEmbedding FROM Employees WHERE FaceEmbedding IS NOT NULL";
//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    using (SqlDataReader reader = cmd.ExecuteReader())
//                    {
//                        while (reader.Read())
//                        {
//                            int id = reader.GetInt32(0);
//                            string name = reader.GetString(1);
//                            byte[] bytes = (byte[])reader["FaceEmbedding"];

//                            // Assuming float32 embeddings stored raw
//                            float[] embedding = new float[bytes.Length / 4];
//                            Buffer.BlockCopy(bytes, 0, embedding, 0, bytes.Length);

//                            list.Add(new EmployeeFaceData
//                            {
//                                EmployeeID = id,
//                                Name = name,
//                                Embedding = embedding
//                            });
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Database error: " + ex.Message);
//            }

//            return list;
//        }



//        private static readonly Dictionary<int, DateTime> LastScan = new Dictionary<int, DateTime>();

//        private void RecordAttendance(int employeeID, string action)
//        {
//            DateTime now = DateTime.Now;
//            DateTime today = now.Date;
//            TimeSpan shiftStart = new TimeSpan(8, 0, 0);
//            TimeSpan shiftEnd = new TimeSpan(17, 0, 0);
//            TimeSpan lunchStart = new TimeSpan(12, 0, 0);
//            TimeSpan lunchEnd = new TimeSpan(13, 0, 0);

//            // Prevent duplicate scans within 30 seconds
//            if (LastScan.ContainsKey(employeeID) &&
//                (now - LastScan[employeeID]).TotalSeconds < 30)
//            {
//                MessageBox.Show("Duplicate scan detected.");
//                return;
//            }
//            LastScan[employeeID] = now;

//            using (SqlConnection conn = new SqlConnection(ConnString))
//            {
//                conn.Open();

//                DateTime? timeIn = null;
//                DateTime? timeOut = null;
//                bool recordExists = false;

//                string check = @"SELECT TimeIn, TimeOut FROM Attendance
//                         WHERE EmployeeID=@id AND AttendanceDate=@d";

//                using (SqlCommand c = new SqlCommand(check, conn))
//                {
//                    c.Parameters.AddWithValue("@id", employeeID);
//                    c.Parameters.AddWithValue("@d", today);

//                    using (var r = c.ExecuteReader())
//                    {
//                        if (r.Read())
//                        {
//                            recordExists = true;
//                            if (!r.IsDBNull(0)) timeIn = r.GetDateTime(0);
//                            if (!r.IsDBNull(1)) timeOut = r.GetDateTime(1);
//                        }
//                    }
//                }

//                // ======================
//                // TIME IN (UNCHANGED)
//                // ======================
//                if (action == "Time In")
//                {
//                    if (timeIn != null)
//                    {
//                        MessageBox.Show("Already timed in.");
//                        return;
//                    }

//                    string status = now.TimeOfDay <= shiftStart ? "Present" : "Late";
//                    string remarks = status == "Present"
//                        ? "On time"
//                        : $"Late by {(now.TimeOfDay - shiftStart).Minutes} min/s";

//                    if (recordExists)
//                    {
//                        string update = @"UPDATE Attendance
//                                  SET TimeIn=@t, Status=@s, Remarks=@r
//                                  WHERE EmployeeID=@id AND AttendanceDate=@d";
//                        using (SqlCommand cmd = new SqlCommand(update, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@t", now);
//                            cmd.Parameters.AddWithValue("@s", status);
//                            cmd.Parameters.AddWithValue("@r", remarks);
//                            cmd.Parameters.AddWithValue("@id", employeeID);
//                            cmd.Parameters.AddWithValue("@d", today);
//                            cmd.ExecuteNonQuery();
//                        }
//                    }
//                    else
//                    {
//                        string insert = @"INSERT INTO Attendance
//                                  (EmployeeID, AttendanceDate, TimeIn, Status, Remarks)
//                                  VALUES (@id, @d, @t, @s, @r)";
//                        using (SqlCommand cmd = new SqlCommand(insert, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@id", employeeID);
//                            cmd.Parameters.AddWithValue("@d", today);
//                            cmd.Parameters.AddWithValue("@t", now);
//                            cmd.Parameters.AddWithValue("@s", status);
//                            cmd.Parameters.AddWithValue("@r", remarks);
//                            cmd.ExecuteNonQuery();
//                        }
//                    }

//                    MessageBox.Show(
//                        $"Welcome!\nYour time-in has been successfully recorded at {now:hh:mm tt}.",
//                        "Time In Successful",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Information
//                    );

//                    UpdateStatusLabel(true, "Time In", status);
//                    return;
//                }

//                // ======================
//                // TIME OUT (FIXED)
//                // ======================
//                if (action == "Time Out")
//                {
//                    if (timeOut != null)
//                    {
//                        MessageBox.Show("Already timed out.");
//                        return;
//                    }

//                    // ❗ Missing Time In
//                    if (timeIn == null)
//                    {
//                        string status = "Admin Verification Required";
//                        string remarks = "Missing Time In – For Verification";

//                        if (recordExists)
//                        {
//                            string update = @"UPDATE Attendance
//                                      SET TimeOut=@t, Status=@s, Remarks=@r
//                                      WHERE EmployeeID=@id AND AttendanceDate=@d";
//                            using (SqlCommand cmd = new SqlCommand(update, conn))
//                            {
//                                cmd.Parameters.AddWithValue("@t", now);
//                                cmd.Parameters.AddWithValue("@s", status);
//                                cmd.Parameters.AddWithValue("@r", remarks);
//                                cmd.Parameters.AddWithValue("@id", employeeID);
//                                cmd.Parameters.AddWithValue("@d", today);
//                                cmd.ExecuteNonQuery();
//                            }
//                        }
//                        else
//                        {
//                            string insert = @"INSERT INTO Attendance
//                                      (EmployeeID, AttendanceDate, TimeOut, Status, Remarks)
//                                      VALUES (@id, @d, @t, @s, @r)";
//                            using (SqlCommand cmd = new SqlCommand(insert, conn))
//                            {
//                                cmd.Parameters.AddWithValue("@id", employeeID);
//                                cmd.Parameters.AddWithValue("@d", today);
//                                cmd.Parameters.AddWithValue("@t", now);
//                                cmd.Parameters.AddWithValue("@s", status);
//                                cmd.Parameters.AddWithValue("@r", remarks);
//                                cmd.ExecuteNonQuery();
//                            }
//                        }

//                        MessageBox.Show(
//                            "Time-out recorded.\nThis entry requires admin verification.",
//                            "Notice",
//                            MessageBoxButtons.OK,
//                            MessageBoxIcon.Warning
//                        );

//                        UpdateStatusLabel(true, "Time Out", status);
//                        return;
//                    }

//                    // ✅ Normal Time Out
//                    var (statusFinal, remarksFinal, totalHours) =
//                        ComputeAttendanceStatus(timeIn, now, shiftStart, shiftEnd, lunchStart, lunchEnd);

//                    string updateOut = @"UPDATE Attendance
//                                 SET TimeOut=@o, Status=@s, TotalHoursWorked=@h, Remarks=@r
//                                 WHERE EmployeeID=@id AND AttendanceDate=@d";

//                    using (SqlCommand cmd = new SqlCommand(updateOut, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@o", now);
//                        cmd.Parameters.AddWithValue("@s", statusFinal);
//                        cmd.Parameters.AddWithValue("@h", totalHours);
//                        cmd.Parameters.AddWithValue("@r", remarksFinal);
//                        cmd.Parameters.AddWithValue("@id", employeeID);
//                        cmd.Parameters.AddWithValue("@d", today);
//                        cmd.ExecuteNonQuery();
//                    }

//                    MessageBox.Show(
//                        $"Thank you for your work today.\nYour time-out has been recorded at {now:hh:mm tt}.",
//                        "Time Out Successful",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Information
//                    );

//                    UpdateStatusLabel(true, "Time Out", statusFinal);
//                }
//            }
//        }




//        // Updated ComputeAttendanceStatus with total hours calculation (shift 8-5, 1h lunch, no early/OT)
//        private (string status, string remarks, double totalHoursWorked) ComputeAttendanceStatus(
//            DateTime? timeIn, DateTime? timeOut, TimeSpan shiftStart, TimeSpan shiftEnd, TimeSpan lunchStart, TimeSpan lunchEnd)
//        {
//            if (!timeIn.HasValue && !timeOut.HasValue)
//                return ("Absent", "No Time In/Out recorded", 0);

//            if (!timeIn.HasValue && timeOut.HasValue)
//                return ("Admin Verification Required", "Missing Time In – For Verification", 0);

//            if (timeIn.HasValue && !timeOut.HasValue)
//                return ("Admin Verification Required", "Missing Time Out – For Verification", 0);

//            // Adjust timeIn and timeOut to shift boundaries
//            DateTime adjustedTimeIn = timeIn.Value < timeIn.Value.Date + shiftStart ? timeIn.Value.Date + shiftStart : timeIn.Value;
//            DateTime adjustedTimeOut = timeOut.Value > timeOut.Value.Date + shiftEnd ? timeOut.Value.Date + shiftEnd : timeOut.Value;

//            // Calculate worked hours
//            double hoursWorked = (adjustedTimeOut - adjustedTimeIn).TotalHours;

//            // Deduct lunch if applicable
//            if (adjustedTimeIn.TimeOfDay < lunchStart && adjustedTimeOut.TimeOfDay > lunchEnd)
//            {
//                hoursWorked -= 1;
//            }

//            hoursWorked = Math.Max(0, hoursWorked);

//            // Status and remarks
//            bool isLate = timeIn.Value.TimeOfDay > shiftStart;
//            bool isUndertime = timeOut.Value.TimeOfDay < shiftEnd;

//            bool isHalfDay = hoursWorked < 4;

//            if (!isLate && !isUndertime && hoursWorked >= 7)
//                return ("Present", "On time / Full Day – Completed 8 hours", hoursWorked);

//            if (isLate && !isUndertime && hoursWorked >= 7)
//            {
//                TimeSpan lateBy = timeIn.Value.TimeOfDay - shiftStart;
//                return ("Late", $"Late by {lateBy.Hours} hr/s {lateBy.Minutes} min/s", hoursWorked);
//            }

//            if (!isLate && isUndertime && hoursWorked >= 4)
//            {
//                TimeSpan undertimeBy = shiftEnd - timeOut.Value.TimeOfDay;
//                return ("Present / Undertime", $"Undertime by {undertimeBy.Hours} hr/s {undertimeBy.Minutes} min/s", hoursWorked);
//            }

//            if (isLate && isUndertime && hoursWorked >= 4)
//            {
//                TimeSpan lateBy = timeIn.Value.TimeOfDay - shiftStart;
//                TimeSpan undertimeBy = shiftEnd - timeOut.Value.TimeOfDay;
//                return ("Late / Undertime", $"Late by {lateBy.Minutes} min/s, Undertime by {undertimeBy.Hours} hr/s {undertimeBy.Minutes} min/s", hoursWorked);
//            }

//            if (isHalfDay && !isLate)
//                return ("Half-Day – Admin Adjustment Required", $"Half-Day – Worked {Math.Round(hoursWorked, 2)} hrs", hoursWorked);

//            if (isHalfDay && isLate)
//            {
//                TimeSpan lateBy = timeIn.Value.TimeOfDay - shiftStart;
//                return ("Half-Day – Admin Adjustment Required", $"Late by {lateBy.Minutes} min/s, Half-Day – Worked {Math.Round(hoursWorked, 2)} hrs", hoursWorked);
//            }

//            return ("Present", "Attendance recorded", hoursWorked);
//        }





//        private DateTime? PromptForManualTimeIn()
//        {
//            using (Form prompt = new Form())
//            {
//                prompt.Width = 350;
//                prompt.Height = 180;
//                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
//                prompt.Text = "Manual Time In";
//                prompt.StartPosition = FormStartPosition.CenterParent;

//                Label textLabel = new Label() { Left = 10, Top = 20, Text = "Enter Time In (HH:mm) for today:" };
//                TextBox inputBox = new TextBox() { Left = 10, Top = 50, Width = 300 };
//                inputBox.Text = DateTime.Now.ToString("HH:mm");

//                Button confirmation = new Button() { Text = "OK", Left = 160, Width = 70, Top = 90, DialogResult = DialogResult.OK };
//                Button cancel = new Button() { Text = "Cancel", Left = 240, Width = 70, Top = 90, DialogResult = DialogResult.Cancel };

//                prompt.Controls.Add(textLabel);
//                prompt.Controls.Add(inputBox);
//                prompt.Controls.Add(confirmation);
//                prompt.Controls.Add(cancel);
//                prompt.AcceptButton = confirmation;
//                prompt.CancelButton = cancel;

//                if (prompt.ShowDialog() == DialogResult.OK)
//                {
//                    if (TimeSpan.TryParse(inputBox.Text, out TimeSpan t))
//                    {
//                        DateTime today = DateTime.Now.Date + t;
//                        return today;
//                    }
//                    else
//                    {
//                        MessageBox.Show("Invalid time format. Please use HH:mm.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                        return null;
//                    }
//                }
//                else
//                {
//                    return null;
//                }
//            }
//        }
//        private void UpdateStatusLabel(bool success, string action, string attendanceStatus)
//        {
//            if (success)
//            {
//                AttendanceStatusLbl.ForeColor = Color.Green;
//                AttendanceStatusLbl.Text = $"{action} recorded successfully! Status: {attendanceStatus}";
//            }
//            else
//            {
//                AttendanceStatusLbl.ForeColor = Color.Red;
//                AttendanceStatusLbl.Text = $"{action} failed. Please try again.";
//            }
//        }
//    }
//}



//Working before the checkbox for late and undertime, missing time in/out

//using AForge.Video.DirectShow;
//using OpenCvSharp;
//using OpenCvSharp.Dnn;
//using OpenCvSharp.Extensions;
//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using Microsoft.ML.OnnxRuntime;
//using Microsoft.ML.OnnxRuntime.Tensors;
//using System.Data.SqlClient;

//using OcvSize = OpenCvSharp.Size;

//namespace Siticone_hrms
//{
//    public partial class Facerecognitionkioskmode : Form
//    {
//        // ====== REAL CLOCK ======
//        public DateTime CurrentTime { get; private set; }

//        // ====== Camera / DNN ======
//        private VideoCapture capture;
//        private PictureBox previewBox;
//        private volatile bool isCameraRunning = false;
//        private Task cameraTask;
//        private CancellationTokenSource cameraCts;
//        private Net faceNet;

//        // Face detection smoothing
//        private Rect smoothedFace = new Rect();
//        private bool hasFace = false;

//        // Power save thresholds
//        private readonly int dimThresholdSeconds = 15;
//        private readonly int sleepThresholdSeconds = 30;
//        private readonly int normalDetectionInterval = 5;
//        private readonly int dimDetectionInterval = 30;

//        private DateTime lastFaceTime;
//        private bool isDimMode = false;
//        private bool isSleepMode = false;
//        private bool isWakingUp = false;
//        private int detectionInterval;

//        private double wakeBrightness = 0.3;
//        private int wakeFaceCounter = 0;
//        private DateTime sleepStartTime;

//        // Attendance helpers
//        private Dictionary<int, string> LastAttendanceAction = new Dictionary<int, string>();

//        // Shift settings (updated to match clarified rules)
//        private readonly TimeSpan ShiftStart = new TimeSpan(8, 0, 0);
//        private readonly TimeSpan ShiftEnd = new TimeSpan(17, 0, 0);
//        private readonly TimeSpan EarliestTimeIn = new TimeSpan(7, 0, 0); // changed to 7:00 AM
//        private readonly TimeSpan LatestAllowedTimeIn = new TimeSpan(9, 0, 0); // changed to 9:00 AM
//        private readonly TimeSpan FullDayTimeoutWindowStart = new TimeSpan(15, 0, 0); // 3:00 PM (admin review)
//        private readonly TimeSpan FullDayTimeoutWindowEnd = new TimeSpan(16, 59, 59); // 4:59:59 PM
//        private readonly TimeSpan HalfDayTimeoutWindowStart = new TimeSpan(12, 0, 0); // 12:00 NN
//        private readonly TimeSpan HalfDayTimeoutWindowEnd = new TimeSpan(12, 30, 0); // 12:30 PM

//        private byte[] lastFaceFrameHash = null;
//        private DateTime lastFaceFrameTime = DateTime.MinValue;
//        private readonly int replayCooldownSeconds = 5;
//        private bool timeInCooldownActive = false;
//        private readonly object captureLock = new object();
//        private Bitmap reusablePreviewBitmap = null;
//        private bool isCaptureInProgress = false;
//        private Bitmap previewBitmap;
//        private readonly object previewLock = new object();
//        private volatile bool isRendering = false;

//        // Attendance windows

//        private readonly TimeSpan OnTimeEnd = new TimeSpan(8, 10, 0);  // 8:10 AM
//        private readonly TimeSpan LateStart = new TimeSpan(8, 11, 0);  // 8:11 AM
//        private readonly TimeSpan LateEnd = new TimeSpan(9, 0, 0);  // 9:00 AM

//        private DateTime lastFrameTime = DateTime.MinValue;
//        private const int TargetFrameIntervalMs = 140; // ~7 FPS

//        private const string ConnString =
//            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;Integrated Security=True;Connect Timeout=30";


//        private readonly decimal PenaltyPerMinute = 1.00m;
//        private readonly decimal MissingLogPenalty = 50.00m;

//        public Facerecognitionkioskmode()
//        {
//            InitializeComponent();
//            this.Disposed += Facerecognitionkioskmode_Disposed;


//        }
//        public enum AttendanceAction
//        {
//            TimeIn,        // Employee should Time In
//            TimeOut,       // Employee should Time Out
//            AdminReview,   // Requires admin approval for late or exceptions
//            Block          // Already completed / scanning blocked
//        }

//        public enum AttendanceState
//        {
//            None = 0,

//            // --- Logging states ---
//            NoLog = 1,           // No Time lly timed inIn / No Time Out
//            TimedIn = 2,         // Successfu
//            TimedOut = 3,        // Successfully timed out

//            // --- Attendance results ---
//            Completed = 4,       // Full day completed
//            HalfDay = 5,
//            Undertime = 6,

//            // --- Exception states ---
//            MissingTimeIn = 7,   // Time Out without Time In
//            AdminReview = 8,     // 9:01–10:00 AM window
//            ForVerification = 9,   // ✅ NEW (explicit)
//            Blocked = 10,
//        }

//        private AttendanceAction DecideAttendanceAction(AttendanceState state, TimeSpan now)
//        {
//            // ⏱ Normalize seconds
//            now = new TimeSpan(now.Hours, now.Minutes, 0);

//            TimeSpan latestTimeIn = new TimeSpan(9, 0, 0);   // 9:00 AM
//            TimeSpan adminCutoff = new TimeSpan(10, 0, 0);   // 10:00 AM

//            switch (state)
//            {
//                case AttendanceState.NoLog:

//                    // ✅ Allowed Time In (On-time & Late)
//                    if (now <= latestTimeIn)
//                        return AttendanceAction.TimeIn;

//                    // ⚠️ Admin Approval Window (9:01–10:00)
//                    if (now > latestTimeIn && now <= adminCutoff)
//                        return AttendanceAction.AdminReview;

//                    // ⛔ 10:01 AM onward → Time Out (Admin Approval)
//                    return AttendanceAction.TimeOut;

//                case AttendanceState.TimedIn:
//                    return AttendanceAction.TimeOut;

//                case AttendanceState.Completed:
//                    return AttendanceAction.Block;

//                default:
//                    return AttendanceAction.Block;
//            }
//        }

//        public class EmployeeFaceData
//        {
//            public int EmployeeID { get; set; }
//            public string Name { get; set; }
//            public float[] Embedding { get; set; }
//        }
//        private byte[] ComputeFrameHash(Mat frame)
//        {
//            using (var resized = new Mat())
//            {
//                Cv2.Resize(frame, resized, new OcvSize(64, 64));
//                return resized.ImEncode(".bmp");
//            }
//        }

//        public void SetCurrentTime()
//        {
//            CurrentTime = DateTime.Now;

//        }
//        public void DisplaySystemTime()
//        {
//            Currenttime.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy | hh:mm:ss tt");
//        }
//        private void Facerecognitionkioskmode_Load(object sender, EventArgs e)
//        {
//            StopCamera();
//            faceNet?.Dispose();
//            try
//            {
//                string modelDir = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release";
//                string modelFile = Path.Combine(modelDir, "res10_300x300_ssd_iter_140000_fp16.caffemodel");
//                string configFile = Path.Combine(modelDir, "deploy.prototxt");

//                if (!File.Exists(modelFile) || !File.Exists(configFile))
//                {
//                    MessageBox.Show(
//                        $"❌ DNN model or config file not found!\n\nExpected:\n{modelFile}\n{configFile}",
//                        "Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                faceNet = CvDnn.ReadNetFromCaffe(configFile, modelFile);


//                SetCurrentTime();
//                InitializeRealtimeClock();

//                lastFaceTime = DateTime.Now;
//                sleepStartTime = DateTime.Now;

//                InitializeCameraPreview();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error initializing DNN: " + ex.Message);
//            }
//        }


//        public void InitializeCameraPreview()
//        {
//            if (previewBox == null)
//            {
//                previewBox = new PictureBox
//                {
//                    Dock = DockStyle.Fill,
//                    BackColor = Color.Black,
//                    SizeMode = PictureBoxSizeMode.Zoom
//                };
//                Campanel.Controls.Add(previewBox);
//                Campanel.Controls.SetChildIndex(previewBox, 0);
//            }

//            int cameraIndex = GetCameraIndexByName("eMeet");
//            if (cameraIndex == -1)
//            {
//                MessageBox.Show("eMeet webcam not found. Please connect it first.");
//                return;
//            }

//            StartCamera(cameraIndex);
//        }

//        private int GetCameraIndexByName(string keyword)
//        {
//            var videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
//            for (int i = 0; i < videoDevices.Count; i++)
//            {
//                if (videoDevices[i].Name.ToLower().Contains(keyword.ToLower()))
//                    return i;
//            }
//            return -1;
//        }

//        private void StartCamera(int selectedCameraIndex)
//        {
//            try
//            {
//                StopCamera();

//                capture = new VideoCapture(selectedCameraIndex);
//                if (!capture.IsOpened())
//                {
//                    MessageBox.Show("Unable to open camera. Make sure your eMeet webcam is connected!");
//                    return;
//                }

//                capture.Set(VideoCaptureProperties.FrameWidth, 640);
//                capture.Set(VideoCaptureProperties.FrameHeight, 480);

//                // Request low FPS (actual FPS will be throttled in loop)
//                capture.Set(VideoCaptureProperties.Fps, 10);

//                detectionInterval = normalDetectionInterval;
//                smoothedFace = new Rect();
//                hasFace = false;
//                isDimMode = false;
//                isSleepMode = false;
//                isWakingUp = false;
//                lastFaceTime = DateTime.Now;
//                wakeBrightness = 1.0;
//                wakeFaceCounter = 0;

//                isCameraRunning = true;
//                cameraCts = new CancellationTokenSource();
//                var token = cameraCts.Token;

//                cameraTask = Task.Run(() => CameraLoop(token), token);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error starting camera: " + ex.Message);
//            }
//        }

//        private void CameraLoop(CancellationToken token)
//        {
//            Mat displayFrame = new Mat(); // Declare once outside

//            try
//            {
//                while (!token.IsCancellationRequested && isCameraRunning)
//                {
//                    using (var frame = new Mat())
//                    {
//                        // Safe camera read
//                        lock (captureLock)
//                        {
//                            if (!capture.Read(frame) || frame.Empty())
//                            {
//                                Thread.Sleep(10);
//                                continue;
//                            }
//                        }

//                        Cv2.Flip(frame, frame, FlipMode.Y);

//                        // Dim/Sleep logic
//                        TimeSpan idleTime = DateTime.Now - lastFaceTime;
//                        if (!isDimMode && idleTime.TotalSeconds > dimThresholdSeconds &&
//                            idleTime.TotalSeconds <= sleepThresholdSeconds)
//                        {
//                            isDimMode = true;
//                            isSleepMode = false;
//                            detectionInterval = dimDetectionInterval;
//                        }
//                        else if (isDimMode && idleTime.TotalSeconds <= dimThresholdSeconds)
//                        {
//                            isDimMode = false;
//                            detectionInterval = normalDetectionInterval;
//                        }
//                        else if (!isSleepMode && idleTime.TotalSeconds > sleepThresholdSeconds)
//                        {
//                            isSleepMode = true;
//                            isDimMode = false;
//                            detectionInterval = int.MaxValue;
//                            sleepStartTime = DateTime.Now;
//                        }

//                        // Safe face detection
//                        Rect[] faces = DetectFacesSafely(frame);

//                        if (faces.Length > 0)
//                        {
//                            isSleepMode = false;
//                            isDimMode = false;
//                            detectionInterval = normalDetectionInterval;
//                            lastFaceTime = DateTime.Now;

//                            var largestFace = faces.OrderByDescending(f => f.Width * f.Height).First();
//                            smoothedFace = hasFace
//                                ? new Rect(
//                                    (largestFace.X + smoothedFace.X) / 2,
//                                    (largestFace.Y + smoothedFace.Y) / 2,
//                                    (largestFace.Width + smoothedFace.Width) / 2,
//                                    (largestFace.Height + smoothedFace.Height) / 2)
//                                : largestFace;
//                            hasFace = true;
//                        }
//                        else
//                        {
//                            hasFace = false;
//                        }

//                        // Copy frame into displayFrame (works now)
//                        frame.CopyTo(displayFrame);

//                        if (isSleepMode)
//                        {
//                            displayFrame *= 0.3;
//                            PutCenteredText(displayFrame, "SLEEP MODE");
//                        }
//                        else if (isDimMode)
//                        {
//                            displayFrame *= 0.5;
//                        }

//                        if (hasFace)
//                        {
//                            Cv2.Rectangle(displayFrame, smoothedFace, Scalar.LimeGreen, 3);
//                        }

//                        // Display safely
//                        DisplayFrameForPreview(displayFrame);
//                    }

//                    // FPS control
//                    Thread.Sleep(TargetFrameIntervalMs);
//                }
//            }
//            catch (OutOfMemoryException)
//            {
//                StopCamera();
//            }
//            catch
//            {
//                StopCamera();
//            }

//            finally
//            {
//                displayFrame.Dispose(); // Dispose manually
//            }
//        }



//        private Rect[] DetectFacesSafely(Mat frame)
//        {
//            try
//            {
//                using (Mat blob = CvDnn.BlobFromImage(frame, 1.0,
//                    new OcvSize(300, 300),
//                    new Scalar(104, 177, 123), false, false))
//                {
//                    lock (faceNet)
//                    {
//                        faceNet.SetInput(blob);
//                        using (Mat detections = faceNet.Forward())
//                        {
//                            var faces = new List<Rect>();
//                            for (int i = 0; i < detections.Size(2); i++)
//                            {
//                                float confidence = detections.At<float>(0, 0, i, 2);
//                                if (confidence > 0.5f)
//                                {
//                                    int x1 = (int)(detections.At<float>(0, 0, i, 3) * frame.Width);
//                                    int y1 = (int)(detections.At<float>(0, 0, i, 4) * frame.Height);
//                                    int x2 = (int)(detections.At<float>(0, 0, i, 5) * frame.Width);
//                                    int y2 = (int)(detections.At<float>(0, 0, i, 6) * frame.Height);
//                                    faces.Add(new Rect(x1, y1, x2 - x1, y2 - y1));
//                                }
//                            }
//                            return faces.ToArray();
//                        }
//                    }
//                }
//            }
//            catch
//            {
//                return Array.Empty<Rect>();
//            }
//        }

//        private void DisplayFrameForPreview(Mat frame)
//        {
//            if (previewBox == null || previewBox.IsDisposed)
//                return;

//            Bitmap newBitmap = null;

//            try
//            {
//                // Convert Mat → Bitmap
//                newBitmap = OpenCvSharp.Extensions.BitmapConverter.ToBitmap(frame);

//                previewBox.BeginInvoke((Action)(() =>
//                {
//                    // 🔥 CRITICAL FIX: dispose previous image
//                    var oldImage = previewBox.Image;
//                    previewBox.Image = newBitmap;

//                    oldImage?.Dispose();
//                }));
//            }
//            catch
//            {
//                newBitmap?.Dispose();
//            }
//        }





//        private void PutCenteredText(Mat mat, string text)
//        {
//            Cv2.PutText(mat, text,
//                new OpenCvSharp.Point(mat.Width / 4, mat.Height / 2),
//                HersheyFonts.HersheySimplex, 1.2, Scalar.Red, 3);
//        }

//        private void Facerecognitionkioskmode_Disposed(object sender, EventArgs e)
//        {
//            StopCamera();
//            faceNet?.Dispose();
//        }

//        private void StopCamera()
//        {
//            try
//            {
//                isCameraRunning = false;

//                cameraCts?.Cancel();

//                if (cameraTask != null && !cameraTask.IsCompleted)
//                {
//                    cameraTask.Wait(200);
//                }

//                if (capture != null)
//                {
//                    capture.Release();
//                    capture.Dispose();
//                    capture = null;
//                }

//                lock (previewLock)
//                {
//                    previewBitmap?.Dispose();
//                    previewBitmap = null;
//                }

//                if (previewBox != null && previewBox.IsHandleCreated)
//                {
//                    previewBox.BeginInvoke((Action)(() =>
//                    {
//                        previewBox.Image = null;
//                    }));
//                }
//            }
//            catch
//            {
//                // swallow
//            }
//        }




//        private void InitializeRealtimeClock()
//        {
//            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 1000 };
//            timer.Tick += (s, e) => DisplaySystemTime();
//            timer.Start();
//        }

//        private void AdminAccess_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            using (AdminLoginForm loginForm = new AdminLoginForm())
//            {
//                loginForm.ShowDialog(); // Opens the login form as modal
//            }

//            // After login form closes, check the static properties
//            if (AdminLoginForm.IsAuthenticated &&
//                (AdminLoginForm.LoggedInRole == "SuperAdmin" || AdminLoginForm.LoggedInRole == "Admin"))
//            {
//                // Open HRMS Form1 without closing Facerecognitionkioskmode
//                JeffnJessHRMgmtSystem hrms = new JeffnJessHRMgmtSystem();
//                hrms.Show();
//            }
//            else
//            {
//                MessageBox.Show(
//                    "Super Admin verification failed. Access denied.",
//                    "Unauthorized Access",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Warning
//                );
//            }
//        }



//        protected override void OnFormClosing(FormClosingEventArgs e)
//        {
//            StopCamera();
//            base.OnFormClosing(e);
//        }


//        private void Campanel_Paint(object sender, PaintEventArgs e) { }
//        private void Currenttimelabel_Click(object sender, EventArgs e) { }


//        private async void CapturefaceBtn_Click(object sender, EventArgs e)
//        {
//            if (isCaptureInProgress) return;

//            isCaptureInProgress = true;
//            CapturefaceBtn.Enabled = false;

//            try
//            {
//                if (capture == null || !capture.IsOpened())
//                {
//                    MessageBox.Show("Camera not initialized.", "Error");
//                    return;
//                }

//                using (Mat frame = new Mat())
//                {
//                    lock (captureLock)
//                    {
//                        if (!capture.Read(frame) || frame.Empty())
//                        {
//                            MessageBox.Show("No camera frame detected.", "Camera Error");
//                            return;
//                        }
//                    }

//                    Cv2.Flip(frame, frame, FlipMode.Y);


//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error: " + ex.Message);
//            }
//            finally
//            {
//                await Task.Delay(5000); // ⏱ cooldown
//                CapturefaceBtn.Enabled = true;
//                isCaptureInProgress = false;
//            }
//        }




//        private float[] GenerateEmbedding(Mat faceImage)
//        {
//            try
//            {

//                Cv2.Resize(faceImage, faceImage, new OpenCvSharp.Size(112, 112));

//                var blob = new float[1 * 3 * 112 * 112];
//                int index = 0;
//                for (int y = 0; y < 112; y++)
//                {
//                    for (int x = 0; x < 112; x++)
//                    {
//                        var color = faceImage.At<Vec3b>(y, x);
//                        blob[index++] = color[2] / 255.0f; // R
//                        blob[index++] = color[1] / 255.0f; // G
//                        blob[index++] = color[0] / 255.0f; // B
//                    }
//                }

//                var inputTensor = new DenseTensor<float>(blob, new[] { 1, 3, 112, 112 });

//                string modelPath = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release\w600k_mbf.onnx";
//                using (var session = new InferenceSession(modelPath))
//                {
//                    var inputs = new List<NamedOnnxValue>
//                            {
//                                NamedOnnxValue.CreateFromTensor("input.1", inputTensor)
//                            };

//                    using (var results = session.Run(inputs))
//                    {
//                        var embedding = results.First().AsEnumerable<float>().ToArray();
//                        return embedding;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Embedding generation failed: " + ex.Message);
//                return null;
//            }
//        }

//        private float CosineSimilarity(float[] v1, float[] v2)
//        {
//            float dot = 0f, mag1 = 0f, mag2 = 0f;
//            int len = Math.Min(v1.Length, v2.Length);
//            for (int i = 0; i < len; i++)
//            {
//                dot += v1[i] * v2[i];
//                mag1 += v1[i] * v1[i];
//                mag2 += v2[i] * v2[i];
//            }
//            double denom = Math.Sqrt(mag1) * Math.Sqrt(mag2);
//            if (denom <= 1e-12) return 0f;
//            return (float)(dot / denom);
//        }

//        private List<EmployeeFaceData> LoadAllEmployeeEmbeddings()
//        {
//            var list = new List<EmployeeFaceData>();

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(ConnString))
//                {
//                    conn.Open();
//                    string query = "SELECT EmployeeID, FullName, FaceEmbedding FROM Employees WHERE FaceEmbedding IS NOT NULL";
//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    using (SqlDataReader reader = cmd.ExecuteReader())
//                    {
//                        while (reader.Read())
//                        {
//                            int id = reader.GetInt32(0);
//                            string name = reader.GetString(1);
//                            byte[] bytes = (byte[])reader["FaceEmbedding"];

//                            // Assuming float32 embeddings stored raw
//                            float[] embedding = new float[bytes.Length / 4];
//                            Buffer.BlockCopy(bytes, 0, embedding, 0, bytes.Length);

//                            list.Add(new EmployeeFaceData
//                            {
//                                EmployeeID = id,
//                                Name = name,
//                                Embedding = embedding
//                            });
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Database error: " + ex.Message);
//            }

//            return list;
//        }



//        private static readonly Dictionary<int, DateTime> LastScan = new Dictionary<int, DateTime>();

//        private bool RecordAttendance(int employeeID, string action, out string failReason)
//        {
//            failReason = string.Empty;
//            DateTime now = DateTime.Now;
//            DateTime today = now.Date;

//            TimeSpan shiftStart = new TimeSpan(8, 0, 0);
//            TimeSpan shiftEnd = new TimeSpan(17, 0, 0);
//            TimeSpan lunchStart = new TimeSpan(12, 0, 0);
//            TimeSpan lunchEnd = new TimeSpan(13, 0, 0);

//            // ======================
//            // DUPLICATE SCAN GUARD
//            // ======================
//            if (LastScan.TryGetValue(employeeID, out DateTime last) &&
//                (now - last).TotalSeconds < 30)
//            {
//                failReason = "Duplicate scan prevented. Please wait before scanning again.";
//                return false;
//            }

//            LastScan[employeeID] = now;

//            bool attendanceRecorded = false; // Flag

//            using (SqlConnection conn = new SqlConnection(ConnString))
//            {
//                conn.Open();

//                DateTime? timeIn = null;
//                DateTime? timeOut = null;
//                bool recordExists = false;

//                string check = @"SELECT TimeIn, TimeOut 
//                         FROM Attendance
//                         WHERE EmployeeID=@id AND AttendanceDate=@d";

//                using (SqlCommand c = new SqlCommand(check, conn))
//                {
//                    c.Parameters.AddWithValue("@id", employeeID);
//                    c.Parameters.AddWithValue("@d", today);

//                    using (var r = c.ExecuteReader())
//                    {
//                        if (r.Read())
//                        {
//                            recordExists = true;
//                            if (!r.IsDBNull(0)) timeIn = r.GetDateTime(0);
//                            if (!r.IsDBNull(1)) timeOut = r.GetDateTime(1);
//                        }
//                    }
//                }

//                // ======================
//                // TIME IN
//                // ======================
//                if (action == "Time In")
//                {
//                    if (timeIn != null)
//                    {
//                        failReason = "Already timed in.";
//                        return false;
//                    }

//                    string status = now.TimeOfDay <= shiftStart ? "Present" : "Late";
//                    string remarks = status == "Present"
//                        ? "On time"
//                        : $"Late by {(now.TimeOfDay - shiftStart).Minutes} min/s";

//                    if (recordExists)
//                    {
//                        string update = @"UPDATE Attendance
//                                  SET TimeIn=@t, Status=@s, Remarks=@r
//                                  WHERE EmployeeID=@id AND AttendanceDate=@d";
//                        using (SqlCommand cmd = new SqlCommand(update, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@t", now);
//                            cmd.Parameters.AddWithValue("@s", status);
//                            cmd.Parameters.AddWithValue("@r", remarks);
//                            cmd.Parameters.AddWithValue("@id", employeeID);
//                            cmd.Parameters.AddWithValue("@d", today);
//                            cmd.ExecuteNonQuery();
//                        }
//                    }
//                    else
//                    {
//                        string insert = @"INSERT INTO Attendance
//                                  (EmployeeID, AttendanceDate, TimeIn, Status, Remarks)
//                                  VALUES (@id, @d, @t, @s, @r)";
//                        using (SqlCommand cmd = new SqlCommand(insert, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@id", employeeID);
//                            cmd.Parameters.AddWithValue("@d", today);
//                            cmd.Parameters.AddWithValue("@t", now);
//                            cmd.Parameters.AddWithValue("@s", status);
//                            cmd.Parameters.AddWithValue("@r", remarks);
//                            cmd.ExecuteNonQuery();
//                        }
//                    }

//                    attendanceRecorded = true;
//                }
//                // ======================
//                // TIME OUT
//                // ======================
//                else if (action == "Time Out")
//                {
//                    if (timeOut != null)
//                    {
//                        failReason = "Already timed out.";
//                        return false;
//                    }

//                    if (timeIn == null)
//                    {
//                        string status = "Admin Verification Required";
//                        string remarks = "Missing Time In – For Verification";

//                        if (recordExists)
//                        {
//                            string update = @"UPDATE Attendance
//                                      SET TimeOut=@t, Status=@s, Remarks=@r
//                                      WHERE EmployeeID=@id AND AttendanceDate=@d";
//                            using (SqlCommand cmd = new SqlCommand(update, conn))
//                            {
//                                cmd.Parameters.AddWithValue("@t", now);
//                                cmd.Parameters.AddWithValue("@s", status);
//                                cmd.Parameters.AddWithValue("@r", remarks);
//                                cmd.Parameters.AddWithValue("@id", employeeID);
//                                cmd.Parameters.AddWithValue("@d", today);
//                                cmd.ExecuteNonQuery();
//                            }
//                        }
//                        else
//                        {
//                            string insert = @"INSERT INTO Attendance
//                                      (EmployeeID, AttendanceDate, TimeOut, Status, Remarks)
//                                      VALUES (@id, @d, @t, @s, @r)";
//                            using (SqlCommand cmd = new SqlCommand(insert, conn))
//                            {
//                                cmd.Parameters.AddWithValue("@id", employeeID);
//                                cmd.Parameters.AddWithValue("@d", today);
//                                cmd.Parameters.AddWithValue("@t", now);
//                                cmd.Parameters.AddWithValue("@s", status);
//                                cmd.Parameters.AddWithValue("@r", remarks);
//                                cmd.ExecuteNonQuery();
//                            }
//                        }

//                        failReason = "Time-out recorded, requires admin verification.";
//                        return false;
//                    }
//                    else
//                    {
//                        var (statusFinal, remarksFinal, totalHours) =
//                            ComputeAttendanceStatus(timeIn, now, shiftStart, shiftEnd, lunchStart, lunchEnd);

//                        string updateOut = @"UPDATE Attendance
//                                     SET TimeOut=@o, Status=@s, TotalHoursWorked=@h, Remarks=@r
//                                     WHERE EmployeeID=@id AND AttendanceDate=@d";

//                        using (SqlCommand cmd = new SqlCommand(updateOut, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@o", now);
//                            cmd.Parameters.AddWithValue("@s", statusFinal);
//                            cmd.Parameters.AddWithValue("@h", totalHours);
//                            cmd.Parameters.AddWithValue("@r", remarksFinal);
//                            cmd.Parameters.AddWithValue("@id", employeeID);
//                            cmd.Parameters.AddWithValue("@d", today);
//                            cmd.ExecuteNonQuery();
//                        }

//                        attendanceRecorded = true;
//                    }
//                }
//            }

//            return attendanceRecorded;
//        }


//        // Updated ComputeAttendanceStatus with total hours calculation (shift 8-5, 1h lunch, no early/OT)
//        private (string status, string remarks, double totalHoursWorked) ComputeAttendanceStatus(
//            DateTime? timeIn, DateTime? timeOut, TimeSpan shiftStart, TimeSpan shiftEnd, TimeSpan lunchStart, TimeSpan lunchEnd)
//        {
//            if (!timeIn.HasValue && !timeOut.HasValue)
//                return ("Absent", "No Time In/Out recorded", 0);

//            if (!timeIn.HasValue && timeOut.HasValue)
//                return ("Admin Verification Required", "Missing Time In – For Verification", 0);

//            if (timeIn.HasValue && !timeOut.HasValue)
//                return ("Admin Verification Required", "Missing Time Out – For Verification", 0);

//            // Adjust timeIn and timeOut to shift boundaries
//            DateTime adjustedTimeIn = timeIn.Value < timeIn.Value.Date + shiftStart ? timeIn.Value.Date + shiftStart : timeIn.Value;
//            DateTime adjustedTimeOut = timeOut.Value > timeOut.Value.Date + shiftEnd ? timeOut.Value.Date + shiftEnd : timeOut.Value;

//            // Calculate worked hours
//            double hoursWorked = (adjustedTimeOut - adjustedTimeIn).TotalHours;

//            // Deduct lunch if applicable
//            if (adjustedTimeIn.TimeOfDay < lunchStart && adjustedTimeOut.TimeOfDay > lunchEnd)
//            {
//                hoursWorked -= 1;
//            }

//            hoursWorked = Math.Max(0, hoursWorked);

//            // Status and remarks
//            bool isLate = timeIn.Value.TimeOfDay > shiftStart;
//            bool isUndertime = timeOut.Value.TimeOfDay < shiftEnd;

//            bool isHalfDay = hoursWorked < 4;

//            if (!isLate && !isUndertime && hoursWorked >= 7)
//                return ("Present", "On time / Full Day – Completed 8 hours", hoursWorked);

//            if (isLate && !isUndertime && hoursWorked >= 7)
//            {
//                TimeSpan lateBy = timeIn.Value.TimeOfDay - shiftStart;
//                return ("Late", $"Late by {lateBy.Hours} hr/s {lateBy.Minutes} min/s", hoursWorked);
//            }

//            if (!isLate && isUndertime && hoursWorked >= 4)
//            {
//                TimeSpan undertimeBy = shiftEnd - timeOut.Value.TimeOfDay;
//                return ("Present / Undertime", $"Undertime by {undertimeBy.Hours} hr/s {undertimeBy.Minutes} min/s", hoursWorked);
//            }

//            if (isLate && isUndertime && hoursWorked >= 4)
//            {
//                TimeSpan lateBy = timeIn.Value.TimeOfDay - shiftStart;
//                TimeSpan undertimeBy = shiftEnd - timeOut.Value.TimeOfDay;
//                return ("Late / Undertime", $"Late by {lateBy.Minutes} min/s, Undertime by {undertimeBy.Hours} hr/s {undertimeBy.Minutes} min/s", hoursWorked);
//            }

//            if (isHalfDay && !isLate)
//                return ("Half-Day – Admin Adjustment Required", $"Half-Day – Worked {Math.Round(hoursWorked, 2)} hrs", hoursWorked);

//            if (isHalfDay && isLate)
//            {
//                TimeSpan lateBy = timeIn.Value.TimeOfDay - shiftStart;
//                return ("Half-Day – Admin Adjustment Required", $"Late by {lateBy.Minutes} min/s, Half-Day – Worked {Math.Round(hoursWorked, 2)} hrs", hoursWorked);
//            }

//            return ("Present", "Attendance recorded", hoursWorked);
//        }


//        private DateTime? PromptForManualTimeIn()
//        {
//            using (Form prompt = new Form())
//            {
//                prompt.Width = 350;
//                prompt.Height = 180;
//                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
//                prompt.Text = "Manual Time In";
//                prompt.StartPosition = FormStartPosition.CenterParent;

//                Label textLabel = new Label() { Left = 10, Top = 20, Text = "Enter Time In (HH:mm) for today:" };
//                TextBox inputBox = new TextBox() { Left = 10, Top = 50, Width = 300 };
//                inputBox.Text = DateTime.Now.ToString("HH:mm");

//                Button confirmation = new Button() { Text = "OK", Left = 160, Width = 70, Top = 90, DialogResult = DialogResult.OK };
//                Button cancel = new Button() { Text = "Cancel", Left = 240, Width = 70, Top = 90, DialogResult = DialogResult.Cancel };

//                prompt.Controls.Add(textLabel);
//                prompt.Controls.Add(inputBox);
//                prompt.Controls.Add(confirmation);
//                prompt.Controls.Add(cancel);
//                prompt.AcceptButton = confirmation;
//                prompt.CancelButton = cancel;

//                if (prompt.ShowDialog() == DialogResult.OK)
//                {
//                    if (TimeSpan.TryParse(inputBox.Text, out TimeSpan t))
//                    {
//                        DateTime today = DateTime.Now.Date + t;
//                        return today;
//                    }
//                    else
//                    {
//                        MessageBox.Show("Invalid time format. Please use HH:mm.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                        return null;
//                    }
//                }
//                else
//                {
//                    return null;
//                }
//            }
//        }
//        private void UpdateStatusLabel(bool success, string action, string attendanceStatus)
//        {
//            if (success)
//            {
//                AttendanceStatusLbl.ForeColor = Color.Green;
//                AttendanceStatusLbl.Text = $"{action} recorded successfully! Status: {attendanceStatus}";
//            }
//            else
//            {
//                AttendanceStatusLbl.ForeColor = Color.Red;
//                AttendanceStatusLbl.Text = $"{action} failed. Please try again.";
//            }
//        }
//    }
//}




//using AForge.Video.DirectShow;
//using OpenCvSharp;
//using OpenCvSharp.Dnn;
//using OpenCvSharp.Extensions;
//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using Microsoft.ML.OnnxRuntime;
//using Microsoft.ML.OnnxRuntime.Tensors;
//using System.Data.SqlClient;

//using OcvSize = OpenCvSharp.Size;

//namespace Siticone_hrms
//{
//    public partial class Facerecognitionkioskmode : Form
//    {
//        // ====== REAL CLOCK ======
//        public DateTime CurrentTime { get; private set; }

//        // ====== Camera / DNN ======
//        private VideoCapture capture;
//        private PictureBox previewBox;
//        private volatile bool isCameraRunning = false;
//        private Task cameraTask;
//        private CancellationTokenSource cameraCts;
//        private Net faceNet;

//        // Face detection smoothing
//        private Rect smoothedFace = new Rect();
//        private bool hasFace = false;

//        // Power save thresholds
//        private readonly int dimThresholdSeconds = 15;
//        private readonly int sleepThresholdSeconds = 30;
//        private readonly int normalDetectionInterval = 5;
//        private readonly int dimDetectionInterval = 30;

//        private DateTime lastFaceTime;
//        private bool isDimMode = false;
//        private bool isSleepMode = false;
//        private bool isWakingUp = false;
//        private int detectionInterval;

//        private double wakeBrightness = 0.3;
//        private int wakeFaceCounter = 0;
//        private DateTime sleepStartTime;

//        // Attendance helpers
//        private Dictionary<int, string> LastAttendanceAction = new Dictionary<int, string>();

//        // Shift settings (updated to match clarified rules)
//        private readonly TimeSpan ShiftStart = new TimeSpan(8, 0, 0);
//        private readonly TimeSpan ShiftEnd = new TimeSpan(17, 0, 0);
//        private readonly TimeSpan EarliestTimeIn = new TimeSpan(7, 0, 0); // changed to 7:00 AM
//        private readonly TimeSpan LatestAllowedTimeIn = new TimeSpan(9, 0, 0); // changed to 9:00 AM
//        private readonly TimeSpan FullDayTimeoutWindowStart = new TimeSpan(15, 0, 0); // 3:00 PM (admin review)
//        private readonly TimeSpan FullDayTimeoutWindowEnd = new TimeSpan(16, 59, 59); // 4:59:59 PM
//        private readonly TimeSpan HalfDayTimeoutWindowStart = new TimeSpan(12, 0, 0); // 12:00 NN
//        private readonly TimeSpan HalfDayTimeoutWindowEnd = new TimeSpan(12, 30, 0); // 12:30 PM

//        private byte[] lastFaceFrameHash = null;
//        private DateTime lastFaceFrameTime = DateTime.MinValue;
//        private readonly int replayCooldownSeconds = 5;
//        private bool timeInCooldownActive = false;
//        private readonly object captureLock = new object();
//        private Bitmap reusablePreviewBitmap = null;
//        private bool isCaptureInProgress = false;
//        private Bitmap previewBitmap;
//        private readonly object previewLock = new object();
//        private volatile bool isRendering = false;

//        // Attendance windows

//        private readonly TimeSpan OnTimeEnd = new TimeSpan(8, 10, 0);  // 8:10 AM
//        private readonly TimeSpan LateStart = new TimeSpan(8, 11, 0);  // 8:11 AM
//        private readonly TimeSpan LateEnd = new TimeSpan(9, 0, 0);  // 9:00 AM

//        private DateTime lastFrameTime = DateTime.MinValue;
//        private const int TargetFrameIntervalMs = 140; // ~7 FPS

//        private const string ConnString =
//            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;Integrated Security=True;Connect Timeout=30";


//        private readonly decimal PenaltyPerMinute = 1.00m;
//        private readonly decimal MissingLogPenalty = 50.00m;

//        public Facerecognitionkioskmode()
//        {
//            InitializeComponent();
//            this.Disposed += Facerecognitionkioskmode_Disposed;


//        }
//        public enum AttendanceAction
//        {
//            TimeIn,        // Employee should Time In
//            TimeOut,       // Employee should Time Out
//            AdminReview,   // Requires admin approval for late or exceptions
//            Block          // Already completed / scanning blocked
//        }

//        public enum AttendanceState
//        {
//            None = 0,

//            // --- Logging states ---
//            NoLog = 1,           // No Time lly timed inIn / No Time Out
//            TimedIn = 2,         // Successfu
//            TimedOut = 3,        // Successfully timed out

//            // --- Attendance results ---
//            Completed = 4,       // Full day completed
//            HalfDay = 5,
//            Undertime = 6,

//            // --- Exception states ---
//            MissingTimeIn = 7,   // Time Out without Time In
//            AdminReview = 8,     // 9:01–10:00 AM window
//            ForVerification = 9,   // ✅ NEW (explicit)
//            Blocked = 10,
//        }

//        private AttendanceAction DecideAttendanceAction(AttendanceState state, TimeSpan now)
//        {
//            // ⏱ Normalize seconds
//            now = new TimeSpan(now.Hours, now.Minutes, 0);

//            TimeSpan latestTimeIn = new TimeSpan(9, 0, 0);   // 9:00 AM
//            TimeSpan adminCutoff = new TimeSpan(10, 0, 0);   // 10:00 AM

//            switch (state)
//            {
//                case AttendanceState.NoLog:

//                    // ✅ Allowed Time In (On-time & Late)
//                    if (now <= latestTimeIn)
//                        return AttendanceAction.TimeIn;

//                    // ⚠️ Admin Approval Window (9:01–10:00)
//                    if (now > latestTimeIn && now <= adminCutoff)
//                        return AttendanceAction.AdminReview;

//                    // ⛔ 10:01 AM onward → Time Out (Admin Approval)
//                    return AttendanceAction.TimeOut;

//                case AttendanceState.TimedIn:
//                    return AttendanceAction.TimeOut;

//                case AttendanceState.Completed:
//                    return AttendanceAction.Block;

//                default:
//                    return AttendanceAction.Block;
//            }
//        }

//        public class EmployeeFaceData
//        {
//            public int EmployeeID { get; set; }
//            public string Name { get; set; }
//            public float[] Embedding { get; set; }
//        }
//        private byte[] ComputeFrameHash(Mat frame)
//        {
//            using (var resized = new Mat())
//            {
//                Cv2.Resize(frame, resized, new OcvSize(64, 64));
//                return resized.ImEncode(".bmp");
//            }
//        }

//        public void SetCurrentTime()
//        {
//            CurrentTime = DateTime.Now;

//        }
//        public void DisplaySystemTime()
//        {
//            Currenttime.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy | hh:mm:ss tt");
//        }
//        private void Facerecognitionkioskmode_Load(object sender, EventArgs e)
//        {
//            StopCamera();
//            faceNet?.Dispose();
//            try
//            {
//                string modelDir = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release";
//                string modelFile = Path.Combine(modelDir, "res10_300x300_ssd_iter_140000_fp16.caffemodel");
//                string configFile = Path.Combine(modelDir, "deploy.prototxt");

//                if (!File.Exists(modelFile) || !File.Exists(configFile))
//                {
//                    MessageBox.Show(
//                        $"❌ DNN model or config file not found!\n\nExpected:\n{modelFile}\n{configFile}",
//                        "Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                faceNet = CvDnn.ReadNetFromCaffe(configFile, modelFile);


//                SetCurrentTime();
//                InitializeRealtimeClock();

//                lastFaceTime = DateTime.Now;
//                sleepStartTime = DateTime.Now;

//                InitializeCameraPreview();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error initializing DNN: " + ex.Message);
//            }
//        }


//        public void InitializeCameraPreview()
//        {
//            if (previewBox == null)
//            {
//                previewBox = new PictureBox
//                {
//                    Dock = DockStyle.Fill,
//                    BackColor = Color.Black,
//                    SizeMode = PictureBoxSizeMode.StretchImage
//                };
//                Campanel.Controls.Add(previewBox);
//                Campanel.Controls.SetChildIndex(previewBox, 0);
//            }

//            int cameraIndex = GetCameraIndexByName("eMeet");
//            if (cameraIndex == -1)
//            {
//                MessageBox.Show("eMeet webcam not found. Please connect it first.");
//                return;
//            }

//            StartCamera(cameraIndex);
//        }

//        private int GetCameraIndexByName(string keyword)
//        {
//            var videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
//            for (int i = 0; i < videoDevices.Count; i++)
//            {
//                if (videoDevices[i].Name.ToLower().Contains(keyword.ToLower()))
//                    return i;
//            }
//            return -1;
//        }

//        private void StartCamera(int selectedCameraIndex)
//        {
//            try
//            {
//                StopCamera();

//                capture = new VideoCapture(selectedCameraIndex);
//                if (!capture.IsOpened())
//                {
//                    MessageBox.Show("Unable to open camera. Make sure your eMeet webcam is connected!");
//                    return;
//                }

//                capture.Set(VideoCaptureProperties.FrameWidth, 640);
//                capture.Set(VideoCaptureProperties.FrameHeight, 480);

//                // Request low FPS (actual FPS will be throttled in loop)
//                capture.Set(VideoCaptureProperties.Fps, 10);

//                detectionInterval = normalDetectionInterval;
//                smoothedFace = new Rect();
//                hasFace = false;
//                isDimMode = false;
//                isSleepMode = false;
//                isWakingUp = false;
//                lastFaceTime = DateTime.Now;
//                wakeBrightness = 1.0;
//                wakeFaceCounter = 0;

//                isCameraRunning = true;
//                cameraCts = new CancellationTokenSource();
//                var token = cameraCts.Token;

//                cameraTask = Task.Run(() => CameraLoop(token), token);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error starting camera: " + ex.Message);
//            }
//        }

//        private void CameraLoop(CancellationToken token)
//        {
//            Mat frame = new Mat();
//            Mat displayFrame = new Mat();
//            int frameCounter = 0;

//            try
//            {
//                while (!token.IsCancellationRequested && isCameraRunning)
//                {
//                    // 🔥 Read frame safely
//                    bool success;
//                    lock (captureLock)
//                    {
//                        success = capture.Read(frame);
//                    }

//                    if (!success || frame.Empty())
//                    {
//                        Thread.Sleep(10);
//                        continue;
//                    }

//                    Cv2.Flip(frame, frame, FlipMode.Y);

//                    // 🔥 THROTTLE FACE DETECTION (every 5 frames = ~0.7 seconds)
//                    frameCounter++;
//                    bool shouldDetectFace = frameCounter % 5 == 0;

//                    if (shouldDetectFace)
//                    {
//                        // Power management logic
//                        TimeSpan idleTime = DateTime.Now - lastFaceTime;

//                        if (!isDimMode && idleTime.TotalSeconds > dimThresholdSeconds &&
//                            idleTime.TotalSeconds <= sleepThresholdSeconds)
//                        {
//                            isDimMode = true;
//                            isSleepMode = false;
//                        }
//                        else if (isDimMode && idleTime.TotalSeconds <= dimThresholdSeconds)
//                        {
//                            isDimMode = false;
//                        }
//                        else if (!isSleepMode && idleTime.TotalSeconds > sleepThresholdSeconds)
//                        {
//                            isSleepMode = true;
//                            isDimMode = false;
//                            sleepStartTime = DateTime.Now;
//                        }

//                        // Face detection
//                        Rect[] faces = DetectFacesSafely(frame);

//                        if (faces.Length > 0)
//                        {
//                            isSleepMode = false;
//                            isDimMode = false;
//                            lastFaceTime = DateTime.Now;

//                            var largestFace = faces.OrderByDescending(f => f.Width * f.Height).First();

//                            // Smooth face rectangle
//                            smoothedFace = hasFace
//                                ? new Rect(
//                                    (largestFace.X + smoothedFace.X) / 2,
//                                    (largestFace.Y + smoothedFace.Y) / 2,
//                                    (largestFace.Width + smoothedFace.Width) / 2,
//                                    (largestFace.Height + smoothedFace.Height) / 2)
//                                : largestFace;
//                            hasFace = true;
//                        }
//                        else
//                        {
//                            hasFace = false;
//                        }
//                    }

//                    // 🔥 PREPARE DISPLAY FRAME
//                    frame.CopyTo(displayFrame);

//                    // Apply visual effects
//                    if (isSleepMode)
//                    {
//                        displayFrame *= 0.3;
//                        PutCenteredText(displayFrame, "SLEEP MODE");
//                    }
//                    else if (isDimMode)
//                    {
//                        displayFrame *= 0.5;
//                    }

//                    // Draw face rectangle
//                    if (hasFace)
//                    {
//                        Cv2.Rectangle(displayFrame, smoothedFace, Scalar.LimeGreen, 3);
//                    }

//                    // 🔥 DISPLAY FRAME (optimized)
//                    DisplayFrameForPreview(displayFrame);

//                    // 🔥 FPS CONTROL (~7 FPS)
//                    Thread.Sleep(TargetFrameIntervalMs);
//                }
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine("Camera loop error: " + ex.Message);
//            }
//            finally
//            {
//                frame?.Dispose();
//                displayFrame?.Dispose();
//            }
//        }
//        private Rect[] DetectFacesSafely(Mat frame)
//        {
//            try
//            {
//                using (Mat blob = CvDnn.BlobFromImage(frame, 1.0,
//                    new OcvSize(300, 300),
//                    new Scalar(104, 177, 123), false, false))
//                {
//                    lock (faceNet)
//                    {
//                        faceNet.SetInput(blob);
//                        using (Mat detections = faceNet.Forward())
//                        {
//                            var faces = new List<Rect>();
//                            for (int i = 0; i < detections.Size(2); i++)
//                            {
//                                float confidence = detections.At<float>(0, 0, i, 2);
//                                if (confidence > 0.5f)
//                                {
//                                    int x1 = (int)(detections.At<float>(0, 0, i, 3) * frame.Width);
//                                    int y1 = (int)(detections.At<float>(0, 0, i, 4) * frame.Height);
//                                    int x2 = (int)(detections.At<float>(0, 0, i, 5) * frame.Width);
//                                    int y2 = (int)(detections.At<float>(0, 0, i, 6) * frame.Height);
//                                    faces.Add(new Rect(x1, y1, x2 - x1, y2 - y1));
//                                }
//                            }
//                            return faces.ToArray();
//                        }
//                    }
//                }
//            }
//            catch
//            {
//                return Array.Empty<Rect>();
//            }
//        }

//        private void DisplayFrameForPreview(Mat frame)
//        {
//            if (previewBox == null || previewBox.IsDisposed)
//                return;

//            try
//            {
//                // Convert once
//                Bitmap newBitmap = BitmapConverter.ToBitmap(frame);

//                // Update UI thread
//                if (previewBox.InvokeRequired)
//                {
//                    previewBox.BeginInvoke((Action)(() =>
//                    {
//                        var oldImage = previewBox.Image;
//                        previewBox.Image = newBitmap;
//                        oldImage?.Dispose();  // ✅ Dispose old image
//                    }));
//                }
//                else
//                {
//                    var oldImage = previewBox.Image;
//                    previewBox.Image = newBitmap;
//                    oldImage?.Dispose();
//                }
//            }
//            catch
//            {
//                // Silent fail
//            }
//        }
//        private void PutCenteredText(Mat mat, string text)
//        {
//            Cv2.PutText(mat, text,
//                new OpenCvSharp.Point(mat.Width / 4, mat.Height / 2),
//                HersheyFonts.HersheySimplex, 1.2, Scalar.Red, 3);
//        }

//        private void Facerecognitionkioskmode_Disposed(object sender, EventArgs e)
//        {
//            StopCamera();
//            faceNet?.Dispose();
//        }

//        private void StopCamera()
//        {
//            try
//            {
//                isCameraRunning = false;

//                cameraCts?.Cancel();

//                if (cameraTask != null && !cameraTask.IsCompleted)
//                {
//                    cameraTask.Wait(200);
//                }

//                if (capture != null)
//                {
//                    capture.Release();
//                    capture.Dispose();
//                    capture = null;
//                }

//                lock (previewLock)
//                {
//                    previewBitmap?.Dispose();
//                    previewBitmap = null;
//                }

//                if (previewBox != null && previewBox.IsHandleCreated)
//                {
//                    previewBox.BeginInvoke((Action)(() =>
//                    {
//                        previewBox.Image = null;
//                    }));
//                }
//            }
//            catch
//            {
//                // swallow
//            }
//        }
//        private void InitializeRealtimeClock()
//        {
//            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 1000 };
//            timer.Tick += (s, e) => DisplaySystemTime();
//            timer.Start();
//        }
//        private void AdminAccess_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            using (AdminLoginForm loginForm = new AdminLoginForm())
//            {
//                DialogResult result = loginForm.ShowDialog(); // Opens the login form as modal

//                // After login form closes, check authentication
//                if (result == DialogResult.OK && AdminLoginForm.IsAuthenticated)
//                {
//                    if (AdminLoginForm.LoggedInRole == "Owner" ||
//                        AdminLoginForm.LoggedInRole == "SuperAdmin" ||
//                        AdminLoginForm.LoggedInRole == "Admin")
//                    {
//                        try
//                        {
//                            Siticone_hrms.Helpers.AuditLogger.LogEvent(
//                                "Admin Access",
//                                $"{AdminLoginForm.LoggedInRole} accessed HRMS from kiosk",
//                                AdminLoginForm.LoggedInEmail,
//                                true);
//                        }
//                        catch {  }


//                        JeffnJessHRMgmtSystem hrms = new JeffnJessHRMgmtSystem();
//                        hrms.Show();


//                    }
//                    else
//                    {
//                        MessageBox.Show(
//                            $"Access denied.\n\n" +
//                            $"Your role: {AdminLoginForm.LoggedInRole}\n" +
//                            $"Required: Owner, SuperAdmin, or Admin",
//                            "Unauthorized Access",
//                            MessageBoxButtons.OK,
//                            MessageBoxIcon.Warning
//                        );                      
//                        try
//                        {
//                            Siticone_hrms.Helpers.AuditLogger.LogEvent(
//                                "Access Denied",
//                                $"User with role '{AdminLoginForm.LoggedInRole}' attempted admin access",
//                                AdminLoginForm.LoggedInEmail,
//                                false);
//                        }
//                        catch { /* Silent fail */ }
//                    }
//                }
//                else
//                {
//                    // Login was cancelled or failed authentication
//                    if (result == DialogResult.Cancel)
//                    {
//                        // User cancelled - no message needed
//                        return;
//                    }
//                    else
//                    {
//                        MessageBox.Show(
//                            "Authentication failed or was cancelled.",
//                            "Access Denied",
//                            MessageBoxButtons.OK,
//                            MessageBoxIcon.Information
//                        );
//                    }
//                }
//            }
//        }  
//        protected override void OnFormClosing(FormClosingEventArgs e)
//        {
//            StopCamera();
//            base.OnFormClosing(e);
//        }
//        private void Campanel_Paint(object sender, PaintEventArgs e) { }
//        private void Currenttimelabel_Click(object sender, EventArgs e) { }
//        //private async void CapturefaceBtn_Click(object sender, EventArgs e)
//        //{
//        //    if (isCaptureInProgress) return;

//        //    isCaptureInProgress = true;
//        //    CapturefaceBtn.Enabled = false;

//        //    try
//        //    {
//        //        if (capture == null || !capture.IsOpened())
//        //        {
//        //            MessageBox.Show("Camera not initialized.", "Error");
//        //            return;
//        //        }

//        //        using (Mat frame = new Mat())
//        //        {
//        //            lock (captureLock)
//        //            {
//        //                if (!capture.Read(frame) || frame.Empty())
//        //                {
//        //                    MessageBox.Show("No camera frame detected.", "Camera Error");
//        //                    return;
//        //                }
//        //            }

//        //            Cv2.Flip(frame, frame, FlipMode.Y);


//        //        }
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        MessageBox.Show("Error: " + ex.Message);
//        //    }
//        //    finally
//        //    {
//        //        await Task.Delay(5000); // ⏱ cooldown
//        //        CapturefaceBtn.Enabled = true;
//        //        isCaptureInProgress = false;
//        //    }
//        //}

//        private float[] GenerateEmbedding(Mat faceImage)
//        {
//            try
//            {

//                Cv2.Resize(faceImage, faceImage, new OpenCvSharp.Size(112, 112));

//                var blob = new float[1 * 3 * 112 * 112];
//                int index = 0;
//                for (int y = 0; y < 112; y++)
//                {
//                    for (int x = 0; x < 112; x++)
//                    {
//                        var color = faceImage.At<Vec3b>(y, x);
//                        blob[index++] = color[2] / 255.0f; // R
//                        blob[index++] = color[1] / 255.0f; // G
//                        blob[index++] = color[0] / 255.0f; // B
//                    }
//                }

//                var inputTensor = new DenseTensor<float>(blob, new[] { 1, 3, 112, 112 });

//                string modelPath = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release\w600k_mbf.onnx";
//                using (var session = new InferenceSession(modelPath))
//                {
//                    var inputs = new List<NamedOnnxValue>
//                            {
//                                NamedOnnxValue.CreateFromTensor("input.1", inputTensor)
//                            };

//                    using (var results = session.Run(inputs))
//                    {
//                        var embedding = results.First().AsEnumerable<float>().ToArray();
//                        return embedding;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Embedding generation failed: " + ex.Message);
//                return null;
//            }
//        }
//        private float CosineSimilarity(float[] v1, float[] v2)
//        {
//            float dot = 0f, mag1 = 0f, mag2 = 0f;
//            int len = Math.Min(v1.Length, v2.Length);
//            for (int i = 0; i < len; i++)
//            {
//                dot += v1[i] * v2[i];
//                mag1 += v1[i] * v1[i];
//                mag2 += v2[i] * v2[i];
//            }
//            double denom = Math.Sqrt(mag1) * Math.Sqrt(mag2);
//            if (denom <= 1e-12) return 0f;
//            return (float)(dot / denom);
//        }
//        private List<EmployeeFaceData> LoadAllEmployeeEmbeddings()
//        {
//            var list = new List<EmployeeFaceData>();

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(ConnString))
//                {
//                    conn.Open();
//                    string query = "SELECT EmployeeID, FullName, FaceEmbedding FROM Employees WHERE FaceEmbedding IS NOT NULL";
//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    using (SqlDataReader reader = cmd.ExecuteReader())
//                    {
//                        while (reader.Read())
//                        {
//                            int id = reader.GetInt32(0);
//                            string name = reader.GetString(1);
//                            byte[] bytes = (byte[])reader["FaceEmbedding"];

//                            // Assuming float32 embeddings stored raw
//                            float[] embedding = new float[bytes.Length / 4];
//                            Buffer.BlockCopy(bytes, 0, embedding, 0, bytes.Length);

//                            list.Add(new EmployeeFaceData
//                            {
//                                EmployeeID = id,
//                                Name = name,
//                                Embedding = embedding
//                            });
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Database error: " + ex.Message);
//            }

//            return list;
//        }
//        private static readonly Dictionary<int, DateTime> LastScan = new Dictionary<int, DateTime>();
//        private bool RecordAttendance(int employeeID, string action, out string failReason)
//        {
//            failReason = string.Empty;
//            DateTime now = DateTime.Now;
//            DateTime today = now.Date;

//            TimeSpan shiftStart = new TimeSpan(8, 0, 0);
//            TimeSpan shiftEnd = new TimeSpan(17, 0, 0);
//            TimeSpan lunchStart = new TimeSpan(12, 0, 0);
//            TimeSpan lunchEnd = new TimeSpan(13, 0, 0);

//            // ======================
//            // DUPLICATE SCAN GUARD
//            // ======================
//            if (LastScan.TryGetValue(employeeID, out DateTime last) &&
//                (now - last).TotalSeconds < 30)
//            {
//                failReason = "Duplicate scan prevented. Please wait before scanning again.";
//                return false;
//            }

//            LastScan[employeeID] = now;

//            bool attendanceRecorded = false;

//            using (SqlConnection conn = new SqlConnection(ConnString))
//            {
//                conn.Open();

//                DateTime? timeIn = null;
//                DateTime? timeOut = null;
//                bool recordExists = false;

//                string check = @"SELECT TimeIn, TimeOut 
//                         FROM Attendance
//                         WHERE EmployeeID=@id AND AttendanceDate=@d";

//                using (SqlCommand c = new SqlCommand(check, conn))
//                {
//                    c.Parameters.AddWithValue("@id", employeeID);
//                    c.Parameters.AddWithValue("@d", today);

//                    using (var r = c.ExecuteReader())
//                    {
//                        if (r.Read())
//                        {
//                            recordExists = true;
//                            if (!r.IsDBNull(0)) timeIn = r.GetDateTime(0);
//                            if (!r.IsDBNull(1)) timeOut = r.GetDateTime(1);
//                        }
//                    }
//                }

//                // ======================
//                // TIME IN
//                // ======================
//                if (action == "Time In")
//                {
//                    if (timeIn != null)
//                    {
//                        failReason = "Already timed in.";
//                        return false;
//                    }

//                    // Determine if late
//                    bool isLate = now.TimeOfDay > shiftStart;
//                    int lateMinutes = 0;

//                    if (isLate)
//                    {
//                        lateMinutes = (int)(now.TimeOfDay - shiftStart).TotalMinutes;
//                    }

//                    string status = isLate ? "Late" : "Present";
//                    string remarks = status == "Present"
//                        ? "On time"
//                        : $"Late by {lateMinutes} min/s";

//                    if (recordExists)
//                    {
//                        string update = @"UPDATE Attendance
//                          SET TimeIn=@t, Status=@s, Remarks=@r, IsLate=@isLate, LateMinutes=@lateMin
//                          WHERE EmployeeID=@id AND AttendanceDate=@d";
//                        using (SqlCommand cmd = new SqlCommand(update, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@t", now);
//                            cmd.Parameters.AddWithValue("@s", status);
//                            cmd.Parameters.AddWithValue("@r", remarks);
//                            cmd.Parameters.AddWithValue("@isLate", isLate);
//                            cmd.Parameters.AddWithValue("@lateMin", lateMinutes);
//                            cmd.Parameters.AddWithValue("@id", employeeID);
//                            cmd.Parameters.AddWithValue("@d", today);
//                            cmd.ExecuteNonQuery();
//                        }
//                    }
//                    else
//                    {
//                        string insert = @"INSERT INTO Attendance
//                          (EmployeeID, AttendanceDate, TimeIn, Status, Remarks, IsLate, LateMinutes)
//                          VALUES (@id, @d, @t, @s, @r, @isLate, @lateMin)";
//                        using (SqlCommand cmd = new SqlCommand(insert, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@id", employeeID);
//                            cmd.Parameters.AddWithValue("@d", today);
//                            cmd.Parameters.AddWithValue("@t", now);
//                            cmd.Parameters.AddWithValue("@s", status);
//                            cmd.Parameters.AddWithValue("@r", remarks);
//                            cmd.Parameters.AddWithValue("@isLate", isLate);
//                            cmd.Parameters.AddWithValue("@lateMin", lateMinutes);
//                            cmd.ExecuteNonQuery();
//                        }
//                    }

//                    attendanceRecorded = true;
//                }
//                // ======================
//                // TIME OUT
//                // ======================
//                else if (action == "Time Out")
//                {
//                    if (timeOut != null)
//                    {
//                        failReason = "Already timed out.";
//                        return false;
//                    }

//                    // Missing Time In case
//                    if (timeIn == null)
//                    {
//                        string status = "Admin Verification Required";
//                        string remarks = "Missing Time In – For Verification";
//                        int missingTimeLogs = 1; // Missing Time In

//                        if (recordExists)
//                        {
//                            string update = @"UPDATE Attendance
//                              SET TimeOut=@t, Status=@s, Remarks=@r, MissingTimeLogs=@mtl
//                              WHERE EmployeeID=@id AND AttendanceDate=@d";
//                            using (SqlCommand cmd = new SqlCommand(update, conn))
//                            {
//                                cmd.Parameters.AddWithValue("@t", now);
//                                cmd.Parameters.AddWithValue("@s", status);
//                                cmd.Parameters.AddWithValue("@r", remarks);
//                                cmd.Parameters.AddWithValue("@mtl", missingTimeLogs);
//                                cmd.Parameters.AddWithValue("@id", employeeID);
//                                cmd.Parameters.AddWithValue("@d", today);
//                                cmd.ExecuteNonQuery();
//                            }
//                        }
//                        else
//                        {
//                            string insert = @"INSERT INTO Attendance
//                              (EmployeeID, AttendanceDate, TimeOut, Status, Remarks, MissingTimeLogs)
//                              VALUES (@id, @d, @t, @s, @r, @mtl)";
//                            using (SqlCommand cmd = new SqlCommand(insert, conn))
//                            {
//                                cmd.Parameters.AddWithValue("@id", employeeID);
//                                cmd.Parameters.AddWithValue("@d", today);
//                                cmd.Parameters.AddWithValue("@t", now);
//                                cmd.Parameters.AddWithValue("@s", status);
//                                cmd.Parameters.AddWithValue("@r", remarks);
//                                cmd.Parameters.AddWithValue("@mtl", missingTimeLogs);
//                                cmd.ExecuteNonQuery();
//                            }
//                        }

//                        failReason = "Time-out recorded, requires admin verification.";
//                        return false;
//                    }
//                    else
//                    {
//                        // Normal time out with time in
//                        var (statusFinal, remarksFinal, totalHours, isLate, lateMinutes, isUndertime, undertimeHours, missingLogs) =
//                            ComputeAttendanceStatus(timeIn, now, shiftStart, shiftEnd, lunchStart, lunchEnd);

//                        string updateOut = @"UPDATE Attendance
//                             SET TimeOut=@o, Status=@s, TotalHoursWorked=@h, Remarks=@r,
//                                 IsLate=@isLate, LateMinutes=@lateMin, 
//                                 IsUndertime=@isUndertime, UndertimeHours=@undertimeHrs,
//                                 MissingTimeLogs=@mtl
//                             WHERE EmployeeID=@id AND AttendanceDate=@d";

//                        using (SqlCommand cmd = new SqlCommand(updateOut, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@o", now);
//                            cmd.Parameters.AddWithValue("@s", statusFinal);
//                            cmd.Parameters.AddWithValue("@h", totalHours);
//                            cmd.Parameters.AddWithValue("@r", remarksFinal);
//                            cmd.Parameters.AddWithValue("@isLate", isLate);
//                            cmd.Parameters.AddWithValue("@lateMin", lateMinutes);
//                            cmd.Parameters.AddWithValue("@isUndertime", isUndertime);
//                            cmd.Parameters.AddWithValue("@undertimeHrs", undertimeHours);
//                            cmd.Parameters.AddWithValue("@mtl", missingLogs);
//                            cmd.Parameters.AddWithValue("@id", employeeID);
//                            cmd.Parameters.AddWithValue("@d", today);
//                            cmd.ExecuteNonQuery();
//                        }

//                        attendanceRecorded = true;
//                    }
//                }
//            }

//            return attendanceRecorded;
//        }
//        private (string status, string remarks, double totalHoursWorked, bool isLate, int lateMinutes,
//                 bool isUndertime, decimal undertimeHours, int missingTimeLogs) ComputeAttendanceStatus(
//            DateTime? timeIn, DateTime? timeOut, TimeSpan shiftStart, TimeSpan shiftEnd,
//            TimeSpan lunchStart, TimeSpan lunchEnd)
//        {
//            int missingTimeLogs = 0;

//            // Check for missing logs
//            if (!timeIn.HasValue && !timeOut.HasValue)
//            {
//                missingTimeLogs = 2; // Missing both
//                return ("Absent", "No Time In/Out recorded", 0, false, 0, false, 0, missingTimeLogs);
//            }

//            if (!timeIn.HasValue && timeOut.HasValue)
//            {
//                missingTimeLogs = 1; // Missing Time In
//                return ("Admin Verification Required", "Missing Time In – For Verification", 0, false, 0, false, 0, missingTimeLogs);
//            }

//            if (timeIn.HasValue && !timeOut.HasValue)
//            {
//                missingTimeLogs = 1; // Missing Time Out
//                return ("Admin Verification Required", "Missing Time Out – For Verification", 0, false, 0, false, 0, missingTimeLogs);
//            }

//            // Both times exist
//            bool isLate = timeIn.Value.TimeOfDay > shiftStart;
//            int lateMinutes = 0;

//            if (isLate)
//            {
//                lateMinutes = (int)(timeIn.Value.TimeOfDay - shiftStart).TotalMinutes;
//            }

//            bool isUndertime = timeOut.Value.TimeOfDay < shiftEnd;
//            decimal undertimeHours = 0;

//            if (isUndertime)
//            {
//                undertimeHours = (decimal)(shiftEnd - timeOut.Value.TimeOfDay).TotalHours;
//            }

//            // Adjust timeIn and timeOut to shift boundaries
//            DateTime adjustedTimeIn = timeIn.Value < timeIn.Value.Date + shiftStart
//                ? timeIn.Value.Date + shiftStart
//                : timeIn.Value;
//            DateTime adjustedTimeOut = timeOut.Value > timeOut.Value.Date + shiftEnd
//                ? timeOut.Value.Date + shiftEnd
//                : timeOut.Value;

//            // Calculate worked hours
//            double hoursWorked = (adjustedTimeOut - adjustedTimeIn).TotalHours;

//            // Deduct lunch if applicable
//            if (adjustedTimeIn.TimeOfDay < lunchStart && adjustedTimeOut.TimeOfDay > lunchEnd)
//            {
//                hoursWorked -= 1;
//            }

//            hoursWorked = Math.Max(0, hoursWorked);

//            bool isHalfDay = hoursWorked < 4;

//            // Determine status and remarks
//            if (!isLate && !isUndertime && hoursWorked >= 7)
//                return ("Present", "On time / Full Day – Completed 8 hours", hoursWorked,
//                        isLate, lateMinutes, isUndertime, undertimeHours, missingTimeLogs);

//            if (isLate && !isUndertime && hoursWorked >= 7)
//            {
//                TimeSpan lateBy = timeIn.Value.TimeOfDay - shiftStart;
//                return ("Late", $"Late by {lateBy.Hours} hr/s {lateBy.Minutes} min/s", hoursWorked,
//                        isLate, lateMinutes, isUndertime, undertimeHours, missingTimeLogs);
//            }

//            if (!isLate && isUndertime && hoursWorked >= 4)
//            {
//                TimeSpan undertimeBy = shiftEnd - timeOut.Value.TimeOfDay;
//                return ("Present / Undertime", $"Undertime by {undertimeBy.Hours} hr/s {undertimeBy.Minutes} min/s",
//                        hoursWorked, isLate, lateMinutes, isUndertime, undertimeHours, missingTimeLogs);
//            }

//            if (isLate && isUndertime && hoursWorked >= 4)
//            {
//                TimeSpan lateBy = timeIn.Value.TimeOfDay - shiftStart;
//                TimeSpan undertimeBy = shiftEnd - timeOut.Value.TimeOfDay;
//                return ("Late / Undertime",
//                        $"Late by {lateBy.Minutes} min/s, Undertime by {undertimeBy.Hours} hr/s {undertimeBy.Minutes} min/s",
//                        hoursWorked, isLate, lateMinutes, isUndertime, undertimeHours, missingTimeLogs);
//            }

//            if (isHalfDay && !isLate)
//                return ("Half-Day – Admin Adjustment Required",
//                        $"Half-Day – Worked {Math.Round(hoursWorked, 2)} hrs", hoursWorked,
//                        isLate, lateMinutes, isUndertime, undertimeHours, missingTimeLogs);

//            if (isHalfDay && isLate)
//            {
//                TimeSpan lateBy = timeIn.Value.TimeOfDay - shiftStart;
//                return ("Half-Day – Admin Adjustment Required",
//                        $"Late by {lateBy.Minutes} min/s, Half-Day – Worked {Math.Round(hoursWorked, 2)} hrs",
//                        hoursWorked, isLate, lateMinutes, isUndertime, undertimeHours, missingTimeLogs);
//            }

//            return ("Present", "Attendance recorded", hoursWorked,
//                    isLate, lateMinutes, isUndertime, undertimeHours, missingTimeLogs);
//        }
//        private DateTime? PromptForManualTimeIn()
//        {
//            using (Form prompt = new Form())
//            {
//                prompt.Width = 350;
//                prompt.Height = 180;
//                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
//                prompt.Text = "Manual Time In";
//                prompt.StartPosition = FormStartPosition.CenterParent;

//                Label textLabel = new Label() { Left = 10, Top = 20, Text = "Enter Time In (HH:mm) for today:" };
//                TextBox inputBox = new TextBox() { Left = 10, Top = 50, Width = 300 };
//                inputBox.Text = DateTime.Now.ToString("HH:mm");

//                Button confirmation = new Button() { Text = "OK", Left = 160, Width = 70, Top = 90, DialogResult = DialogResult.OK };
//                Button cancel = new Button() { Text = "Cancel", Left = 240, Width = 70, Top = 90, DialogResult = DialogResult.Cancel };

//                prompt.Controls.Add(textLabel);
//                prompt.Controls.Add(inputBox);
//                prompt.Controls.Add(confirmation);
//                prompt.Controls.Add(cancel);
//                prompt.AcceptButton = confirmation;
//                prompt.CancelButton = cancel;

//                if (prompt.ShowDialog() == DialogResult.OK)
//                {
//                    if (TimeSpan.TryParse(inputBox.Text, out TimeSpan t))
//                    {
//                        DateTime today = DateTime.Now.Date + t;
//                        return today;
//                    }
//                    else
//                    {
//                        MessageBox.Show("Invalid time format. Please use HH:mm.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                        return null;
//                    }
//                }
//                else
//                {
//                    return null;
//                }
//            }
//        }
//        private void UpdateStatusLabel(bool success, string action, string attendanceStatus)
//        {
//            if (success)
//            {
//                AttendanceStatusLbl.ForeColor = Color.Green;
//                AttendanceStatusLbl.Text = $"{action} recorded successfully! Status: {attendanceStatus}";
//            }
//            else
//            {
//                AttendanceStatusLbl.ForeColor = Color.Red;
//                AttendanceStatusLbl.Text = $"{action} failed. Please try again.";
//            }
//        }
//        private async void CapturefaceBtn_Click(object sender, EventArgs e)
//        {
//            if (isCaptureInProgress) return;

//            isCaptureInProgress = true;
//            CapturefaceBtn.Enabled = false;

//            try
//            {
//                if (capture == null || !capture.IsOpened())
//                {
//                    MessageBox.Show("Camera not initialized.", "Error");
//                    return;
//                }

//                using (Mat frame = new Mat())
//                {
//                    lock (captureLock)
//                    {
//                        if (!capture.Read(frame) || frame.Empty())
//                        {
//                            MessageBox.Show("No camera frame detected.", "Camera Error");
//                            return;
//                        }
//                    }

//                    Cv2.Flip(frame, frame, FlipMode.Y);

//                    // 🔥 DETECT FACE IN FRAME
//                    Rect[] faces = DetectFacesSafely(frame);

//                    if (faces.Length == 0)
//                    {
//                        MessageBox.Show("❌ No face detected. Please position yourself properly.", "No Face");
//                        return;
//                    }

//                    // Get largest face
//                    var largestFace = faces.OrderByDescending(f => f.Width * f.Height).First();

//                    // Extract face ROI
//                    using (Mat faceROI = new Mat(frame, largestFace))
//                    {
//                        // 🔥 GENERATE EMBEDDING FROM DETECTED FACE
//                        float[] liveEmbedding = GenerateEmbedding(faceROI);

//                        if (liveEmbedding == null)
//                        {
//                            MessageBox.Show("❌ Failed to generate face embedding.", "Error");
//                            return;
//                        }

//                        // 🔥 LOAD ALL EMPLOYEE EMBEDDINGS FROM DATABASE
//                        var employeeList = LoadAllEmployeeEmbeddings();

//                        if (employeeList.Count == 0)
//                        {
//                            MessageBox.Show("⚠️ No registered employees found in database.", "Database Empty");
//                            return;
//                        }

//                        // 🔥 FIND BEST MATCH
//                        float bestSimilarity = 0f;
//                        EmployeeFaceData bestMatch = null;

//                        foreach (var emp in employeeList)
//                        {
//                            float similarity = CosineSimilarity(liveEmbedding, emp.Embedding);
//                            if (similarity > bestSimilarity)
//                            {
//                                bestSimilarity = similarity;
//                                bestMatch = emp;
//                            }
//                        }

//                        // 🔥 THRESHOLD CHECK (0.85 = 85% match)
//                        if (bestSimilarity < 0.85f)
//                        {
//                            MessageBox.Show($"❌ Face not recognized.\n\nBest match: {bestSimilarity * 100:F2}%\n(Threshold: 85%)",
//                                "Unknown Face");
//                            return;
//                        }

//                        // ✅ FACE RECOGNIZED
//                        string employeeName = bestMatch.Name;
//                        int employeeID = bestMatch.EmployeeID;

//                        MessageBox.Show($"✅ Face Recognized!\n\nEmployee: {employeeName}\nConfidence: {bestSimilarity * 100:F2}%",
//                            "Recognition Success");

//                        // 🔥 DETERMINE TIME IN OR TIME OUT
//                        DateTime now = DateTime.Now;
//                        TimeSpan currentTime = now.TimeOfDay;

//                        // Get today's attendance record
//                        using (SqlConnection conn = new SqlConnection(ConnString))
//                        {
//                            conn.Open();
//                            string query = "SELECT TimeIn, TimeOut FROM Attendance WHERE EmployeeID=@id AND AttendanceDate=@date";
//                            using (SqlCommand cmd = new SqlCommand(query, conn))
//                            {
//                                cmd.Parameters.AddWithValue("@id", employeeID);
//                                cmd.Parameters.AddWithValue("@date", now.Date);

//                                DateTime? timeIn = null;
//                                DateTime? timeOut = null;

//                                using (SqlDataReader reader = cmd.ExecuteReader())
//                                {
//                                    if (reader.Read())
//                                    {
//                                        if (!reader.IsDBNull(0)) timeIn = reader.GetDateTime(0);
//                                        if (!reader.IsDBNull(1)) timeOut = reader.GetDateTime(1);
//                                    }
//                                }

//                                // Decide action
//                                string action;
//                                if (timeIn == null)
//                                {
//                                    action = "Time In";
//                                }
//                                else if (timeOut == null)
//                                {
//                                    action = "Time Out";
//                                }
//                                else
//                                {
//                                    MessageBox.Show("✅ Already completed attendance for today.", "Already Complete");
//                                    return;
//                                }

//                                // 🔥 RECORD ATTENDANCE
//                                bool success = RecordAttendance(employeeID, action, out string failReason);

//                                if (success)
//                                {
//                                    MessageBox.Show($"✅ {action} successful!\n\nEmployee: {employeeName}\nTime: {now:hh:mm:ss tt}",
//                                        "Attendance Recorded");
//                                    UpdateStatusLabel(true, action, "Success");
//                                }
//                                else
//                                {
//                                    MessageBox.Show($"❌ {action} failed.\n\nReason: {failReason}", "Failed");
//                                    UpdateStatusLabel(false, action, failReason);
//                                }
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error: " + ex.Message, "Exception");
//            }
//            finally
//            {
//                await Task.Delay(5000); // ⏱ 5-second cooldown
//                CapturefaceBtn.Enabled = true;
//                isCaptureInProgress = false;
//            }
//        }
//    }
//}



//working before ilagay ang face overlay
//using AForge.Video.DirectShow;
//using OpenCvSharp;
//using OpenCvSharp.Dnn;
//using OpenCvSharp.Extensions;
//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using Microsoft.ML.OnnxRuntime;
//using Microsoft.ML.OnnxRuntime.Tensors;
//using System.Data.SqlClient;

//using OcvSize = OpenCvSharp.Size;

//namespace Siticone_hrms
//{
//    public partial class Facerecognitionkioskmode : Form
//    {
//        // ====== REAL CLOCK ======
//        public DateTime CurrentTime { get; private set; }
//        private System.Windows.Forms.Timer labelResetTimer;
//        // ====== Camera / DNN ======
//        private VideoCapture capture;
//        private PictureBox previewBox;
//        private volatile bool isCameraRunning = false;
//        private Task cameraTask;
//        private CancellationTokenSource cameraCts;
//        private Net faceNet;

//        // Face detection smoothing
//        private Rect smoothedFace = new Rect();
//        private bool hasFace = false;

//        // Power save thresholds
//        private readonly int dimThresholdSeconds = 15;
//        private readonly int sleepThresholdSeconds = 30;
//        private readonly int normalDetectionInterval = 5;
//        private readonly int dimDetectionInterval = 30;

//        private DateTime lastFaceTime;
//        private bool isDimMode = false;
//        private bool isSleepMode = false;
//        private bool isWakingUp = false;
//        private int detectionInterval;

//        private double wakeBrightness = 0.3;
//        private int wakeFaceCounter = 0;
//        private DateTime sleepStartTime;

//        // Attendance helpers
//        private Dictionary<int, string> LastAttendanceAction = new Dictionary<int, string>();

//        // ✅ UPDATED SHIFT SETTINGS (MATCHES YOUR REQUIREMENTS)
//        private readonly TimeSpan EarliestTimeIn = new TimeSpan(7, 0, 0);      // 7:00 AM
//        private readonly TimeSpan OnTimeStart = new TimeSpan(7, 0, 0);         // 7:00 AM
//        private readonly TimeSpan OnTimeEnd = new TimeSpan(8, 0, 0);           // 8:00 AM
//        private readonly TimeSpan LateStart = new TimeSpan(8, 1, 0);           // 8:01 AM
//        private readonly TimeSpan LateEnd = new TimeSpan(9, 0, 0);             // 9:00 AM (latest allowed)
//        private readonly TimeSpan AdminReviewStart = new TimeSpan(9, 1, 0);    // 9:01 AM
//        private readonly TimeSpan AdminReviewEnd = new TimeSpan(10, 0, 0);     // 10:00 AM
//        private readonly TimeSpan TimeOutStart = new TimeSpan(10, 1, 0);       // 10:01 AM
//        private readonly TimeSpan TimeOutEnd = new TimeSpan(18, 0, 0);         // 6:00 PM

//        private readonly TimeSpan ShiftStart = new TimeSpan(8, 0, 0);          // Official shift start
//        private readonly TimeSpan ShiftEnd = new TimeSpan(17, 0, 0);           // 5:00 PM
//        private readonly TimeSpan LunchStart = new TimeSpan(12, 0, 0);         // 12:00 NN
//        private readonly TimeSpan LunchEnd = new TimeSpan(13, 0, 0);           // 1:00 PM

//        private byte[] lastFaceFrameHash = null;
//        private DateTime lastFaceFrameTime = DateTime.MinValue;
//        private readonly int replayCooldownSeconds = 5;
//        private bool timeInCooldownActive = false;
//        private readonly object captureLock = new object();
//        private Bitmap reusablePreviewBitmap = null;
//        private bool isCaptureInProgress = false;
//        private Bitmap previewBitmap;
//        private readonly object previewLock = new object();
//        private volatile bool isRendering = false;

//        private DateTime lastFrameTime = DateTime.MinValue;
//        private const int TargetFrameIntervalMs = 140; // ~7 FPS

//        private const string ConnString =
//            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;Integrated Security=True;Connect Timeout=30";
//        private readonly decimal PenaltyPerMinute = 1.00m;
//        private readonly decimal MissingLogPenalty = 50.00m;
//        public Facerecognitionkioskmode()
//        {
//            InitializeComponent();
//            this.Disposed += Facerecognitionkioskmode_Disposed;
//        }
//        public enum AttendanceAction
//        {
//            TimeIn,        // Employee should Time In
//            TimeOut,       // Employee should Time Out
//            AdminReview,   // Requires admin approval for late or exceptions
//            Block          // Already completed / scanning blocked
//        }
//        public enum AttendanceState
//        {
//            None = 0,
//            NoLog = 1,           // No Time In / No Time Out
//            TimedIn = 2,         // Successfully timed in
//            TimedOut = 3,        // Successfully timed out
//            Completed = 4,       // Full day completed
//            HalfDay = 5,
//            Undertime = 6,
//            MissingTimeIn = 7,   // Time Out without Time In
//            AdminReview = 8,     // 9:01–10:00 AM window
//            ForVerification = 9,
//            Blocked = 10,
//        }
//        private AttendanceAction DecideAttendanceAction(AttendanceState state, TimeSpan now)
//        {
//            // Normalize seconds
//            now = new TimeSpan(now.Hours, now.Minutes, 0);

//            switch (state)
//            {
//                case AttendanceState.NoLog:
//                    // ✅ 7:00 AM - 9:00 AM: Time In allowed
//                    if (now >= EarliestTimeIn && now <= LateEnd)
//                        return AttendanceAction.TimeIn;

//                    // ⚠️ 9:01 AM - 10:00 AM: Admin Review Required
//                    if (now >= AdminReviewStart && now <= AdminReviewEnd)
//                        return AttendanceAction.AdminReview;

//                    // ⛔ 10:01 AM - 6:00 PM: Time Out only (admin approval required)
//                    if (now >= TimeOutStart && now <= TimeOutEnd)
//                        return AttendanceAction.TimeOut;

//                    // After 6:00 PM - blocked
//                    return AttendanceAction.Block;

//                case AttendanceState.TimedIn:
//                    // If already timed in, only Time Out is allowed
//                    return AttendanceAction.TimeOut;

//                case AttendanceState.Completed:
//                case AttendanceState.TimedOut:
//                    return AttendanceAction.Block;

//                default:
//                    return AttendanceAction.Block;
//            }
//        }
//        public class EmployeeFaceData
//        {
//            public int EmployeeID { get; set; }
//            public string Name { get; set; }
//            public float[] Embedding { get; set; }
//        }
//        private byte[] ComputeFrameHash(Mat frame)
//        {
//            using (var resized = new Mat())
//            {
//                Cv2.Resize(frame, resized, new OcvSize(64, 64));
//                return resized.ImEncode(".bmp");
//            }
//        }
//        public void SetCurrentTime()
//        {
//            CurrentTime = DateTime.Now;
//        }
//        public void DisplaySystemTime()
//        {
//            Currenttime.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy | hh:mm:ss tt");
//        }
//        private void Facerecognitionkioskmode_Load(object sender, EventArgs e)
//        {
//            StopCamera();
//            faceNet?.Dispose();
//            try
//            {
//                string modelDir = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release";
//                string modelFile = Path.Combine(modelDir, "res10_300x300_ssd_iter_140000_fp16.caffemodel");
//                string configFile = Path.Combine(modelDir, "deploy.prototxt");

//                if (!File.Exists(modelFile) || !File.Exists(configFile))
//                {
//                    MessageBox.Show(
//                        $"❌ DNN model or config file not found!\n\nExpected:\n{modelFile}\n{configFile}",
//                        "Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                faceNet = CvDnn.ReadNetFromCaffe(configFile, modelFile);

//                SetCurrentTime();
//                InitializeRealtimeClock();

//                lastFaceTime = DateTime.Now;
//                sleepStartTime = DateTime.Now;

//                InitializeCameraPreview();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error initializing DNN: " + ex.Message);
//            }
//        }
//        public void InitializeCameraPreview()
//        {
//            if (previewBox == null)
//            {
//                previewBox = new PictureBox
//                {
//                    Dock = DockStyle.Fill,
//                    BackColor = Color.Black,
//                    SizeMode = PictureBoxSizeMode.StretchImage
//                };
//                Campanel.Controls.Add(previewBox);
//                Campanel.Controls.SetChildIndex(previewBox, 0);
//            }

//            int cameraIndex = GetCameraIndexByName("eMeet");
//            if (cameraIndex == -1)
//            {
//                MessageBox.Show("eMeet webcam not found. Please connect it first.");
//                return;
//            }

//            StartCamera(cameraIndex);
//        }
//        private int GetCameraIndexByName(string keyword)
//        {
//            var videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
//            for (int i = 0; i < videoDevices.Count; i++)
//            {
//                if (videoDevices[i].Name.ToLower().Contains(keyword.ToLower()))
//                    return i;
//            }
//            return -1;
//        }
//        private void StartCamera(int selectedCameraIndex)
//        {
//            try
//            {
//                StopCamera();

//                capture = new VideoCapture(selectedCameraIndex);
//                if (!capture.IsOpened())
//                {
//                    MessageBox.Show("Unable to open camera. Make sure your eMeet webcam is connected!");
//                    return;
//                }

//                capture.Set(VideoCaptureProperties.FrameWidth, 640);
//                capture.Set(VideoCaptureProperties.FrameHeight, 480);
//                capture.Set(VideoCaptureProperties.Fps, 10);

//                detectionInterval = normalDetectionInterval;
//                smoothedFace = new Rect();
//                hasFace = false;
//                isDimMode = false;
//                isSleepMode = false;
//                isWakingUp = false;
//                lastFaceTime = DateTime.Now;
//                wakeBrightness = 1.0;
//                wakeFaceCounter = 0;

//                isCameraRunning = true;
//                cameraCts = new CancellationTokenSource();
//                var token = cameraCts.Token;

//                cameraTask = Task.Run(() => CameraLoop(token), token);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error starting camera: " + ex.Message);
//            }
//        }
//        private void CameraLoop(CancellationToken token)
//        {
//            Mat frame = new Mat();
//            Mat displayFrame = new Mat();
//            int frameCounter = 0;

//            try
//            {
//                while (!token.IsCancellationRequested && isCameraRunning)
//                {
//                    bool success;
//                    lock (captureLock)
//                    {
//                        success = capture.Read(frame);
//                    }

//                    if (!success || frame.Empty())
//                    {
//                        Thread.Sleep(10);
//                        continue;
//                    }

//                    Cv2.Flip(frame, frame, FlipMode.Y);

//                    frameCounter++;
//                    bool shouldDetectFace = frameCounter % 5 == 0;

//                    if (shouldDetectFace)
//                    {
//                        TimeSpan idleTime = DateTime.Now - lastFaceTime;

//                        if (!isDimMode && idleTime.TotalSeconds > dimThresholdSeconds &&
//                            idleTime.TotalSeconds <= sleepThresholdSeconds)
//                        {
//                            isDimMode = true;
//                            isSleepMode = false;
//                        }
//                        else if (isDimMode && idleTime.TotalSeconds <= dimThresholdSeconds)
//                        {
//                            isDimMode = false;
//                        }
//                        else if (!isSleepMode && idleTime.TotalSeconds > sleepThresholdSeconds)
//                        {
//                            isSleepMode = true;
//                            isDimMode = false;
//                            sleepStartTime = DateTime.Now;
//                        }

//                        Rect[] faces = DetectFacesSafely(frame);

//                        if (faces.Length > 0)
//                        {
//                            isSleepMode = false;
//                            isDimMode = false;
//                            lastFaceTime = DateTime.Now;

//                            var largestFace = faces.OrderByDescending(f => f.Width * f.Height).First();

//                            smoothedFace = hasFace
//                                ? new Rect(
//                                    (largestFace.X + smoothedFace.X) / 2,
//                                    (largestFace.Y + smoothedFace.Y) / 2,
//                                    (largestFace.Width + smoothedFace.Width) / 2,
//                                    (largestFace.Height + smoothedFace.Height) / 2)
//                                : largestFace;
//                            hasFace = true;
//                        }
//                        else
//                        {
//                            hasFace = false;
//                        }
//                    }

//                    frame.CopyTo(displayFrame);

//                    if (isSleepMode)
//                    {
//                        displayFrame *= 0.3;
//                        PutCenteredText(displayFrame, "SLEEP MODE");
//                    }
//                    else if (isDimMode)
//                    {
//                        displayFrame *= 0.5;
//                    }

//                    if (hasFace)
//                    {
//                        Cv2.Rectangle(displayFrame, smoothedFace, Scalar.LimeGreen, 3);
//                    }

//                    DisplayFrameForPreview(displayFrame);

//                    Thread.Sleep(TargetFrameIntervalMs);
//                }
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine("Camera loop error: " + ex.Message);
//            }
//            finally
//            {
//                frame?.Dispose();
//                displayFrame?.Dispose();
//            }
//        }
//        private Rect[] DetectFacesSafely(Mat frame)
//        {
//            try
//            {
//                using (Mat blob = CvDnn.BlobFromImage(frame, 1.0,
//                    new OcvSize(300, 300),
//                    new Scalar(104, 177, 123), false, false))
//                {
//                    lock (faceNet)
//                    {
//                        faceNet.SetInput(blob);
//                        using (Mat detections = faceNet.Forward())
//                        {
//                            var faces = new List<Rect>();
//                            for (int i = 0; i < detections.Size(2); i++)
//                            {
//                                float confidence = detections.At<float>(0, 0, i, 2);
//                                if (confidence > 0.5f)
//                                {
//                                    int x1 = (int)(detections.At<float>(0, 0, i, 3) * frame.Width);
//                                    int y1 = (int)(detections.At<float>(0, 0, i, 4) * frame.Height);
//                                    int x2 = (int)(detections.At<float>(0, 0, i, 5) * frame.Width);
//                                    int y2 = (int)(detections.At<float>(0, 0, i, 6) * frame.Height);
//                                    faces.Add(new Rect(x1, y1, x2 - x1, y2 - y1));
//                                }
//                            }
//                            return faces.ToArray();
//                        }
//                    }
//                }
//            }
//            catch
//            {
//                return Array.Empty<Rect>();
//            }
//        }
//        private void DisplayFrameForPreview(Mat frame)
//        {
//            if (previewBox == null || previewBox.IsDisposed)
//                return;

//            try
//            {
//                Bitmap newBitmap = BitmapConverter.ToBitmap(frame);

//                if (previewBox.InvokeRequired)
//                {
//                    previewBox.BeginInvoke((Action)(() =>
//                    {
//                        var oldImage = previewBox.Image;
//                        previewBox.Image = newBitmap;
//                        oldImage?.Dispose();
//                    }));
//                }
//                else
//                {
//                    var oldImage = previewBox.Image;
//                    previewBox.Image = newBitmap;
//                    oldImage?.Dispose();
//                }
//            }
//            catch
//            {
//                // Silent fail
//            }
//        }
//        private void PutCenteredText(Mat mat, string text)
//        {
//            Cv2.PutText(mat, text,
//                new OpenCvSharp.Point(mat.Width / 4, mat.Height / 2),
//                HersheyFonts.HersheySimplex, 1.2, Scalar.Red, 3);
//        }
//        private void Facerecognitionkioskmode_Disposed(object sender, EventArgs e)
//        {
//            StopCamera();
//            faceNet?.Dispose();
//        }
//        private void StopCamera()
//        {
//            try
//            {
//                isCameraRunning = false;

//                cameraCts?.Cancel();

//                if (cameraTask != null && !cameraTask.IsCompleted)
//                {
//                    cameraTask.Wait(200);
//                }

//                if (capture != null)
//                {
//                    capture.Release();
//                    capture.Dispose();
//                    capture = null;
//                }

//                lock (previewLock)
//                {
//                    previewBitmap?.Dispose();
//                    previewBitmap = null;
//                }

//                if (previewBox != null && previewBox.IsHandleCreated)
//                {
//                    previewBox.BeginInvoke((Action)(() =>
//                    {
//                        previewBox.Image = null;
//                    }));
//                }
//            }
//            catch
//            {
//                // swallow
//            }
//        }
//        private void InitializeRealtimeClock()
//        {
//            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 1000 };
//            timer.Tick += (s, e) => DisplaySystemTime();
//            timer.Start();
//        }
//        private void AdminAccess_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            using (AdminLoginForm loginForm = new AdminLoginForm())
//            {
//                DialogResult result = loginForm.ShowDialog();

//                if (result == DialogResult.OK && AdminLoginForm.IsAuthenticated)
//                {
//                    if (AdminLoginForm.LoggedInRole == "Owner" ||
//                        AdminLoginForm.LoggedInRole == "SuperAdmin" ||
//                        AdminLoginForm.LoggedInRole == "Admin")
//                    {
//                        try
//                        {
//                            Siticone_hrms.Helpers.AuditLogger.LogEvent(
//                                "Admin Access",
//                                $"{AdminLoginForm.LoggedInRole} accessed HRMS from kiosk",
//                                AdminLoginForm.LoggedInEmail,
//                                true);
//                        }
//                        catch { }

//                        JeffnJessHRMgmtSystem hrms = new JeffnJessHRMgmtSystem();
//                        hrms.Show();
//                    }
//                    else
//                    {
//                        MessageBox.Show(
//                            $"Access denied.\n\n" +
//                            $"Your role: {AdminLoginForm.LoggedInRole}\n" +
//                            $"Required: Owner, SuperAdmin, or Admin",
//                            "Unauthorized Access",
//                            MessageBoxButtons.OK,
//                            MessageBoxIcon.Warning
//                        );
//                        try
//                        {
//                            Siticone_hrms.Helpers.AuditLogger.LogEvent(
//                                "Access Denied",
//                                $"User with role '{AdminLoginForm.LoggedInRole}' attempted admin access",
//                                AdminLoginForm.LoggedInEmail,
//                                false);
//                        }
//                        catch { }
//                    }
//                }
//                else
//                {
//                    if (result == DialogResult.Cancel)
//                    {
//                        return;
//                    }
//                    else
//                    {
//                        MessageBox.Show(
//                            "Authentication failed or was cancelled.",
//                            "Access Denied",
//                            MessageBoxButtons.OK,
//                            MessageBoxIcon.Information
//                        );
//                    }
//                }
//            }
//        }
//        protected override void OnFormClosing(FormClosingEventArgs e)
//        {
//            StopCamera();
//            base.OnFormClosing(e);
//        }
//        private void Campanel_Paint(object sender, PaintEventArgs e) { }
//        private void Currenttimelabel_Click(object sender, EventArgs e) { }
//        private float[] GenerateEmbedding(Mat faceImage)
//        {
//            try
//            {
//                Cv2.Resize(faceImage, faceImage, new OpenCvSharp.Size(112, 112));

//                var blob = new float[1 * 3 * 112 * 112];
//                int index = 0;
//                for (int y = 0; y < 112; y++)
//                {
//                    for (int x = 0; x < 112; x++)
//                    {
//                        var color = faceImage.At<Vec3b>(y, x);
//                        blob[index++] = color[2] / 255.0f; // R
//                        blob[index++] = color[1] / 255.0f; // G
//                        blob[index++] = color[0] / 255.0f; // B
//                    }
//                }

//                var inputTensor = new DenseTensor<float>(blob, new[] { 1, 3, 112, 112 });

//                string modelPath = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release\w600k_mbf.onnx";
//                using (var session = new InferenceSession(modelPath))
//                {
//                    var inputs = new List<NamedOnnxValue>
//                    {
//                        NamedOnnxValue.CreateFromTensor("input.1", inputTensor)
//                    };

//                    using (var results = session.Run(inputs))
//                    {
//                        var embedding = results.First().AsEnumerable<float>().ToArray();
//                        return embedding;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Embedding generation failed: " + ex.Message);
//                return null;
//            }
//        }
//        private float CosineSimilarity(float[] v1, float[] v2)
//        {
//            float dot = 0f, mag1 = 0f, mag2 = 0f;
//            int len = Math.Min(v1.Length, v2.Length);
//            for (int i = 0; i < len; i++)
//            {
//                dot += v1[i] * v2[i];
//                mag1 += v1[i] * v1[i];
//                mag2 += v2[i] * v2[i];
//            }
//            double denom = Math.Sqrt(mag1) * Math.Sqrt(mag2);
//            if (denom <= 1e-12) return 0f;
//            return (float)(dot / denom);
//        }
//        private List<EmployeeFaceData> LoadAllEmployeeEmbeddings()
//        {
//            var list = new List<EmployeeFaceData>();

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(ConnString))
//                {
//                    conn.Open();
//                    string query = "SELECT EmployeeID, FullName, FaceEmbedding FROM Employees WHERE FaceEmbedding IS NOT NULL";
//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    using (SqlDataReader reader = cmd.ExecuteReader())
//                    {
//                        while (reader.Read())
//                        {
//                            int id = reader.GetInt32(0);
//                            string name = reader.GetString(1);
//                            byte[] bytes = (byte[])reader["FaceEmbedding"];

//                            float[] embedding = new float[bytes.Length / 4];
//                            Buffer.BlockCopy(bytes, 0, embedding, 0, bytes.Length);

//                            list.Add(new EmployeeFaceData
//                            {
//                                EmployeeID = id,
//                                Name = name,
//                                Embedding = embedding
//                            });
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Database error: " + ex.Message);
//            }

//            return list;
//        }
//        private static readonly Dictionary<int, DateTime> LastScan = new Dictionary<int, DateTime>();
//        private bool RecordAttendance(int employeeID, string action, out string failReason, out string employeeName, out string displayMessage)
//        {
//            failReason = string.Empty;
//            employeeName = string.Empty;
//            displayMessage = string.Empty;

//            DateTime now = DateTime.Now;
//            DateTime today = now.Date;
//            TimeSpan currentTime = now.TimeOfDay;

//            // DUPLICATE SCAN GUARD
//            if (LastScan.TryGetValue(employeeID, out DateTime last) &&
//                (now - last).TotalSeconds < 30)
//            {
//                failReason = "Duplicate scan prevented. Please wait before scanning again.";
//                return false;
//            }

//            LastScan[employeeID] = now;

//            bool attendanceRecorded = false;

//            using (SqlConnection conn = new SqlConnection(ConnString))
//            {
//                conn.Open();

//                // Get employee name
//                string nameQuery = "SELECT FullName FROM Employees WHERE EmployeeID=@id";
//                using (SqlCommand cmd = new SqlCommand(nameQuery, conn))
//                {
//                    cmd.Parameters.AddWithValue("@id", employeeID);
//                    var result = cmd.ExecuteScalar();
//                    if (result != null)
//                        employeeName = result.ToString();
//                }

//                DateTime? timeIn = null;
//                DateTime? timeOut = null;
//                bool recordExists = false;

//                string check = @"SELECT TimeIn, TimeOut 
//                 FROM Attendance
//                 WHERE EmployeeID=@id AND AttendanceDate=@d";

//                using (SqlCommand c = new SqlCommand(check, conn))
//                {
//                    c.Parameters.AddWithValue("@id", employeeID);
//                    c.Parameters.AddWithValue("@d", today);

//                    using (var r = c.ExecuteReader())
//                    {
//                        if (r.Read())
//                        {
//                            recordExists = true;
//                            if (!r.IsDBNull(0)) timeIn = r.GetDateTime(0);
//                            if (!r.IsDBNull(1)) timeOut = r.GetDateTime(1);
//                        }
//                    }
//                }

//                // TIME IN
//                if (action == "Time In")
//                {
//                    if (timeIn != null)
//                    {
//                        failReason = "Already timed in.";
//                        displayMessage = $"Already timed in at {timeIn.Value:hh:mm tt}";
//                        return false;
//                    }

//                    // CHECK TIME WINDOW
//                    if (currentTime < EarliestTimeIn)
//                    {
//                        failReason = $"Time In not allowed before {EarliestTimeIn:hh\\:mm} AM";
//                        return false;
//                    }

//                    if (currentTime > LateEnd)
//                    {
//                        // Between 9:01 AM and 10:00 AM - Admin Review Required
//                        if (currentTime <= AdminReviewEnd)
//                        {
//                            failReason = "Latest Time In is 9:00 AM. Consult The Owner First.";
//                            displayMessage = "⚠️ Admin Approval Required";
//                            return false;
//                        }
//                        else
//                        {
//                            // After 10:00 AM - Time Out only
//                            failReason = "Time In window closed. Only Time Out is allowed after 10:00 AM.";
//                            return false;
//                        }
//                    }

//                    // Determine if late
//                    bool isLate = currentTime > OnTimeEnd;
//                    int lateMinutes = 0;

//                    if (isLate)
//                    {
//                        lateMinutes = (int)(currentTime - ShiftStart).TotalMinutes;
//                    }

//                    string status = isLate ? "Late" : "Present";
//                    string remarks = status == "Present"
//                        ? "On time"
//                        : $"Late by {lateMinutes} min/s";

//                    if (recordExists)
//                    {
//                        string update = @"UPDATE Attendance
//                  SET TimeIn=@t, Status=@s, Remarks=@r, IsLate=@isLate, LateMinutes=@lateMin
//                  WHERE EmployeeID=@id AND AttendanceDate=@d";
//                        using (SqlCommand cmd = new SqlCommand(update, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@t", now);
//                            cmd.Parameters.AddWithValue("@s", status);
//                            cmd.Parameters.AddWithValue("@r", remarks);
//                            cmd.Parameters.AddWithValue("@isLate", isLate);
//                            cmd.Parameters.AddWithValue("@lateMin", lateMinutes);
//                            cmd.Parameters.AddWithValue("@id", employeeID);
//                            cmd.Parameters.AddWithValue("@d", today);
//                            cmd.ExecuteNonQuery();
//                        }
//                    }
//                    else
//                    {
//                        string insert = @"INSERT INTO Attendance
//                  (EmployeeID, AttendanceDate, TimeIn, Status, Remarks, IsLate, LateMinutes)
//                  VALUES (@id, @d, @t, @s, @r, @isLate, @lateMin)";
//                        using (SqlCommand cmd = new SqlCommand(insert, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@id", employeeID);
//                            cmd.Parameters.AddWithValue("@d", today);
//                            cmd.Parameters.AddWithValue("@t", now);
//                            cmd.Parameters.AddWithValue("@s", status);
//                            cmd.Parameters.AddWithValue("@r", remarks);
//                            cmd.Parameters.AddWithValue("@isLate", isLate);
//                            cmd.Parameters.AddWithValue("@lateMin", lateMinutes);
//                            cmd.ExecuteNonQuery();
//                        }
//                    }

//                    displayMessage = $"Time In: {now:hh:mm:ss tt}";
//                    attendanceRecorded = true;
//                }
//                // TIME OUT
//                else if (action == "Time Out")
//                {
//                    if (timeOut != null)
//                    {
//                        failReason = "Already timed out.";
//                        displayMessage = $"Already timed out at {timeOut.Value:hh:mm tt}";
//                        return false;
//                    }

//                    // CHECK TIME WINDOW (10:01 AM - 6:00 PM)
//                    if (currentTime < TimeOutStart || currentTime > TimeOutEnd)
//                    {
//                        failReason = $"Time Out is only allowed between {TimeOutStart:hh\\:mm} AM and {TimeOutEnd:hh\\:mm} PM";
//                        return false;
//                    }

//                    // Missing Time In case
//                    if (timeIn == null)
//                    {
//                        string status = "Admin Verification Required";
//                        string remarks = "Missing Time In – For Verification";
//                        int missingTimeLogs = 1;

//                        if (recordExists)
//                        {
//                            string update = @"UPDATE Attendance
//                      SET TimeOut=@t, Status=@s, Remarks=@r, MissingTimeLogs=@mtl
//                      WHERE EmployeeID=@id AND AttendanceDate=@d";
//                            using (SqlCommand cmd = new SqlCommand(update, conn))
//                            {
//                                cmd.Parameters.AddWithValue("@t", now);
//                                cmd.Parameters.AddWithValue("@s", status);
//                                cmd.Parameters.AddWithValue("@r", remarks);
//                                cmd.Parameters.AddWithValue("@mtl", missingTimeLogs);
//                                cmd.Parameters.AddWithValue("@id", employeeID);
//                                cmd.Parameters.AddWithValue("@d", today);
//                                cmd.ExecuteNonQuery();
//                            }
//                        }
//                        else
//                        {
//                            string insert = @"INSERT INTO Attendance
//                      (EmployeeID, AttendanceDate, TimeOut, Status, Remarks, MissingTimeLogs)
//                      VALUES (@id, @d, @t, @s, @r, @mtl)";
//                            using (SqlCommand cmd = new SqlCommand(insert, conn))
//                            {
//                                cmd.Parameters.AddWithValue("@id", employeeID);
//                                cmd.Parameters.AddWithValue("@d", today);
//                                cmd.Parameters.AddWithValue("@t", now);
//                                cmd.Parameters.AddWithValue("@s", status);
//                                cmd.Parameters.AddWithValue("@r", remarks);
//                                cmd.Parameters.AddWithValue("@mtl", missingTimeLogs);
//                                cmd.ExecuteNonQuery();
//                            }
//                        }

//                        displayMessage = $"Time Out: {now:hh:mm:ss tt}\n⚠️ Admin Verification Required";
//                        failReason = "Time-out recorded, requires admin verification.";
//                        return true; // Record was saved, but needs admin review
//                    }
//                    else
//                    {
//                        // Normal time out with time in
//                        var (statusFinal, remarksFinal, totalHours, isLate, lateMinutes, isUndertime, undertimeHours, missingLogs) =
//                            ComputeAttendanceStatus(timeIn, now, ShiftStart, ShiftEnd, LunchStart, LunchEnd);

//                        string updateOut = @"UPDATE Attendance
//                     SET TimeOut=@o, Status=@s, TotalHoursWorked=@h, Remarks=@r,
//                         IsLate=@isLate, LateMinutes=@lateMin, 
//                         IsUndertime=@isUndertime, UndertimeHours=@undertimeHrs,
//                         MissingTimeLogs=@mtl
//                     WHERE EmployeeID=@id AND AttendanceDate=@d";

//                        using (SqlCommand cmd = new SqlCommand(updateOut, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@o", now);
//                            cmd.Parameters.AddWithValue("@s", statusFinal);
//                            cmd.Parameters.AddWithValue("@h", totalHours);
//                            cmd.Parameters.AddWithValue("@r", remarksFinal);
//                            cmd.Parameters.AddWithValue("@isLate", isLate);
//                            cmd.Parameters.AddWithValue("@lateMin", lateMinutes);
//                            cmd.Parameters.AddWithValue("@isUndertime", isUndertime);
//                            cmd.Parameters.AddWithValue("@undertimeHrs", undertimeHours);
//                            cmd.Parameters.AddWithValue("@mtl", missingLogs);
//                            cmd.Parameters.AddWithValue("@id", employeeID);
//                            cmd.Parameters.AddWithValue("@d", today);
//                            cmd.ExecuteNonQuery();
//                        }

//                        displayMessage = $"Time Out: {now:hh:mm:ss tt}";
//                        attendanceRecorded = true;
//                    }
//                }
//            }

//            return attendanceRecorded;
//        }
//        private (string status, string remarks, double totalHoursWorked, bool isLate, int lateMinutes,
//                 bool isUndertime, decimal undertimeHours, int missingTimeLogs) ComputeAttendanceStatus(
//            DateTime? timeIn, DateTime? timeOut, TimeSpan shiftStart, TimeSpan shiftEnd,
//            TimeSpan lunchStart, TimeSpan lunchEnd)
//        {
//            int missingTimeLogs = 0;

//            if (!timeIn.HasValue && !timeOut.HasValue)
//            {
//                missingTimeLogs = 2;
//                return ("Absent", "No Time In/Out recorded", 0, false, 0, false, 0, missingTimeLogs);
//            }

//            if (!timeIn.HasValue && timeOut.HasValue)
//            {
//                missingTimeLogs = 1;
//                return ("Admin Verification Required", "Missing Time In – For Verification", 0, false, 0, false, 0, missingTimeLogs);
//            }

//            if (timeIn.HasValue && !timeOut.HasValue)
//            {
//                missingTimeLogs = 1;
//                return ("Admin Verification Required", "Missing Time Out – For Verification", 0, false, 0, false, 0, missingTimeLogs);
//            }

//            bool isLate = timeIn.Value.TimeOfDay > shiftStart;
//            int lateMinutes = 0;

//            if (isLate)
//            {
//                lateMinutes = (int)(timeIn.Value.TimeOfDay - shiftStart).TotalMinutes;
//            }

//            bool isUndertime = timeOut.Value.TimeOfDay < shiftEnd;
//            decimal undertimeHours = 0;

//            if (isUndertime)
//            {
//                undertimeHours = (decimal)(shiftEnd - timeOut.Value.TimeOfDay).TotalHours;
//            }

//            DateTime adjustedTimeIn = timeIn.Value < timeIn.Value.Date + shiftStart
//                ? timeIn.Value.Date + shiftStart
//                : timeIn.Value;
//            DateTime adjustedTimeOut = timeOut.Value > timeOut.Value.Date + shiftEnd
//                ? timeOut.Value.Date + shiftEnd
//                : timeOut.Value;

//            double hoursWorked = (adjustedTimeOut - adjustedTimeIn).TotalHours;

//            if (adjustedTimeIn.TimeOfDay < lunchStart && adjustedTimeOut.TimeOfDay > lunchEnd)
//            {
//                hoursWorked -= 1;
//            }

//            hoursWorked = Math.Max(0, hoursWorked);

//            bool isHalfDay = hoursWorked < 4;

//            if (!isLate && !isUndertime && hoursWorked >= 7)
//                return ("Present", "On time / Full Day – Completed 8 hours", hoursWorked,
//                        isLate, lateMinutes, isUndertime, undertimeHours, missingTimeLogs);

//            if (isLate && !isUndertime && hoursWorked >= 7)
//            {
//                int hrs = lateMinutes / 60;
//                int mins = lateMinutes % 60;
//                string lateText = hrs > 0 ? $"Late by {hrs} hr/s and {mins} min/s" : $"Late by {mins} min/s";
//                return ("Late", lateText, hoursWorked,
//                        isLate, lateMinutes, isUndertime, undertimeHours, missingTimeLogs);
//            }

//            if (!isLate && isUndertime && hoursWorked >= 4)
//            {
//                TimeSpan undertimeBy = shiftEnd - timeOut.Value.TimeOfDay;
//                return ("Present / Undertime", $"Undertime by {undertimeBy.Hours} hr/s and {undertimeBy.Minutes} min/s",
//                        hoursWorked, isLate, lateMinutes, isUndertime, undertimeHours, missingTimeLogs);
//            }

//            if (isLate && isUndertime && hoursWorked >= 4)
//            {
//                TimeSpan lateBy = timeIn.Value.TimeOfDay - shiftStart;
//                TimeSpan undertimeBy = shiftEnd - timeOut.Value.TimeOfDay;
//                return ("Late / Undertime",
//                        $"Late by {lateBy.Minutes} min/s, Undertime by {undertimeBy.Hours} hr/s and {undertimeBy.Minutes} min/s",
//                        hoursWorked, isLate, lateMinutes, isUndertime, undertimeHours, missingTimeLogs);
//            }

//            if (isHalfDay && !isLate)
//                return ("Half-Day – Admin Adjustment Required",
//                        $"Half-Day – Worked {Math.Round(hoursWorked, 2)} hrs", hoursWorked,
//                        isLate, lateMinutes, isUndertime, undertimeHours, missingTimeLogs);

//            if (isHalfDay && isLate)
//            {
//                int hrs = lateMinutes / 60;
//                int mins = lateMinutes % 60;
//                string lateText = hrs > 0 ? $"Late by {hrs} hr/s and {mins} min/s" : $"Late by {mins} min/s";
//                return ("Half-Day – Admin Adjustment Required",
//                        $"{lateText}, Half-Day – Worked {Math.Round(hoursWorked, 2)} hrs",
//                        hoursWorked, isLate, lateMinutes, isUndertime, undertimeHours, missingTimeLogs);
//            }

//            return ("Present", "Attendance recorded", hoursWorked,
//                    isLate, lateMinutes, isUndertime, undertimeHours, missingTimeLogs);
//        }
//        private void UpdateLabelsForEmployee(int employeeID, string employeeName, string action, bool success, string displayMessage)
//        {
//            if (EmpIdLbl.InvokeRequired)
//            {
//                EmpIdLbl.BeginInvoke((Action)(() => UpdateLabelsForEmployee(employeeID, employeeName, action, success, displayMessage)));
//                return;
//            }

//            // Stop any existing timer
//            if (labelResetTimer != null)
//            {
//                labelResetTimer.Stop();
//                labelResetTimer.Dispose();
//            }

//            // Update Employee ID Label
//            EmpIdLbl.Text = $"EMPLOYEE ID: {employeeID}";
//            EmpIdLbl.ForeColor = success ? Color.Green : Color.Red;

//            // Update Employee Name Label
//            if (success)
//            {
//                if (action == "Time In")
//                {
//                    EmployeeName.Text = $"Welcome, {employeeName}";
//                    EmployeeName.ForeColor = Color.Green;
//                }
//                else if (action == "Time Out")
//                {
//                    EmployeeName.Text = $"Goodbye, {employeeName}";
//                    EmployeeName.ForeColor = Color.Green;
//                }
//            }
//            else
//            {
//                EmployeeName.Text = employeeName;
//                EmployeeName.ForeColor = Color.Red;
//            }

//            // Update Status Label with time info
//            AttendanceStatusLbl.Text = displayMessage;
//            AttendanceStatusLbl.ForeColor = success ? Color.Green : Color.Red;

//            // Set up timer to reset labels after 6 seconds
//            labelResetTimer = new System.Windows.Forms.Timer();
//            labelResetTimer.Interval = 6000; // 6 seconds
//            labelResetTimer.Tick += (s, e) =>
//            {
//                ResetLabelsToDefault();
//                labelResetTimer.Stop();
//                labelResetTimer.Dispose();
//                labelResetTimer = null;
//            };
//            labelResetTimer.Start();
//        }
//        private void ResetLabelsToDefault()
//        {
//            if (EmpIdLbl.InvokeRequired)
//            {
//                EmpIdLbl.BeginInvoke((Action)ResetLabelsToDefault);
//                return;
//            }

//            // Reset to default state
//            EmpIdLbl.Text = "EMPLOYEE ID:";
//            EmpIdLbl.ForeColor = Color.White; // Or whatever your default color is

//            EmployeeName.Text = "Ready to Scan";
//            EmployeeName.ForeColor = Color.White; // Or whatever your default color is

//            AttendanceStatusLbl.Text = "Please position your face";
//            AttendanceStatusLbl.ForeColor = Color.White; // Or whatever your default color is
//        }
//        private async void CapturefaceBtn_Click(object sender, EventArgs e)
//        {
//            if (isCaptureInProgress) return;

//            isCaptureInProgress = true;
//            CapturefaceBtn.Enabled = false;

//            try
//            {
//                if (capture == null || !capture.IsOpened())
//                {
//                    MessageBox.Show("Camera not initialized.", "Error");
//                    CapturefaceBtn.Enabled = true;
//                    isCaptureInProgress = false;
//                    return;
//                }

//                using (Mat frame = new Mat())
//                {
//                    lock (captureLock)
//                    {
//                        if (!capture.Read(frame) || frame.Empty())
//                        {
//                            MessageBox.Show("No camera frame detected.", "Camera Error");
//                            CapturefaceBtn.Enabled = true;
//                            isCaptureInProgress = false;
//                            return;
//                        }
//                    }

//                    Cv2.Flip(frame, frame, FlipMode.Y);

//                    Rect[] faces = DetectFacesSafely(frame);

//                    if (faces.Length == 0)
//                    {
//                        MessageBox.Show("❌ No face detected. Please position yourself properly.", "No Face");
//                        CapturefaceBtn.Enabled = true;
//                        isCaptureInProgress = false;
//                        return;
//                    }

//                    var largestFace = faces.OrderByDescending(f => f.Width * f.Height).First();

//                    using (Mat faceROI = new Mat(frame, largestFace))
//                    {
//                        float[] liveEmbedding = GenerateEmbedding(faceROI);

//                        if (liveEmbedding == null)
//                        {
//                            MessageBox.Show("❌ Failed to generate face embedding.", "Error");
//                            CapturefaceBtn.Enabled = true;
//                            isCaptureInProgress = false;
//                            return;
//                        }

//                        var employeeList = LoadAllEmployeeEmbeddings();

//                        if (employeeList.Count == 0)
//                        {
//                            MessageBox.Show("⚠️ No registered employees found in database.", "Database Empty");
//                            CapturefaceBtn.Enabled = true;
//                            isCaptureInProgress = false;
//                            return;
//                        }

//                        float bestSimilarity = 0f;
//                        EmployeeFaceData bestMatch = null;

//                        foreach (var emp in employeeList)
//                        {
//                            float similarity = CosineSimilarity(liveEmbedding, emp.Embedding);
//                            if (similarity > bestSimilarity)
//                            {
//                                bestSimilarity = similarity;
//                                bestMatch = emp;
//                            }
//                        }

//                        if (bestSimilarity < 0.85f)
//                        {
//                            MessageBox.Show($"❌ Face not recognized.\n\nBest match: {bestSimilarity * 100:F2}%\n(Threshold: 85%)",
//                                "Unknown Face");
//                            CapturefaceBtn.Enabled = true;
//                            isCaptureInProgress = false;
//                            return;
//                        }

//                        string employeeName = bestMatch.Name;
//                        int employeeID = bestMatch.EmployeeID;

//                        DateTime now = DateTime.Now;
//                        TimeSpan currentTime = now.TimeOfDay;

//                        using (SqlConnection conn = new SqlConnection(ConnString))
//                        {
//                            conn.Open();
//                            string query = "SELECT TimeIn, TimeOut FROM Attendance WHERE EmployeeID=@id AND AttendanceDate=@date";
//                            using (SqlCommand cmd = new SqlCommand(query, conn))
//                            {
//                                cmd.Parameters.AddWithValue("@id", employeeID);
//                                cmd.Parameters.AddWithValue("@date", now.Date);

//                                DateTime? timeIn = null;
//                                DateTime? timeOut = null;

//                                using (SqlDataReader reader = cmd.ExecuteReader())
//                                {
//                                    if (reader.Read())
//                                    {
//                                        if (!reader.IsDBNull(0)) timeIn = reader.GetDateTime(0);
//                                        if (!reader.IsDBNull(1)) timeOut = reader.GetDateTime(1);
//                                    }
//                                }

//                                string action;

//                                // DETERMINE ACTION BASED ON TIME AND CURRENT STATE
//                                if (timeIn == null)
//                                {
//                                    // No time in yet - check if allowed
//                                    if (currentTime >= EarliestTimeIn && currentTime <= LateEnd)
//                                    {
//                                        action = "Time In";
//                                    }
//                                    else if (currentTime > LateEnd && currentTime <= AdminReviewEnd)
//                                    {
//                                        // Admin review window
//                                        UpdateLabelsForEmployee(employeeID, employeeName, "Time In", false,
//                                            "⚠️ Latest Time In is 9:00 AM");
//                                        MessageBox.Show($"⚠️ Latest Time In is 9:00 AM.\nConsult The Owner First.\n\nEmployee: {employeeName}",
//                                            "Admin Approval Required");
//                                        CapturefaceBtn.Enabled = true;
//                                        isCaptureInProgress = false;
//                                        return;
//                                    }
//                                    else if (currentTime >= TimeOutStart && currentTime <= TimeOutEnd)
//                                    {
//                                        // After 10:01 AM - only timeout allowed (will be flagged for verification)
//                                        action = "Time Out";
//                                    }
//                                    else
//                                    {
//                                        UpdateLabelsForEmployee(employeeID, employeeName, "", false,
//                                            "❌ Attendance window closed");
//                                        MessageBox.Show($"❌ Attendance window closed.\n\nEmployee: {employeeName}",
//                                            "Outside Operating Hours");
//                                        CapturefaceBtn.Enabled = true;
//                                        isCaptureInProgress = false;
//                                        return;
//                                    }
//                                }
//                                else if (timeOut == null)
//                                {
//                                    // Already timed in - only Time Out allowed
//                                    if (currentTime >= TimeOutStart && currentTime <= TimeOutEnd)
//                                    {
//                                        action = "Time Out";
//                                    }
//                                    else
//                                    {
//                                        UpdateLabelsForEmployee(employeeID, employeeName, "Time Out", false,
//                                            "❌ Time Out: 10:01 AM - 6:00 PM only");
//                                        MessageBox.Show($"❌ Time Out is only allowed between 10:01 AM and 6:00 PM.\n\nEmployee: {employeeName}",
//                                            "Outside Time Out Window");
//                                        CapturefaceBtn.Enabled = true;
//                                        isCaptureInProgress = false;
//                                        return;
//                                    }
//                                }
//                                else
//                                {
//                                    // Already completed
//                                    UpdateLabelsForEmployee(employeeID, employeeName, "", false,
//                                        "✅ Already completed for today");
//                                    MessageBox.Show($"✅ Already completed attendance for today.\n\nEmployee: {employeeName}",
//                                        "Already Complete");
//                                    CapturefaceBtn.Enabled = true;
//                                    isCaptureInProgress = false;
//                                    return;
//                                }

//                                // RECORD ATTENDANCE
//                                bool success = RecordAttendance(employeeID, action, out string failReason, out string empName, out string displayMsg);

//                                // Update the labels (will auto-reset after 6 seconds)
//                                UpdateLabelsForEmployee(employeeID, employeeName, action, success, displayMsg);

//                                if (success)
//                                {
//                                    MessageBox.Show($"✅ {action} successful!\n\nEmployee: {employeeName}\n{displayMsg}",
//                                        "Attendance Recorded");

//                                    // Only apply cooldown for successful scans
//                                    await Task.Delay(5000);
//                                }
//                                else
//                                {
//                                    if (!string.IsNullOrEmpty(displayMsg))
//                                    {
//                                        MessageBox.Show($"ℹ️ {displayMsg}\n\nReason: {failReason}", "Notice");
//                                    }
//                                    else
//                                    {
//                                        MessageBox.Show($"❌ {action} failed.\n\nReason: {failReason}", "Failed");
//                                    }
//                                    // No cooldown for failed attempts - allow immediate retry
//                                }
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error: " + ex.Message, "Exception");
//            }
//            finally
//            {
//                CapturefaceBtn.Enabled = true;
//                isCaptureInProgress = false;
//            }
//        }
//    }
//}


//pinakaworking before liveness detections

//using AForge.Video.DirectShow;
//using OpenCvSharp;
//using OpenCvSharp.Dnn;
//using OpenCvSharp.Extensions;
//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using Microsoft.ML.OnnxRuntime;
//using Microsoft.ML.OnnxRuntime.Tensors;
//using System.Data.SqlClient;

//using OcvSize = OpenCvSharp.Size;

//namespace Siticone_hrms
//{
//    public partial class Facerecognitionkioskmode : Form
//    {
//        private FaceGuideOverlay _faceGuide;
//        public DateTime CurrentTime { get; private set; }
//        private System.Windows.Forms.Timer labelResetTimer;

//        private VideoCapture capture;
//        private PictureBox previewBox;
//        private volatile bool isCameraRunning = false;
//        private Task cameraTask;
//        private CancellationTokenSource cameraCts;
//        private Net faceNet;

//        private Rect smoothedFace = new Rect();
//        private bool hasFace = false;

//        private readonly int dimThresholdSeconds = 15;
//        private readonly int sleepThresholdSeconds = 30;
//        private readonly int normalDetectionInterval = 5;
//        private readonly int dimDetectionInterval = 30;

//        private DateTime lastFaceTime;
//        private bool isDimMode = false;
//        private bool isSleepMode = false;
//        private bool isWakingUp = false;
//        private int detectionInterval;

//        private double wakeBrightness = 0.3;
//        private int wakeFaceCounter = 0;
//        private DateTime sleepStartTime;

//        private Dictionary<int, string> LastAttendanceAction = new Dictionary<int, string>();

//        private readonly TimeSpan EarliestTimeIn = new TimeSpan(7, 0, 0);
//        private readonly TimeSpan OnTimeStart = new TimeSpan(7, 0, 0);
//        private readonly TimeSpan OnTimeEnd = new TimeSpan(8, 0, 0);
//        private readonly TimeSpan LateStart = new TimeSpan(8, 1, 0);
//        private readonly TimeSpan LateEnd = new TimeSpan(9, 0, 0);
//        private readonly TimeSpan AdminReviewStart = new TimeSpan(9, 1, 0);
//        private readonly TimeSpan AdminReviewEnd = new TimeSpan(10, 0, 0);
//        private readonly TimeSpan TimeOutStart = new TimeSpan(10, 1, 0);
//        private readonly TimeSpan TimeOutEnd = new TimeSpan(18, 0, 0);

//        private readonly TimeSpan ShiftStart = new TimeSpan(8, 0, 0);
//        private readonly TimeSpan ShiftEnd = new TimeSpan(17, 0, 0);
//        private readonly TimeSpan LunchStart = new TimeSpan(12, 0, 0);
//        private readonly TimeSpan LunchEnd = new TimeSpan(13, 0, 0);

//        private byte[] lastFaceFrameHash = null;
//        private DateTime lastFaceFrameTime = DateTime.MinValue;
//        private readonly int replayCooldownSeconds = 5;
//        private bool timeInCooldownActive = false;
//        private readonly object captureLock = new object();
//        private Bitmap reusablePreviewBitmap = null;
//        private bool isCaptureInProgress = false;
//        private Bitmap previewBitmap;
//        private readonly object previewLock = new object();
//        private volatile bool isRendering = false;

//        private DateTime lastFrameTime = DateTime.MinValue;
//        private const int TargetFrameIntervalMs = 140;

//        private const string ConnString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;Integrated Security=True;Connect Timeout=30";
//        private readonly decimal PenaltyPerMinute = 1.00m;
//        private readonly decimal MissingLogPenalty = 50.00m;

//        public Facerecognitionkioskmode()
//        {
//            InitializeComponent();
//            this.Disposed += Facerecognitionkioskmode_Disposed;
//        }

//        public enum AttendanceAction
//        {
//            TimeIn,
//            TimeOut,
//            AdminReview,
//            Block
//        }

//        public enum AttendanceState
//        {
//            None = 0,
//            NoLog = 1,
//            TimedIn = 2,
//            TimedOut = 3,
//            Completed = 4,
//            HalfDay = 5,
//            Undertime = 6,
//            MissingTimeIn = 7,
//            AdminReview = 8,
//            ForVerification = 9,
//            Blocked = 10,
//        }

//        private AttendanceAction DecideAttendanceAction(AttendanceState state, TimeSpan now)
//        {
//            now = new TimeSpan(now.Hours, now.Minutes, 0);

//            switch (state)
//            {
//                case AttendanceState.NoLog:
//                    if (now >= EarliestTimeIn && now <= LateEnd)
//                        return AttendanceAction.TimeIn;

//                    if (now >= AdminReviewStart && now <= AdminReviewEnd)
//                        return AttendanceAction.AdminReview;

//                    if (now >= TimeOutStart && now <= TimeOutEnd)
//                        return AttendanceAction.TimeOut;

//                    return AttendanceAction.Block;

//                case AttendanceState.TimedIn:
//                    return AttendanceAction.TimeOut;

//                case AttendanceState.Completed:
//                case AttendanceState.TimedOut:
//                    return AttendanceAction.Block;

//                default:
//                    return AttendanceAction.Block;
//            }
//        }

//        public class EmployeeFaceData
//        {
//            public int EmployeeID { get; set; }
//            public string Name { get; set; }
//            public float[] Embedding { get; set; }
//        }

//        private byte[] ComputeFrameHash(Mat frame)
//        {
//            using (var resized = new Mat())
//            {
//                Cv2.Resize(frame, resized, new OcvSize(64, 64));
//                return resized.ImEncode(".bmp");
//            }
//        }

//        public void SetCurrentTime()
//        {
//            CurrentTime = DateTime.Now;
//        }

//        public void DisplaySystemTime()
//        {
//            Currenttime.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy | hh:mm:ss tt");
//        }

//        private void Facerecognitionkioskmode_Load(object sender, EventArgs e)
//        {
//            StopCamera();
//            faceNet?.Dispose();

//            try
//            {
//                string modelDir = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release";
//                string modelFile = Path.Combine(modelDir, "res10_300x300_ssd_iter_140000_fp16.caffemodel");
//                string configFile = Path.Combine(modelDir, "deploy.prototxt");

//                if (!File.Exists(modelFile) || !File.Exists(configFile))
//                {
//                    MessageBox.Show(
//                        $"❌ DNN model or config file not found!\n\nExpected:\n{modelFile}\n{configFile}",
//                        "Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                faceNet = CvDnn.ReadNetFromCaffe(configFile, modelFile);

//                // CRITICAL: Initialize face guide with Campanel dimensions (680x389 from designer)
//                // This ensures the oval guide is properly sized and centered for the display
//                _faceGuide = new FaceGuideOverlay(680, 389);

//                SetCurrentTime();
//                InitializeRealtimeClock();

//                lastFaceTime = DateTime.Now;
//                sleepStartTime = DateTime.Now;

//                InitializeCameraPreview();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error initializing DNN: " + ex.Message);
//            }
//        }

//        public void InitializeCameraPreview()
//        {
//            if (previewBox == null)
//            {
//                previewBox = new PictureBox
//                {
//                    Dock = DockStyle.Fill,
//                    BackColor = Color.Black,
//                    SizeMode = PictureBoxSizeMode.StretchImage // Use StretchImage to fill entire panel
//                };

//                // IMPORTANT: Use Campanel (the panel where camera should be displayed)
//                Campanel.Controls.Add(previewBox);
//                Campanel.Controls.SetChildIndex(previewBox, 0);
//            }

//            int cameraIndex = GetCameraIndexByName("eMeet");
//            if (cameraIndex == -1)
//            {
//                MessageBox.Show("eMeet webcam not found. Please connect it first.");
//                return;
//            }

//            StartCamera(cameraIndex);
//        }
//        private int GetCameraIndexByName(string keyword)
//        {
//            var videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
//            for (int i = 0; i < videoDevices.Count; i++)
//            {
//                if (videoDevices[i].Name.ToLower().Contains(keyword.ToLower()))
//                    return i;
//            }
//            return -1;
//        }

//        private void StartCamera(int selectedCameraIndex)
//        {
//            try
//            {
//                StopCamera();

//                capture = new VideoCapture(selectedCameraIndex);
//                if (!capture.IsOpened())
//                {
//                    MessageBox.Show("Unable to open camera. Make sure your eMeet webcam is connected!");
//                    return;
//                }

//                // Set camera to capture at a resolution closer to display panel size
//                capture.Set(VideoCaptureProperties.FrameWidth, 680);
//                capture.Set(VideoCaptureProperties.FrameHeight, 480);
//                capture.Set(VideoCaptureProperties.Fps, 10);

//                detectionInterval = normalDetectionInterval;
//                smoothedFace = new Rect();
//                hasFace = false;
//                isDimMode = false;
//                isSleepMode = false;
//                isWakingUp = false;
//                lastFaceTime = DateTime.Now;
//                wakeBrightness = 1.0;
//                wakeFaceCounter = 0;

//                isCameraRunning = true;
//                cameraCts = new CancellationTokenSource();
//                var token = cameraCts.Token;

//                cameraTask = Task.Run(() => CameraLoop(token), token);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error starting camera: " + ex.Message);
//            }
//        }

//        private void CameraLoop(CancellationToken token)
//        {
//            Mat frame = new Mat();
//            Mat resizedFrame = new Mat();
//            Mat displayFrame = new Mat();
//            int frameCounter = 0;

//            try
//            {
//                while (!token.IsCancellationRequested && isCameraRunning)
//                {
//                    bool success;
//                    lock (captureLock)
//                    {
//                        if (capture == null || !capture.IsOpened())
//                        {
//                            Thread.Sleep(100);
//                            continue;
//                        }
//                        success = capture.Read(frame);
//                    }

//                    if (!success || frame.Empty())
//                    {
//                        Thread.Sleep(10);
//                        continue;
//                    }

//                    Cv2.Flip(frame, frame, FlipMode.Y);

//                    // Resize frame to match Campanel dimensions (680x389)
//                    Cv2.Resize(frame, resizedFrame, new OcvSize(680, 389));

//                    frameCounter++;
//                    bool shouldDetectFace = frameCounter % 5 == 0;

//                    if (shouldDetectFace)
//                    {
//                        TimeSpan idleTime = DateTime.Now - lastFaceTime;

//                        if (!isDimMode && idleTime.TotalSeconds > dimThresholdSeconds &&
//                            idleTime.TotalSeconds <= sleepThresholdSeconds)
//                        {
//                            isDimMode = true;
//                            isSleepMode = false;
//                        }
//                        else if (isDimMode && idleTime.TotalSeconds <= dimThresholdSeconds)
//                        {
//                            isDimMode = false;
//                        }
//                        else if (!isSleepMode && idleTime.TotalSeconds > sleepThresholdSeconds)
//                        {
//                            isSleepMode = true;
//                            isDimMode = false;
//                            sleepStartTime = DateTime.Now;
//                        }

//                        // Detect faces on resized frame
//                        Rect[] faces = DetectFacesSafely(resizedFrame);

//                        if (faces.Length > 0)
//                        {
//                            isSleepMode = false;
//                            isDimMode = false;
//                            lastFaceTime = DateTime.Now;

//                            var largestFace = faces.OrderByDescending(f => f.Width * f.Height).First();

//                            smoothedFace = hasFace
//                                ? new Rect(
//                                    (largestFace.X + smoothedFace.X) / 2,
//                                    (largestFace.Y + smoothedFace.Y) / 2,
//                                    (largestFace.Width + smoothedFace.Width) / 2,
//                                    (largestFace.Height + smoothedFace.Height) / 2)
//                                : largestFace;
//                            hasFace = true;
//                        }
//                        else
//                        {
//                            hasFace = false;
//                        }
//                    }

//                    resizedFrame.CopyTo(displayFrame);

//                    // Apply power-saving modes OR face guide
//                    if (isSleepMode && !hasFace)
//                    {
//                        displayFrame *= 0.3;
//                        PutCenteredText(displayFrame, "SLEEP MODE");
//                    }
//                    else if (isDimMode && !hasFace)
//                    {
//                        displayFrame *= 0.7;
//                    }
//                    else
//                    {
//                        // Normal mode - draw face guide
//                        if (_faceGuide != null)
//                        {
//                            try
//                            {
//                                _faceGuide.DrawGuide(displayFrame, hasFace ? smoothedFace : (Rect?)null, showInstructions: true);
//                            }
//                            catch (Exception ex)
//                            {
//                                Console.WriteLine("Face guide error: " + ex.Message);
//                            }
//                        }
//                    }

//                    try
//                    {
//                        DisplayFrameForPreview(displayFrame);
//                    }
//                    catch (Exception ex)
//                    {
//                        Console.WriteLine("Display error: " + ex.Message);
//                    }

//                    Thread.Sleep(TargetFrameIntervalMs);
//                }
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine("Camera loop error: " + ex.Message);
//            }
//            finally
//            {
//                frame?.Dispose();
//                resizedFrame?.Dispose();
//                displayFrame?.Dispose();
//            }
//        }


//        private Rect[] DetectFacesSafely(Mat frame)
//        {
//            try
//            {
//                using (Mat blob = CvDnn.BlobFromImage(frame, 1.0,
//                    new OcvSize(300, 300),
//                    new Scalar(104, 177, 123), false, false))
//                {
//                    lock (faceNet)
//                    {
//                        faceNet.SetInput(blob);
//                        using (Mat detections = faceNet.Forward())
//                        {
//                            var faces = new List<Rect>();
//                            for (int i = 0; i < detections.Size(2); i++)
//                            {
//                                float confidence = detections.At<float>(0, 0, i, 2);
//                                if (confidence > 0.5f)
//                                {
//                                    int x1 = (int)(detections.At<float>(0, 0, i, 3) * frame.Width);
//                                    int y1 = (int)(detections.At<float>(0, 0, i, 4) * frame.Height);
//                                    int x2 = (int)(detections.At<float>(0, 0, i, 5) * frame.Width);
//                                    int y2 = (int)(detections.At<float>(0, 0, i, 6) * frame.Height);
//                                    faces.Add(new Rect(x1, y1, x2 - x1, y2 - y1));
//                                }
//                            }
//                            return faces.ToArray();
//                        }
//                    }
//                }
//            }
//            catch
//            {
//                return Array.Empty<Rect>();
//            }
//        }

//        private void DisplayFrameForPreview(Mat frame)
//        {
//            if (previewBox == null || previewBox.IsDisposed || frame == null || frame.Empty())
//                return;

//            try
//            {
//                // Convert Mat to Bitmap
//                Bitmap newBitmap = BitmapConverter.ToBitmap(frame);

//                if (previewBox.InvokeRequired)
//                {
//                    // Use Invoke instead of BeginInvoke to ensure proper synchronization
//                    previewBox.Invoke((Action)(() =>
//                    {
//                        try
//                        {
//                            var oldImage = previewBox.Image;
//                            previewBox.Image = newBitmap;
//                            oldImage?.Dispose();
//                        }
//                        catch (Exception ex)
//                        {
//                            Console.WriteLine("UI update error: " + ex.Message);
//                            newBitmap?.Dispose();
//                        }
//                    }));
//                }
//                else
//                {
//                    var oldImage = previewBox.Image;
//                    previewBox.Image = newBitmap;
//                    oldImage?.Dispose();
//                }
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine("Display frame error: " + ex.Message);
//            }
//        }

//        private void PutCenteredText(Mat mat, string text)
//        {
//            Cv2.PutText(mat, text,
//                new OpenCvSharp.Point(mat.Width / 4, mat.Height / 2),
//                HersheyFonts.HersheySimplex, 1.2, Scalar.Red, 3);
//        }

//        private void Facerecognitionkioskmode_Disposed(object sender, EventArgs e)
//        {
//            StopCamera();
//            faceNet?.Dispose();
//        }

//        private void StopCamera()
//        {
//            try
//            {
//                // Signal camera loop to stop
//                isCameraRunning = false;

//                // Cancel the token
//                cameraCts?.Cancel();

//                // Wait for camera task to complete (with timeout)
//                if (cameraTask != null && !cameraTask.IsCompleted)
//                {
//                    if (!cameraTask.Wait(1000)) // Wait max 1 second
//                    {
//                        Console.WriteLine("Camera task did not complete in time");
//                    }
//                }

//                // Release and dispose camera
//                lock (captureLock)
//                {
//                    if (capture != null)
//                    {
//                        try
//                        {
//                            if (capture.IsOpened())
//                            {
//                                capture.Release();
//                            }
//                            capture.Dispose();
//                        }
//                        catch (Exception ex)
//                        {
//                            Console.WriteLine("Error releasing camera: " + ex.Message);
//                        }
//                        finally
//                        {
//                            capture = null;
//                        }
//                    }
//                }

//                // Clear preview bitmap
//                lock (previewLock)
//                {
//                    previewBitmap?.Dispose();
//                    previewBitmap = null;
//                }

//                // Clear preview box image
//                if (previewBox != null && !previewBox.IsDisposed)
//                {
//                    if (previewBox.InvokeRequired)
//                    {
//                        try
//                        {
//                            previewBox.Invoke((Action)(() =>
//                            {
//                                var oldImage = previewBox.Image;
//                                previewBox.Image = null;
//                                oldImage?.Dispose();
//                            }));
//                        }
//                        catch (Exception ex)
//                        {
//                            Console.WriteLine("Error clearing preview: " + ex.Message);
//                        }
//                    }
//                    else
//                    {
//                        var oldImage = previewBox.Image;
//                        previewBox.Image = null;
//                        oldImage?.Dispose();
//                    }
//                }

//                // Dispose cancellation token source
//                cameraCts?.Dispose();
//                cameraCts = null;

//                cameraTask = null;
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine("StopCamera error: " + ex.Message);
//            }
//        }
//        private void InitializeRealtimeClock()
//        {
//            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 1000 };
//            timer.Tick += (s, e) => DisplaySystemTime();
//            timer.Start();
//        }

//        private void AdminAccess_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            using (AdminLoginForm loginForm = new AdminLoginForm())
//            {
//                DialogResult result = loginForm.ShowDialog();

//                if (result == DialogResult.OK && AdminLoginForm.IsAuthenticated)
//                {
//                    if (AdminLoginForm.LoggedInRole == "Owner" ||
//                        AdminLoginForm.LoggedInRole == "SuperAdmin" ||
//                        AdminLoginForm.LoggedInRole == "Admin")
//                    {
//                        try
//                        {
//                            Siticone_hrms.Helpers.AuditLogger.LogEvent(
//                                "Admin Access",
//                                $"{AdminLoginForm.LoggedInRole} accessed HRMS from kiosk",
//                                AdminLoginForm.LoggedInEmail,
//                                true);
//                        }
//                        catch { }

//                        JeffnJessHRMgmtSystem hrms = new JeffnJessHRMgmtSystem();
//                        hrms.Show();
//                    }
//                    else
//                    {
//                        MessageBox.Show(
//                            $"Access denied.\n\n" +
//                            $"Your role: {AdminLoginForm.LoggedInRole}\n" +
//                            $"Required: Owner, SuperAdmin, or Admin",
//                            "Unauthorized Access",
//                            MessageBoxButtons.OK,
//                            MessageBoxIcon.Warning
//                        );
//                        try
//                        {
//                            Siticone_hrms.Helpers.AuditLogger.LogEvent(
//                                "Access Denied",
//                                $"User with role '{AdminLoginForm.LoggedInRole}' attempted admin access",
//                                AdminLoginForm.LoggedInEmail,
//                                false);
//                        }
//                        catch { }
//                    }
//                }
//                else
//                {
//                    if (result == DialogResult.Cancel)
//                    {
//                        return;
//                    }
//                    else
//                    {
//                        MessageBox.Show(
//                            "Authentication failed or was cancelled.",
//                            "Access Denied",
//                            MessageBoxButtons.OK,
//                            MessageBoxIcon.Information
//                        );
//                    }
//                }
//            }
//        }

//        protected override void OnFormClosing(FormClosingEventArgs e)
//        {
//            StopCamera();
//            base.OnFormClosing(e);
//        }

//        private void Campanel_Paint(object sender, PaintEventArgs e) { }
//        private void Currenttimelabel_Click(object sender, EventArgs e) { }

//        private float[] GenerateEmbedding(Mat faceImage)
//        {
//            try
//            {
//                Cv2.Resize(faceImage, faceImage, new OpenCvSharp.Size(112, 112));

//                var blob = new float[1 * 3 * 112 * 112];
//                int index = 0;
//                for (int y = 0; y < 112; y++)
//                {
//                    for (int x = 0; x < 112; x++)
//                    {
//                        var color = faceImage.At<Vec3b>(y, x);
//                        blob[index++] = color[2] / 255.0f;
//                        blob[index++] = color[1] / 255.0f;
//                        blob[index++] = color[0] / 255.0f;
//                    }
//                }

//                var inputTensor = new DenseTensor<float>(blob, new[] { 1, 3, 112, 112 });

//                string modelPath = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release\w600k_mbf.onnx";
//                using (var session = new InferenceSession(modelPath))
//                {
//                    var inputs = new List<NamedOnnxValue>
//                    {
//                        NamedOnnxValue.CreateFromTensor("input.1", inputTensor)
//                    };

//                    using (var results = session.Run(inputs))
//                    {
//                        var embedding = results.First().AsEnumerable<float>().ToArray();
//                        return embedding;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Embedding generation failed: " + ex.Message);
//                return null;
//            }
//        }

//        private float CosineSimilarity(float[] v1, float[] v2)
//        {
//            float dot = 0f, mag1 = 0f, mag2 = 0f;
//            int len = Math.Min(v1.Length, v2.Length);
//            for (int i = 0; i < len; i++)
//            {
//                dot += v1[i] * v2[i];
//                mag1 += v1[i] * v1[i];
//                mag2 += v2[i] * v2[i];
//            }
//            double denom = Math.Sqrt(mag1) * Math.Sqrt(mag2);
//            if (denom <= 1e-12) return 0f;
//            return (float)(dot / denom);
//        }

//        private List<EmployeeFaceData> LoadAllEmployeeEmbeddings()
//        {
//            var list = new List<EmployeeFaceData>();

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(ConnString))
//                {
//                    conn.Open();
//                    string query = "SELECT EmployeeID, FullName, FaceEmbedding FROM Employees WHERE FaceEmbedding IS NOT NULL";
//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    using (SqlDataReader reader = cmd.ExecuteReader())
//                    {
//                        while (reader.Read())
//                        {
//                            int id = reader.GetInt32(0);
//                            string name = reader.GetString(1);
//                            byte[] bytes = (byte[])reader["FaceEmbedding"];

//                            float[] embedding = new float[bytes.Length / 4];
//                            Buffer.BlockCopy(bytes, 0, embedding, 0, bytes.Length);

//                            list.Add(new EmployeeFaceData
//                            {
//                                EmployeeID = id,
//                                Name = name,
//                                Embedding = embedding
//                            });
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Database error: " + ex.Message);
//            }

//            return list;
//        }

//        private static readonly Dictionary<int, DateTime> LastScan = new Dictionary<int, DateTime>();

//        private bool RecordAttendance(int employeeID, string action, out string failReason, out string employeeName, out string displayMessage)
//        {
//            failReason = string.Empty;
//            employeeName = string.Empty;
//            displayMessage = string.Empty;

//            DateTime now = DateTime.Now;
//            DateTime today = now.Date;
//            TimeSpan currentTime = now.TimeOfDay;

//            if (LastScan.TryGetValue(employeeID, out DateTime last) &&
//                (now - last).TotalSeconds < 30)
//            {
//                failReason = "Duplicate scan prevented. Please wait before scanning again.";
//                return false;
//            }

//            LastScan[employeeID] = now;

//            bool attendanceRecorded = false;

//            using (SqlConnection conn = new SqlConnection(ConnString))
//            {
//                conn.Open();

//                string nameQuery = "SELECT FullName FROM Employees WHERE EmployeeID=@id";
//                using (SqlCommand cmd = new SqlCommand(nameQuery, conn))
//                {
//                    cmd.Parameters.AddWithValue("@id", employeeID);
//                    var result = cmd.ExecuteScalar();
//                    if (result != null)
//                        employeeName = result.ToString();
//                }

//                DateTime? timeIn = null;
//                DateTime? timeOut = null;
//                bool recordExists = false;

//                string check = @"SELECT TimeIn, TimeOut 
//                 FROM Attendance
//                 WHERE EmployeeID=@id AND AttendanceDate=@d";

//                using (SqlCommand c = new SqlCommand(check, conn))
//                {
//                    c.Parameters.AddWithValue("@id", employeeID);
//                    c.Parameters.AddWithValue("@d", today);

//                    using (var r = c.ExecuteReader())
//                    {
//                        if (r.Read())
//                        {
//                            recordExists = true;
//                            if (!r.IsDBNull(0)) timeIn = r.GetDateTime(0);
//                            if (!r.IsDBNull(1)) timeOut = r.GetDateTime(1);
//                        }
//                    }
//                }

//                if (action == "Time In")
//                {
//                    if (timeIn != null)
//                    {
//                        failReason = "Already timed in.";
//                        displayMessage = $"Already timed in at {timeIn.Value:hh:mm tt}";
//                        return false;
//                    }

//                    if (currentTime < EarliestTimeIn)
//                    {
//                        failReason = $"Time In not allowed before {EarliestTimeIn:hh\\:mm} AM";
//                        return false;
//                    }

//                    if (currentTime > LateEnd)
//                    {
//                        if (currentTime <= AdminReviewEnd)
//                        {
//                            failReason = "Latest Time In is 9:00 AM. Consult The Owner First.";
//                            displayMessage = "⚠️ Admin Approval Required";
//                            return false;
//                        }
//                        else
//                        {
//                            failReason = "Time In window closed. Only Time Out is allowed after 10:00 AM.";
//                            return false;
//                        }
//                    }

//                    bool isLate = currentTime > OnTimeEnd;
//                    int lateMinutes = 0;

//                    if (isLate)
//                    {
//                        lateMinutes = (int)(currentTime - ShiftStart).TotalMinutes;
//                    }

//                    string status = isLate ? "Late" : "Present";
//                    string remarks = status == "Present"
//                        ? "On time"
//                        : $"Late by {lateMinutes} min/s";

//                    if (recordExists)
//                    {
//                        string update = @"UPDATE Attendance
//                  SET TimeIn=@t, Status=@s, Remarks=@r, IsLate=@isLate, LateMinutes=@lateMin
//                  WHERE EmployeeID=@id AND AttendanceDate=@d";
//                        using (SqlCommand cmd = new SqlCommand(update, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@t", now);
//                            cmd.Parameters.AddWithValue("@s", status);
//                            cmd.Parameters.AddWithValue("@r", remarks);
//                            cmd.Parameters.AddWithValue("@isLate", isLate);
//                            cmd.Parameters.AddWithValue("@lateMin", lateMinutes);
//                            cmd.Parameters.AddWithValue("@id", employeeID);
//                            cmd.Parameters.AddWithValue("@d", today);
//                            cmd.ExecuteNonQuery();
//                        }
//                    }
//                    else
//                    {
//                        string insert = @"INSERT INTO Attendance
//                  (EmployeeID, AttendanceDate, TimeIn, Status, Remarks, IsLate, LateMinutes)
//                  VALUES (@id, @d, @t, @s, @r, @isLate, @lateMin)";
//                        using (SqlCommand cmd = new SqlCommand(insert, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@id", employeeID);
//                            cmd.Parameters.AddWithValue("@d", today);
//                            cmd.Parameters.AddWithValue("@t", now);
//                            cmd.Parameters.AddWithValue("@s", status);
//                            cmd.Parameters.AddWithValue("@r", remarks);
//                            cmd.Parameters.AddWithValue("@isLate", isLate);
//                            cmd.Parameters.AddWithValue("@lateMin", lateMinutes);
//                            cmd.ExecuteNonQuery();
//                        }
//                    }

//                    displayMessage = $"Time In: {now:hh:mm:ss tt}";
//                    attendanceRecorded = true;
//                }
//                else if (action == "Time Out")
//                {
//                    if (timeOut != null)
//                    {
//                        failReason = "Already timed out.";
//                        displayMessage = $"Already timed out at {timeOut.Value:hh:mm tt}";
//                        return false;
//                    }

//                    if (currentTime < TimeOutStart || currentTime > TimeOutEnd)
//                    {
//                        failReason = $"Time Out is only allowed between {TimeOutStart:hh\\:mm} AM and {TimeOutEnd:hh\\:mm} PM";
//                        return false;
//                    }

//                    if (timeIn == null)
//                    {
//                        string status = "Admin Verification Required";
//                        string remarks = "Missing Time In – For Verification";
//                        int missingTimeLogs = 1;

//                        if (recordExists)
//                        {
//                            string update = @"UPDATE Attendance
//                      SET TimeOut=@t, Status=@s, Remarks=@r, MissingTimeLogs=@mtl
//                      WHERE EmployeeID=@id AND AttendanceDate=@d";
//                            using (SqlCommand cmd = new SqlCommand(update, conn))
//                            {
//                                cmd.Parameters.AddWithValue("@t", now);
//                                cmd.Parameters.AddWithValue("@s", status);
//                                cmd.Parameters.AddWithValue("@r", remarks);
//                                cmd.Parameters.AddWithValue("@mtl", missingTimeLogs);
//                                cmd.Parameters.AddWithValue("@id", employeeID);
//                                cmd.Parameters.AddWithValue("@d", today);
//                                cmd.ExecuteNonQuery();
//                            }
//                        }
//                        else
//                        {
//                            string insert = @"INSERT INTO Attendance
//                      (EmployeeID, AttendanceDate, TimeOut, Status, Remarks, MissingTimeLogs)
//                      VALUES (@id, @d, @t, @s, @r, @mtl)";
//                            using (SqlCommand cmd = new SqlCommand(insert, conn))
//                            {
//                                cmd.Parameters.AddWithValue("@id", employeeID);
//                                cmd.Parameters.AddWithValue("@d", today);
//                                cmd.Parameters.AddWithValue("@t", now);
//                                cmd.Parameters.AddWithValue("@s", status);
//                                cmd.Parameters.AddWithValue("@r", remarks);
//                                cmd.Parameters.AddWithValue("@mtl", missingTimeLogs);
//                                cmd.ExecuteNonQuery();
//                            }
//                        }

//                        displayMessage = $"Time Out: {now:hh:mm:ss tt}\n⚠️ Admin Verification Required";
//                        failReason = "Time-out recorded, requires admin verification.";
//                        return true;
//                    }
//                    else
//                    {
//                        var (statusFinal, remarksFinal, totalHours, isLate, lateMinutes, isUndertime, undertimeHours, missingLogs) =
//                            ComputeAttendanceStatus(timeIn, now, ShiftStart, ShiftEnd, LunchStart, LunchEnd);

//                        string updateOut = @"UPDATE Attendance
//                     SET TimeOut=@o, Status=@s, TotalHoursWorked=@h, Remarks=@r,
//                         IsLate=@isLate, LateMinutes=@lateMin, 
//                         IsUndertime=@isUndertime, UndertimeHours=@undertimeHrs,
//                         MissingTimeLogs=@mtl
//                     WHERE EmployeeID=@id AND AttendanceDate=@d";

//                        using (SqlCommand cmd = new SqlCommand(updateOut, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@o", now);
//                            cmd.Parameters.AddWithValue("@s", statusFinal);
//                            cmd.Parameters.AddWithValue("@h", totalHours);
//                            cmd.Parameters.AddWithValue("@r", remarksFinal);
//                            cmd.Parameters.AddWithValue("@isLate", isLate);
//                            cmd.Parameters.AddWithValue("@lateMin", lateMinutes);
//                            cmd.Parameters.AddWithValue("@isUndertime", isUndertime);
//                            cmd.Parameters.AddWithValue("@undertimeHrs", undertimeHours);
//                            cmd.Parameters.AddWithValue("@mtl", missingLogs);
//                            cmd.Parameters.AddWithValue("@id", employeeID);
//                            cmd.Parameters.AddWithValue("@d", today);
//                            cmd.ExecuteNonQuery();
//                        }

//                        displayMessage = $"Time Out: {now:hh:mm:ss tt}";
//                        attendanceRecorded = true;
//                    }
//                }
//            }

//            return attendanceRecorded;
//        }

//        private (string status, string remarks, double totalHoursWorked, bool isLate, int lateMinutes,
//                 bool isUndertime, decimal undertimeHours, int missingTimeLogs) ComputeAttendanceStatus(
//            DateTime? timeIn, DateTime? timeOut, TimeSpan shiftStart, TimeSpan shiftEnd,
//            TimeSpan lunchStart, TimeSpan lunchEnd)
//        {
//            int missingTimeLogs = 0;

//            if (!timeIn.HasValue && !timeOut.HasValue)
//            {
//                missingTimeLogs = 2;
//                return ("Absent", "No Time In/Out recorded", 0, false, 0, false, 0, missingTimeLogs);
//            }

//            if (!timeIn.HasValue && timeOut.HasValue)
//            {
//                missingTimeLogs = 1;
//                return ("Admin Verification Required", "Missing Time In – For Verification", 0, false, 0, false, 0, missingTimeLogs);
//            }

//            if (timeIn.HasValue && !timeOut.HasValue)
//            {
//                missingTimeLogs = 1;
//                return ("Admin Verification Required", "Missing Time Out – For Verification", 0, false, 0, false, 0, missingTimeLogs);
//            }

//            bool isLate = timeIn.Value.TimeOfDay > shiftStart;
//            int lateMinutes = 0;

//            if (isLate)
//            {
//                lateMinutes = (int)(timeIn.Value.TimeOfDay - shiftStart).TotalMinutes;
//            }

//            bool isUndertime = timeOut.Value.TimeOfDay < shiftEnd;
//            decimal undertimeHours = 0;

//            if (isUndertime)
//            {
//                undertimeHours = (decimal)(shiftEnd - timeOut.Value.TimeOfDay).TotalHours;
//            }

//            DateTime adjustedTimeIn = timeIn.Value < timeIn.Value.Date + shiftStart
//                ? timeIn.Value.Date + shiftStart
//                : timeIn.Value;
//            DateTime adjustedTimeOut = timeOut.Value > timeOut.Value.Date + shiftEnd
//                ? timeOut.Value.Date + shiftEnd
//                : timeOut.Value;

//            double hoursWorked = (adjustedTimeOut - adjustedTimeIn).TotalHours;

//            if (adjustedTimeIn.TimeOfDay < lunchStart && adjustedTimeOut.TimeOfDay > lunchEnd)
//            {
//                hoursWorked -= 1;
//            }

//            hoursWorked = Math.Max(0, hoursWorked);

//            bool isHalfDay = hoursWorked < 4;

//            if (!isLate && !isUndertime && hoursWorked >= 7)
//                return ("Present", "On time / Full Day – Completed 8 hours", hoursWorked,
//                        isLate, lateMinutes, isUndertime, undertimeHours, missingTimeLogs);

//            if (isLate && !isUndertime && hoursWorked >= 7)
//            {
//                int hrs = lateMinutes / 60;
//                int mins = lateMinutes % 60;
//                string lateText = hrs > 0 ? $"Late by {hrs} hr/s and {mins} min/s" : $"Late by {mins} min/s";
//                return ("Late", lateText, hoursWorked,
//                        isLate, lateMinutes, isUndertime, undertimeHours, missingTimeLogs);
//            }

//            if (!isLate && isUndertime && hoursWorked >= 4)
//            {
//                TimeSpan undertimeBy = shiftEnd - timeOut.Value.TimeOfDay;
//                return ("Present / Undertime", $"Undertime by {undertimeBy.Hours} hr/s and {undertimeBy.Minutes} min/s",
//                        hoursWorked, isLate, lateMinutes, isUndertime, undertimeHours, missingTimeLogs);
//            }

//            if (isLate && isUndertime && hoursWorked >= 4)
//            {
//                TimeSpan lateBy = timeIn.Value.TimeOfDay - shiftStart;
//                TimeSpan undertimeBy = shiftEnd - timeOut.Value.TimeOfDay;
//                return ("Late / Undertime",
//                        $"Late by {lateBy.Minutes} min/s, Undertime by {undertimeBy.Hours} hr/s and {undertimeBy.Minutes} min/s",
//                        hoursWorked, isLate, lateMinutes, isUndertime, undertimeHours, missingTimeLogs);
//            }

//            if (isHalfDay && !isLate)
//                return ("Half-Day – Admin Adjustment Required",
//                        $"Half-Day – Worked {Math.Round(hoursWorked, 2)} hrs", hoursWorked,
//                        isLate, lateMinutes, isUndertime, undertimeHours, missingTimeLogs);

//            if (isHalfDay && isLate)
//            {
//                int hrs = lateMinutes / 60;
//                int mins = lateMinutes % 60;
//                string lateText = hrs > 0 ? $"Late by {hrs} hr/s and {mins} min/s" : $"Late by {mins} min/s";
//                return ("Half-Day – Admin Adjustment Required",
//                        $"{lateText}, Half-Day – Worked {Math.Round(hoursWorked, 2)} hrs",
//                        hoursWorked, isLate, lateMinutes, isUndertime, undertimeHours, missingTimeLogs);
//            }

//            return ("Present", "Attendance recorded", hoursWorked,
//                    isLate, lateMinutes, isUndertime, undertimeHours, missingTimeLogs);
//        }

//        private void UpdateLabelsForEmployee(int employeeID, string employeeName, string action, bool success, string displayMessage)
//        {
//            if (EmpIdLbl.InvokeRequired)
//            {
//                EmpIdLbl.BeginInvoke((Action)(() => UpdateLabelsForEmployee(employeeID, employeeName, action, success, displayMessage)));
//                return;
//            }

//            if (labelResetTimer != null)
//            {
//                labelResetTimer.Stop();
//                labelResetTimer.Dispose();
//            }

//            EmpIdLbl.Text = $"EMPLOYEE ID: {employeeID}";
//            EmpIdLbl.ForeColor = success ? Color.Green : Color.Red;

//            if (success)
//            {
//                if (action == "Time In")
//                {
//                    EmployeeName.Text = $"Welcome, {employeeName}";
//                    EmployeeName.ForeColor = Color.Green;
//                }
//                else if (action == "Time Out")
//                {
//                    EmployeeName.Text = $"Goodbye, {employeeName}";
//                    EmployeeName.ForeColor = Color.Green;
//                }
//            }
//            else
//            {
//                EmployeeName.Text = employeeName;
//                EmployeeName.ForeColor = Color.Red;
//            }

//            AttendanceStatusLbl.Text = displayMessage;
//            AttendanceStatusLbl.ForeColor = success ? Color.Green : Color.Red;

//            labelResetTimer = new System.Windows.Forms.Timer();
//            labelResetTimer.Interval = 6000;
//            labelResetTimer.Tick += (s, e) =>
//            {
//                ResetLabelsToDefault();
//                labelResetTimer.Stop();
//                labelResetTimer.Dispose();
//                labelResetTimer = null;
//            };
//            labelResetTimer.Start();
//        }

//        private void ResetLabelsToDefault()
//        {
//            if (EmpIdLbl.InvokeRequired)
//            {
//                EmpIdLbl.BeginInvoke((Action)ResetLabelsToDefault);
//                return;
//            }

//            EmpIdLbl.Text = "EMPLOYEE ID:";
//            EmpIdLbl.ForeColor = Color.White;

//            EmployeeName.Text = "Ready to Scan";
//            EmployeeName.ForeColor = Color.White;

//            AttendanceStatusLbl.Text = "Please position your face";
//            AttendanceStatusLbl.ForeColor = Color.White;
//        }

//        private async void CapturefaceBtn_Click(object sender, EventArgs e)
//        {
//            if (isCaptureInProgress) return;

//            isCaptureInProgress = true;
//            CapturefaceBtn.Enabled = false;

//            try
//            {
//                if (capture == null || !capture.IsOpened())
//                {
//                    MessageBox.Show("Camera not initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    CapturefaceBtn.Enabled = true;
//                    isCaptureInProgress = false;
//                    return;
//                }

//                using (Mat frame = new Mat())
//                using (Mat resizedFrame = new Mat())
//                {
//                    lock (captureLock)
//                    {
//                        if (!capture.Read(frame) || frame.Empty())
//                        {
//                            MessageBox.Show("No camera frame detected.", "Camera Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                            CapturefaceBtn.Enabled = true;
//                            isCaptureInProgress = false;
//                            return;
//                        }
//                    }

//                    Cv2.Flip(frame, frame, FlipMode.Y);

//                    // Resize to match display dimensions
//                    Cv2.Resize(frame, resizedFrame, new OcvSize(680, 389));

//                    Rect[] faces = DetectFacesSafely(resizedFrame);

//                    if (faces.Length == 0)
//                    {
//                        MessageBox.Show(
//                            "❌ No face detected!\n\n" +
//                            "Please ensure:\n" +
//                            "• Your face is visible to the camera\n" +
//                            "• You are positioned in the oval guide\n" +
//                            "• There is adequate lighting",
//                            "No Face Detected",
//                            MessageBoxButtons.OK,
//                            MessageBoxIcon.Warning);
//                        CapturefaceBtn.Enabled = true;
//                        isCaptureInProgress = false;
//                        return;
//                    }

//                    var largestFace = faces.OrderByDescending(f => f.Width * f.Height).First();

//                    if (_faceGuide != null && !_faceGuide.IsFaceProperlyAligned(largestFace))
//                    {
//                        var alignment = _faceGuide.CheckFaceAlignment(largestFace);
//                        string message = string.Empty;

//                        switch (alignment)
//                        {
//                            case FaceGuideOverlay.FaceAlignment.TooClose:
//                                message = "⚠️ Please move back - you're too close to the camera.\n\n" +
//                                          "Step back slightly until the oval guide turns GREEN.";
//                                break;
//                            case FaceGuideOverlay.FaceAlignment.TooFar:
//                                message = "⚠️ Please move closer to the camera.\n\n" +
//                                          "Step forward until the oval guide turns GREEN.";
//                                break;
//                            case FaceGuideOverlay.FaceAlignment.OffCenter:
//                                message = "⚠️ Please center your face in the oval guide.\n\n" +
//                                          "Adjust your position left/right and up/down until centered.";
//                                break;
//                            default:
//                                message = "⚠️ Please align your face properly.\n\n" +
//                                          "Wait until the oval guide turns GREEN before scanning.";
//                                break;
//                        }

//                        MessageBox.Show(message, "Face Not Aligned", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                        CapturefaceBtn.Enabled = true;
//                        isCaptureInProgress = false;
//                        return;
//                    }

//                    // For embedding generation, use the ORIGINAL high-resolution face crop from 'frame'
//                    // Scale face coordinates back to original frame dimensions
//                    float scaleX = (float)frame.Width / 680;
//                    float scaleY = (float)frame.Height / 389;

//                    Rect originalFace = new Rect(
//                        (int)(largestFace.X * scaleX),
//                        (int)(largestFace.Y * scaleY),
//                        (int)(largestFace.Width * scaleX),
//                        (int)(largestFace.Height * scaleY)
//                    );

//                    using (Mat faceROI = new Mat(frame, originalFace))
//                    {
//                        float[] liveEmbedding = GenerateEmbedding(faceROI);

//                        if (liveEmbedding == null)
//                        {
//                            MessageBox.Show(
//                                "❌ Failed to generate face embedding.\n\n" +
//                                "Please try again.",
//                                "Error",
//                                MessageBoxButtons.OK,
//                                MessageBoxIcon.Error);
//                            CapturefaceBtn.Enabled = true;
//                            isCaptureInProgress = false;
//                            return;
//                        }

//                        var employeeList = LoadAllEmployeeEmbeddings();

//                        if (employeeList.Count == 0)
//                        {
//                            MessageBox.Show(
//                                "⚠️ No registered employees found in database.\n\n" +
//                                "Please register employees first before using the attendance system.",
//                                "Database Empty",
//                                MessageBoxButtons.OK,
//                                MessageBoxIcon.Warning);
//                            CapturefaceBtn.Enabled = true;
//                            isCaptureInProgress = false;
//                            return;
//                        }

//                        float bestSimilarity = 0f;
//                        EmployeeFaceData bestMatch = null;

//                        foreach (var emp in employeeList)
//                        {
//                            float similarity = CosineSimilarity(liveEmbedding, emp.Embedding);
//                            if (similarity > bestSimilarity)
//                            {
//                                bestSimilarity = similarity;
//                                bestMatch = emp;
//                            }
//                        }

//                        if (bestSimilarity < 0.85f)
//                        {
//                            MessageBox.Show(
//                                $"❌ Face not recognized.\n\n" +
//                                $"Best match similarity: {bestSimilarity * 100:F2}%\n" +
//                                $"Required threshold: 85%\n\n" +
//                                "If you are a registered employee, please ensure:\n" +
//                                "• Good lighting conditions\n" +
//                                "• Face is clearly visible\n" +
//                                "• You are looking at the camera\n\n" +
//                                "If the problem persists, contact your administrator for re-registration.",
//                                "Unknown Face",
//                                MessageBoxButtons.OK,
//                                MessageBoxIcon.Warning);
//                            CapturefaceBtn.Enabled = true;
//                            isCaptureInProgress = false;
//                            return;
//                        }

//                        string employeeName = bestMatch.Name;
//                        int employeeID = bestMatch.EmployeeID;

//                        DateTime now = DateTime.Now;
//                        TimeSpan currentTime = now.TimeOfDay;

//                        using (SqlConnection conn = new SqlConnection(ConnString))
//                        {
//                            conn.Open();
//                            string query = "SELECT TimeIn, TimeOut FROM Attendance WHERE EmployeeID=@id AND AttendanceDate=@date";
//                            using (SqlCommand cmd = new SqlCommand(query, conn))
//                            {
//                                cmd.Parameters.AddWithValue("@id", employeeID);
//                                cmd.Parameters.AddWithValue("@date", now.Date);

//                                DateTime? timeIn = null;
//                                DateTime? timeOut = null;

//                                using (SqlDataReader reader = cmd.ExecuteReader())
//                                {
//                                    if (reader.Read())
//                                    {
//                                        if (!reader.IsDBNull(0)) timeIn = reader.GetDateTime(0);
//                                        if (!reader.IsDBNull(1)) timeOut = reader.GetDateTime(1);
//                                    }
//                                }

//                                string action;

//                                if (timeIn == null)
//                                {
//                                    if (currentTime >= EarliestTimeIn && currentTime <= LateEnd)
//                                    {
//                                        action = "Time In";
//                                    }
//                                    else if (currentTime > LateEnd && currentTime <= AdminReviewEnd)
//                                    {
//                                        UpdateLabelsForEmployee(employeeID, employeeName, "Time In", false,
//                                            "⚠️ Latest Time In is 9:00 AM");
//                                        MessageBox.Show(
//                                            $"⚠️ Latest Time In is 9:00 AM.\n\n" +
//                                            $"Current time: {now:hh:mm tt}\n\n" +
//                                            $"Employee: {employeeName}\n\n" +
//                                            "Please consult the Owner for approval.",
//                                            "Admin Approval Required",
//                                            MessageBoxButtons.OK,
//                                            MessageBoxIcon.Warning);
//                                        CapturefaceBtn.Enabled = true;
//                                        isCaptureInProgress = false;
//                                        return;
//                                    }
//                                    else if (currentTime >= TimeOutStart && currentTime <= TimeOutEnd)
//                                    {
//                                        action = "Time Out";
//                                    }
//                                    else
//                                    {
//                                        UpdateLabelsForEmployee(employeeID, employeeName, "", false,
//                                            "❌ Attendance window closed");
//                                        MessageBox.Show(
//                                            $"❌ Attendance window closed.\n\n" +
//                                            $"Current time: {now:hh:mm tt}\n\n" +
//                                            $"Employee: {employeeName}\n\n" +
//                                            "Please contact your administrator.",
//                                            "Outside Operating Hours",
//                                            MessageBoxButtons.OK,
//                                            MessageBoxIcon.Warning);
//                                        CapturefaceBtn.Enabled = true;
//                                        isCaptureInProgress = false;
//                                        return;
//                                    }
//                                }
//                                else if (timeOut == null)
//                                {
//                                    if (currentTime >= TimeOutStart && currentTime <= TimeOutEnd)
//                                    {
//                                        action = "Time Out";
//                                    }
//                                    else
//                                    {
//                                        UpdateLabelsForEmployee(employeeID, employeeName, "Time Out", false,
//                                            "❌ Time Out: 10:01 AM - 6:00 PM only");
//                                        MessageBox.Show(
//                                            $"❌ Time Out is only allowed between 10:01 AM and 6:00 PM.\n\n" +
//                                            $"Current time: {now:hh:mm tt}\n\n" +
//                                            $"Employee: {employeeName}",
//                                            "Outside Time Out Window",
//                                            MessageBoxButtons.OK,
//                                            MessageBoxIcon.Warning);
//                                        CapturefaceBtn.Enabled = true;
//                                        isCaptureInProgress = false;
//                                        return;
//                                    }
//                                }
//                                else
//                                {
//                                    UpdateLabelsForEmployee(employeeID, employeeName, "", false,
//                                        "✅ Already completed for today");
//                                    MessageBox.Show(
//                                        $"✅ Attendance already completed for today.\n\n" +
//                                        $"Time In: {timeIn.Value:hh:mm tt}\n" +
//                                        $"Time Out: {timeOut.Value:hh:mm tt}\n\n" +
//                                        $"Employee: {employeeName}",
//                                        "Already Complete",
//                                        MessageBoxButtons.OK,
//                                        MessageBoxIcon.Information);
//                                    CapturefaceBtn.Enabled = true;
//                                    isCaptureInProgress = false;
//                                    return;
//                                }

//                                bool success = RecordAttendance(employeeID, action, out string failReason, out string empName, out string displayMsg);

//                                UpdateLabelsForEmployee(employeeID, employeeName, action, success, displayMsg);

//                                if (success)
//                                {
//                                    string successMessage = $"✅ {action} successful!\n\n" +
//                                                            $"Employee: {employeeName}\n" +
//                                                            $"Employee ID: {employeeID}\n\n" +
//                                                            $"{displayMsg}";

//                                    if (action == "Time Out" && timeIn == null)
//                                    {
//                                        successMessage += "\n\n⚠️ Note: This time-out will require admin verification due to missing time-in.";
//                                    }

//                                    MessageBox.Show(
//                                        successMessage,
//                                        "Attendance Recorded",
//                                        MessageBoxButtons.OK,
//                                        MessageBoxIcon.Information);

//                                    await Task.Delay(5000);
//                                }
//                                else
//                                {
//                                    if (!string.IsNullOrEmpty(displayMsg))
//                                    {
//                                        MessageBox.Show(
//                                            $"ℹ️ {displayMsg}\n\n" +
//                                            $"Reason: {failReason}\n\n" +
//                                            $"Employee: {employeeName}",
//                                            "Notice",
//                                            MessageBoxButtons.OK,
//                                            MessageBoxIcon.Information);
//                                    }
//                                    else
//                                    {
//                                        MessageBox.Show(
//                                            $"❌ {action} failed.\n\n" +
//                                            $"Reason: {failReason}\n\n" +
//                                            $"Employee: {employeeName}",
//                                            "Failed",
//                                            MessageBoxButtons.OK,
//                                            MessageBoxIcon.Error);
//                                    }
//                                }
//                            }
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    $"An error occurred:\n\n{ex.Message}\n\n" +
//                    "Please try again or contact your administrator if the problem persists.",
//                    "Exception",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);
//            }
//            finally
//            {
//                CapturefaceBtn.Enabled = true;
//                isCaptureInProgress = false;
//            }
//        }
//    }
//}


//may blink liveness detector

//using AForge.Video.DirectShow;
//using OpenCvSharp;
//using OpenCvSharp.Dnn;
//using OpenCvSharp.Extensions;
//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using Microsoft.ML.OnnxRuntime;
//using Microsoft.ML.OnnxRuntime.Tensors;
//using System.Data.SqlClient;

//using OcvSize = OpenCvSharp.Size;

//namespace Siticone_hrms
//{
//    public partial class Facerecognitionkioskmode : Form
//    {
//        // ======================================================================
//        // FIELDS
//        // ======================================================================
//        private FaceGuideOverlay _faceGuide;

//        // ── NEW: dlib-based liveness detector ────────────────────────────────
//        private LivenessDetector _livenessDetector;
//        // ─────────────────────────────────────────────────────────────────────

//        public DateTime CurrentTime { get; private set; }
//        private System.Windows.Forms.Timer labelResetTimer;

//        private VideoCapture capture;
//        private PictureBox previewBox;
//        private volatile bool isCameraRunning = false;
//        private Task cameraTask;
//        private CancellationTokenSource cameraCts;
//        private Net faceNet;

//        private Rect smoothedFace = new Rect();
//        private bool hasFace = false;

//        private readonly int dimThresholdSeconds = 15;
//        private readonly int sleepThresholdSeconds = 30;
//        private readonly int normalDetectionInterval = 5;
//        private readonly int dimDetectionInterval = 30;

//        private DateTime lastFaceTime;
//        private bool isDimMode = false;
//        private bool isSleepMode = false;
//        private bool isWakingUp = false;
//        private int detectionInterval;

//        private double wakeBrightness = 0.3;
//        private int wakeFaceCounter = 0;
//        private DateTime sleepStartTime;

//        private Dictionary<int, string> LastAttendanceAction = new Dictionary<int, string>();

//        // ── Attendance time windows ───────────────────────────────────────────
//        private readonly TimeSpan EarliestTimeIn = new TimeSpan(7, 0, 0);
//        private readonly TimeSpan OnTimeStart = new TimeSpan(7, 0, 0);
//        private readonly TimeSpan OnTimeEnd = new TimeSpan(8, 0, 0);
//        private readonly TimeSpan LateStart = new TimeSpan(8, 1, 0);
//        private readonly TimeSpan LateEnd = new TimeSpan(9, 0, 0);
//        private readonly TimeSpan AdminReviewStart = new TimeSpan(9, 1, 0);
//        private readonly TimeSpan AdminReviewEnd = new TimeSpan(10, 0, 0);
//        private readonly TimeSpan TimeOutStart = new TimeSpan(10, 1, 0);
//        private readonly TimeSpan TimeOutEnd = new TimeSpan(18, 0, 0);
//        private readonly TimeSpan ShiftStart = new TimeSpan(8, 0, 0);
//        private readonly TimeSpan ShiftEnd = new TimeSpan(17, 0, 0);
//        private readonly TimeSpan LunchStart = new TimeSpan(12, 0, 0);
//        private readonly TimeSpan LunchEnd = new TimeSpan(13, 0, 0);
//        // ─────────────────────────────────────────────────────────────────────

//        // Legacy fields kept so no other code breaks
//        private byte[] lastFaceFrameHash = null;
//        private DateTime lastFaceFrameTime = DateTime.MinValue;
//        private readonly int replayCooldownSeconds = 5;
//        private bool timeInCooldownActive = false;

//        private readonly object captureLock = new object();
//        private bool isCaptureInProgress = false;
//        private Bitmap reusablePreviewBitmap = null;
//        private Bitmap previewBitmap;
//        private readonly object previewLock = new object();
//        private volatile bool isRendering = false;

//        private DateTime lastFrameTime = DateTime.MinValue;
//        private const int TargetFrameIntervalMs = 140;

//        // ── Minimum face area ratio ───────────────────────────────────────────
//        private const double MIN_FACE_AREA_RATIO = 0.04;
//        // ─────────────────────────────────────────────────────────────────────

//        private const string ConnString =
//            @"Data Source=(LocalDB)\MSSQLLocalDB;" +
//            @"AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;" +
//            @"Integrated Security=True;Connect Timeout=30";

//        private readonly decimal PenaltyPerMinute = 1.00m;
//        private readonly decimal MissingLogPenalty = 50.00m;

//        // ======================================================================
//        // CONSTRUCTOR
//        // ======================================================================
//        public Facerecognitionkioskmode()
//        {
//            InitializeComponent();
//            this.Disposed += Facerecognitionkioskmode_Disposed;
//        }

//        // ======================================================================
//        // ENUMS
//        // ======================================================================
//        public enum AttendanceAction { TimeIn, TimeOut, AdminReview, Block }

//        public enum AttendanceState
//        {
//            None = 0, NoLog = 1, TimedIn = 2, TimedOut = 3,
//            Completed = 4, HalfDay = 5, Undertime = 6,
//            MissingTimeIn = 7, AdminReview = 8,
//            ForVerification = 9, Blocked = 10,
//        }

//        private AttendanceAction DecideAttendanceAction(AttendanceState state, TimeSpan now)
//        {
//            now = new TimeSpan(now.Hours, now.Minutes, 0);
//            switch (state)
//            {
//                case AttendanceState.NoLog:
//                    if (now >= EarliestTimeIn && now <= LateEnd) return AttendanceAction.TimeIn;
//                    if (now >= AdminReviewStart && now <= AdminReviewEnd) return AttendanceAction.AdminReview;
//                    if (now >= TimeOutStart && now <= TimeOutEnd) return AttendanceAction.TimeOut;
//                    return AttendanceAction.Block;
//                case AttendanceState.TimedIn:
//                    return AttendanceAction.TimeOut;
//                case AttendanceState.Completed:
//                case AttendanceState.TimedOut:
//                    return AttendanceAction.Block;
//                default:
//                    return AttendanceAction.Block;
//            }
//        }

//        public class EmployeeFaceData
//        {
//            public int EmployeeID { get; set; }
//            public string Name { get; set; }
//            public float[] Embedding { get; set; }
//        }

//        // ======================================================================
//        // SPOOFING LOG
//        // ======================================================================
//        private void LogSpoofingAttempt(int? employeeID = null,
//            string details = "Liveness check failed — possible photo/video attack")
//        {
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(ConnString))
//                {
//                    conn.Open();

//                    const string createTable = @"
//                        IF NOT EXISTS (
//                            SELECT * FROM sysobjects
//                            WHERE name = 'SecurityLog' AND xtype = 'U')
//                        CREATE TABLE SecurityLog (
//                            LogID       INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
//                            EventType   NVARCHAR(50)  NOT NULL,
//                            EventTime   DATETIME      NOT NULL,
//                            MachineName NVARCHAR(100) NULL,
//                            EmployeeID  INT           NULL,
//                            Details     NVARCHAR(500) NULL
//                        )";
//                    using (SqlCommand c = new SqlCommand(createTable, conn))
//                        c.ExecuteNonQuery();

//                    const string insert = @"
//                        INSERT INTO SecurityLog
//                            (EventType, EventTime, MachineName, EmployeeID, Details)
//                        VALUES (@type, @time, @machine, @empId, @details)";

//                    using (SqlCommand cmd = new SqlCommand(insert, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@type", "SpoofingAttempt");
//                        cmd.Parameters.AddWithValue("@time", DateTime.Now);
//                        cmd.Parameters.AddWithValue("@machine", Environment.MachineName);
//                        cmd.Parameters.AddWithValue("@empId", (object)employeeID ?? DBNull.Value);
//                        cmd.Parameters.AddWithValue("@details", details);
//                        cmd.ExecuteNonQuery();
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"[SecurityLog] Failed to write: {ex.Message}");
//            }
//        }

//        // ======================================================================
//        // UI HELPERS
//        // ======================================================================
//        private void SetStatusLabel(string text, Color color)
//        {
//            if (AttendanceStatusLbl.InvokeRequired)
//                AttendanceStatusLbl.BeginInvoke((Action)(() =>
//                {
//                    AttendanceStatusLbl.Text = text;
//                    AttendanceStatusLbl.ForeColor = color;
//                }));
//            else
//            {
//                AttendanceStatusLbl.Text = text;
//                AttendanceStatusLbl.ForeColor = color;
//            }
//        }

//        // ======================================================================
//        // MISC UTILITIES
//        // ======================================================================
//        private byte[] ComputeFrameHash(Mat frame)
//        {
//            using (var resized = new Mat())
//            {
//                Cv2.Resize(frame, resized, new OcvSize(64, 64));
//                return resized.ImEncode(".bmp");
//            }
//        }

//        public void SetCurrentTime() { CurrentTime = DateTime.Now; }
//        public void DisplaySystemTime()
//        {
//            Currenttime.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy | hh:mm:ss tt");
//        }

//        // ======================================================================
//        // FORM LOAD
//        // ======================================================================
//        private void Facerecognitionkioskmode_Load(object sender, EventArgs e)
//        {
//            StopCamera();
//            faceNet?.Dispose();

//            try
//            {
//                string modelDir =
//                    @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release";

//                string modelFile = Path.Combine(modelDir, "res10_300x300_ssd_iter_140000_fp16.caffemodel");
//                string configFile = Path.Combine(modelDir, "deploy.prototxt");

//                if (!File.Exists(modelFile) || !File.Exists(configFile))
//                {
//                    MessageBox.Show(
//                        $"❌ DNN model or config file not found!\n\nExpected:\n{modelFile}\n{configFile}",
//                        "Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                faceNet = CvDnn.ReadNetFromCaffe(configFile, modelFile);
//                _faceGuide = new FaceGuideOverlay(680, 389);

//                // ── Initialise dlib liveness detector ─────────────────────────
//                try
//                {
//                    _livenessDetector = new LivenessDetector(modelDir);
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show(
//                        "⚠️ Could not load dlib landmark model.\n\n" + ex.Message +
//                        "\n\nDownload shape_predictor_68_face_landmarks.dat and place it in:\n" +
//                        modelDir,
//                        "Liveness Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                    // Form still opens but every scan attempt will be blocked below.
//                }
//                // ─────────────────────────────────────────────────────────────

//                SetCurrentTime();
//                InitializeRealtimeClock();

//                lastFaceTime = DateTime.Now;
//                sleepStartTime = DateTime.Now;

//                InitializeCameraPreview();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error initializing: " + ex.Message);
//            }
//        }

//        // ======================================================================
//        // CAMERA INITIALISATION
//        // ======================================================================
//        public void InitializeCameraPreview()
//        {
//            if (previewBox == null)
//            {
//                previewBox = new PictureBox
//                {
//                    Dock = DockStyle.Fill,
//                    BackColor = Color.Black,
//                    SizeMode = PictureBoxSizeMode.StretchImage
//                };
//                Campanel.Controls.Add(previewBox);
//                Campanel.Controls.SetChildIndex(previewBox, 0);
//            }

//            int cameraIndex = GetCameraIndexByName("eMeet");
//            if (cameraIndex == -1)
//            {
//                MessageBox.Show("eMeet webcam not found. Please connect it first.");
//                return;
//            }

//            StartCamera(cameraIndex);
//        }

//        private int GetCameraIndexByName(string keyword)
//        {
//            var videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
//            for (int i = 0; i < videoDevices.Count; i++)
//                if (videoDevices[i].Name.ToLower().Contains(keyword.ToLower()))
//                    return i;
//            return -1;
//        }

//        private void StartCamera(int selectedCameraIndex)
//        {
//            try
//            {
//                StopCamera();

//                capture = new VideoCapture(selectedCameraIndex);
//                if (!capture.IsOpened())
//                {
//                    MessageBox.Show("Unable to open camera. Make sure your eMeet webcam is connected!");
//                    return;
//                }

//                capture.Set(VideoCaptureProperties.FrameWidth, 680);
//                capture.Set(VideoCaptureProperties.FrameHeight, 480);
//                capture.Set(VideoCaptureProperties.Fps, 10);

//                detectionInterval = normalDetectionInterval;
//                smoothedFace = new Rect();
//                hasFace = false;
//                isDimMode = false;
//                isSleepMode = false;
//                isWakingUp = false;
//                lastFaceTime = DateTime.Now;
//                wakeBrightness = 1.0;
//                wakeFaceCounter = 0;

//                isCameraRunning = true;
//                cameraCts = new CancellationTokenSource();
//                var token = cameraCts.Token;
//                cameraTask = Task.Run(() => CameraLoop(token), token);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error starting camera: " + ex.Message);
//            }
//        }

//        // ======================================================================
//        // CAMERA LOOP
//        // ======================================================================
//        private void CameraLoop(CancellationToken token)
//        {
//            Mat frame = new Mat();
//            Mat resizedFrame = new Mat();
//            Mat displayFrame = new Mat();
//            int frameCounter = 0;

//            try
//            {
//                while (!token.IsCancellationRequested && isCameraRunning)
//                {
//                    bool success;
//                    lock (captureLock)
//                    {
//                        if (capture == null || !capture.IsOpened())
//                        { Thread.Sleep(100); continue; }
//                        success = capture.Read(frame);
//                    }

//                    if (!success || frame.Empty()) { Thread.Sleep(10); continue; }

//                    Cv2.Flip(frame, frame, FlipMode.Y);
//                    Cv2.Resize(frame, resizedFrame, new OcvSize(680, 389));

//                    frameCounter++;
//                    bool shouldDetectFace = frameCounter % 5 == 0;

//                    if (shouldDetectFace)
//                    {
//                        TimeSpan idleTime = DateTime.Now - lastFaceTime;

//                        if (!isDimMode && idleTime.TotalSeconds > dimThresholdSeconds
//                                       && idleTime.TotalSeconds <= sleepThresholdSeconds)
//                        { isDimMode = true; isSleepMode = false; }
//                        else if (isDimMode && idleTime.TotalSeconds <= dimThresholdSeconds)
//                        { isDimMode = false; }
//                        else if (!isSleepMode && idleTime.TotalSeconds > sleepThresholdSeconds)
//                        { isSleepMode = true; isDimMode = false; sleepStartTime = DateTime.Now; }

//                        Rect[] faces = DetectFacesSafely(resizedFrame);

//                        if (faces.Length > 0)
//                        {
//                            isSleepMode = false;
//                            isDimMode = false;
//                            lastFaceTime = DateTime.Now;

//                            var lf = faces.OrderByDescending(f => f.Width * f.Height).First();
//                            smoothedFace = hasFace
//                                ? new Rect(
//                                    (lf.X + smoothedFace.X) / 2,
//                                    (lf.Y + smoothedFace.Y) / 2,
//                                    (lf.Width + smoothedFace.Width) / 2,
//                                    (lf.Height + smoothedFace.Height) / 2)
//                                : lf;
//                            hasFace = true;
//                        }
//                        else { hasFace = false; }
//                    }

//                    resizedFrame.CopyTo(displayFrame);

//                    if (isSleepMode && !hasFace)
//                    {
//                        displayFrame *= 0.3;
//                        PutCenteredText(displayFrame, "SLEEP MODE");
//                    }
//                    else if (isDimMode && !hasFace)
//                    {
//                        displayFrame *= 0.7;
//                    }
//                    else
//                    {
//                        if (_faceGuide != null)
//                        {
//                            try
//                            {
//                                _faceGuide.DrawGuide(displayFrame,
//                                    hasFace ? smoothedFace : (Rect?)null,
//                                    showInstructions: true);
//                            }
//                            catch (Exception ex)
//                            { Console.WriteLine("Face guide error: " + ex.Message); }
//                        }
//                    }

//                    try { DisplayFrameForPreview(displayFrame); }
//                    catch (Exception ex) { Console.WriteLine("Display error: " + ex.Message); }

//                    Thread.Sleep(TargetFrameIntervalMs);
//                }
//            }
//            catch (Exception ex) { Console.WriteLine("Camera loop error: " + ex.Message); }
//            finally
//            {
//                frame?.Dispose();
//                resizedFrame?.Dispose();
//                displayFrame?.Dispose();
//            }
//        }

//        private Rect[] DetectFacesSafely(Mat frame)
//        {
//            try
//            {
//                using (Mat blob = CvDnn.BlobFromImage(frame, 1.0,
//                    new OcvSize(300, 300), new Scalar(104, 177, 123), false, false))
//                {
//                    lock (faceNet)
//                    {
//                        faceNet.SetInput(blob);
//                        using (Mat det = faceNet.Forward())
//                        {
//                            var faces = new List<Rect>();
//                            for (int i = 0; i < det.Size(2); i++)
//                            {
//                                float conf = det.At<float>(0, 0, i, 2);
//                                if (conf > 0.5f)
//                                {
//                                    int x1 = (int)(det.At<float>(0, 0, i, 3) * frame.Width);
//                                    int y1 = (int)(det.At<float>(0, 0, i, 4) * frame.Height);
//                                    int x2 = (int)(det.At<float>(0, 0, i, 5) * frame.Width);
//                                    int y2 = (int)(det.At<float>(0, 0, i, 6) * frame.Height);
//                                    faces.Add(new Rect(x1, y1, x2 - x1, y2 - y1));
//                                }
//                            }
//                            return faces.ToArray();
//                        }
//                    }
//                }
//            }
//            catch { return Array.Empty<Rect>(); }
//        }

//        private void DisplayFrameForPreview(Mat frame)
//        {
//            if (previewBox == null || previewBox.IsDisposed || frame == null || frame.Empty())
//                return;

//            try
//            {
//                Bitmap newBitmap = BitmapConverter.ToBitmap(frame);

//                if (previewBox.InvokeRequired)
//                {
//                    previewBox.Invoke((Action)(() =>
//                    {
//                        try
//                        {
//                            var old = previewBox.Image;
//                            previewBox.Image = newBitmap;
//                            old?.Dispose();
//                        }
//                        catch (Exception ex)
//                        {
//                            Console.WriteLine("UI update error: " + ex.Message);
//                            newBitmap?.Dispose();
//                        }
//                    }));
//                }
//                else
//                {
//                    var old = previewBox.Image;
//                    previewBox.Image = newBitmap;
//                    old?.Dispose();
//                }
//            }
//            catch (Exception ex) { Console.WriteLine("Display frame error: " + ex.Message); }
//        }

//        private void PutCenteredText(Mat mat, string text)
//        {
//            Cv2.PutText(mat, text,
//                new OpenCvSharp.Point(mat.Width / 4, mat.Height / 2),
//                HersheyFonts.HersheySimplex, 1.2, Scalar.Red, 3);
//        }

//        private void Facerecognitionkioskmode_Disposed(object sender, EventArgs e)
//        {
//            StopCamera();
//            faceNet?.Dispose();
//            _livenessDetector?.Dispose(); // ← dispose dlib resources
//        }

//        private void StopCamera()
//        {
//            try
//            {
//                isCameraRunning = false;
//                cameraCts?.Cancel();

//                if (cameraTask != null && !cameraTask.IsCompleted)
//                    if (!cameraTask.Wait(1000))
//                        Console.WriteLine("Camera task did not complete in time");

//                lock (captureLock)
//                {
//                    if (capture != null)
//                    {
//                        try { if (capture.IsOpened()) capture.Release(); capture.Dispose(); }
//                        catch (Exception ex) { Console.WriteLine("Error releasing camera: " + ex.Message); }
//                        finally { capture = null; }
//                    }
//                }

//                lock (previewLock) { previewBitmap?.Dispose(); previewBitmap = null; }

//                if (previewBox != null && !previewBox.IsDisposed)
//                {
//                    void ClearPreview()
//                    {
//                        var old = previewBox.Image;
//                        previewBox.Image = null;
//                        old?.Dispose();
//                    }

//                    if (previewBox.InvokeRequired)
//                        try { previewBox.Invoke((Action)ClearPreview); }
//                        catch (Exception ex) { Console.WriteLine("Error clearing preview: " + ex.Message); }
//                    else
//                        ClearPreview();
//                }

//                cameraCts?.Dispose();
//                cameraCts = null;
//                cameraTask = null;
//            }
//            catch (Exception ex) { Console.WriteLine("StopCamera error: " + ex.Message); }
//        }

//        private void InitializeRealtimeClock()
//        {
//            var timer = new System.Windows.Forms.Timer { Interval = 1000 };
//            timer.Tick += (s, e) => DisplaySystemTime();
//            timer.Start();
//        }

//        // ======================================================================
//        // ADMIN ACCESS LINK
//        // ======================================================================
//        private void AdminAccess_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            using (AdminLoginForm loginForm = new AdminLoginForm())
//            {
//                DialogResult result = loginForm.ShowDialog();

//                if (result == DialogResult.OK && AdminLoginForm.IsAuthenticated)
//                {
//                    if (AdminLoginForm.LoggedInRole == "Owner" ||
//                        AdminLoginForm.LoggedInRole == "SuperAdmin" ||
//                        AdminLoginForm.LoggedInRole == "Admin")
//                    {
//                        try
//                        {
//                            Siticone_hrms.Helpers.AuditLogger.LogEvent(
//                                "Admin Access",
//                                $"{AdminLoginForm.LoggedInRole} accessed HRMS from kiosk",
//                                AdminLoginForm.LoggedInEmail, true);
//                        }
//                        catch { }

//                        new JeffnJessHRMgmtSystem().Show();
//                    }
//                    else
//                    {
//                        MessageBox.Show(
//                            $"Access denied.\n\nYour role: {AdminLoginForm.LoggedInRole}\n" +
//                            $"Required: Owner, SuperAdmin, or Admin",
//                            "Unauthorized Access",
//                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                        try
//                        {
//                            Siticone_hrms.Helpers.AuditLogger.LogEvent(
//                                "Access Denied",
//                                $"User with role '{AdminLoginForm.LoggedInRole}' attempted admin access",
//                                AdminLoginForm.LoggedInEmail, false);
//                        }
//                        catch { }
//                    }
//                }
//                else if (result != DialogResult.Cancel)
//                {
//                    MessageBox.Show(
//                        "Authentication failed or was cancelled.",
//                        "Access Denied",
//                        MessageBoxButtons.OK, MessageBoxIcon.Information);
//                }
//            }
//        }

//        protected override void OnFormClosing(FormClosingEventArgs e)
//        {
//            StopCamera();
//            base.OnFormClosing(e);
//        }

//        private void Campanel_Paint(object sender, PaintEventArgs e) { }
//        private void Currenttimelabel_Click(object sender, EventArgs e) { }

//        // ======================================================================
//        // EMBEDDING GENERATION
//        // ======================================================================
//        private float[] GenerateEmbedding(Mat faceImage)
//        {
//            try
//            {
//                Cv2.Resize(faceImage, faceImage, new OpenCvSharp.Size(112, 112));

//                var blob = new float[1 * 3 * 112 * 112];
//                int index = 0;
//                for (int y = 0; y < 112; y++)
//                    for (int x = 0; x < 112; x++)
//                    {
//                        var color = faceImage.At<Vec3b>(y, x);
//                        blob[index++] = color[2] / 255.0f;
//                        blob[index++] = color[1] / 255.0f;
//                        blob[index++] = color[0] / 255.0f;
//                    }

//                var inputTensor = new DenseTensor<float>(blob, new[] { 1, 3, 112, 112 });

//                string modelPath =
//                    @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release\w600k_mbf.onnx";

//                using (var session = new InferenceSession(modelPath))
//                {
//                    var inputs = new List<NamedOnnxValue>
//                        { NamedOnnxValue.CreateFromTensor("input.1", inputTensor) };

//                    using (var results = session.Run(inputs))
//                        return results.First().AsEnumerable<float>().ToArray();
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Embedding generation failed: " + ex.Message);
//                return null;
//            }
//        }

//        private float CosineSimilarity(float[] v1, float[] v2)
//        {
//            float dot = 0f, mag1 = 0f, mag2 = 0f;
//            int len = Math.Min(v1.Length, v2.Length);
//            for (int i = 0; i < len; i++)
//            {
//                dot += v1[i] * v2[i];
//                mag1 += v1[i] * v1[i];
//                mag2 += v2[i] * v2[i];
//            }
//            double denom = Math.Sqrt(mag1) * Math.Sqrt(mag2);
//            if (denom <= 1e-12) return 0f;
//            return (float)(dot / denom);
//        }

//        private List<EmployeeFaceData> LoadAllEmployeeEmbeddings()
//        {
//            var list = new List<EmployeeFaceData>();
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(ConnString))
//                {
//                    conn.Open();
//                    const string query =
//                        "SELECT EmployeeID, FullName, FaceEmbedding " +
//                        "FROM Employees WHERE FaceEmbedding IS NOT NULL";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    using (SqlDataReader reader = cmd.ExecuteReader())
//                    {
//                        while (reader.Read())
//                        {
//                            byte[] bytes = (byte[])reader["FaceEmbedding"];
//                            float[] embedding = new float[bytes.Length / 4];
//                            Buffer.BlockCopy(bytes, 0, embedding, 0, bytes.Length);

//                            list.Add(new EmployeeFaceData
//                            {
//                                EmployeeID = reader.GetInt32(0),
//                                Name = reader.GetString(1),
//                                Embedding = embedding
//                            });
//                        }
//                    }
//                }
//            }
//            catch (Exception ex) { MessageBox.Show("Database error: " + ex.Message); }
//            return list;
//        }

//        // ======================================================================
//        // DUPLICATE-SCAN THROTTLE
//        // ======================================================================
//        private static readonly Dictionary<int, DateTime> LastScan =
//            new Dictionary<int, DateTime>();

//        // ======================================================================
//        // RECORD ATTENDANCE
//        // ======================================================================
//        private bool RecordAttendance(int employeeID, string action,
//            out string failReason, out string employeeName, out string displayMessage)
//        {
//            failReason = string.Empty;
//            employeeName = string.Empty;
//            displayMessage = string.Empty;

//            DateTime now = DateTime.Now;
//            DateTime today = now.Date;
//            TimeSpan currentTime = now.TimeOfDay;

//            if (LastScan.TryGetValue(employeeID, out DateTime last) &&
//                (now - last).TotalSeconds < 30)
//            {
//                failReason = "Duplicate scan prevented. Please wait before scanning again.";
//                return false;
//            }
//            LastScan[employeeID] = now;

//            bool attendanceRecorded = false;

//            using (SqlConnection conn = new SqlConnection(ConnString))
//            {
//                conn.Open();

//                using (SqlCommand cmd = new SqlCommand(
//                    "SELECT FullName FROM Employees WHERE EmployeeID=@id", conn))
//                {
//                    cmd.Parameters.AddWithValue("@id", employeeID);
//                    var r = cmd.ExecuteScalar();
//                    if (r != null) employeeName = r.ToString();
//                }

//                DateTime? timeIn = null;
//                DateTime? timeOut = null;
//                bool recordExists = false;

//                using (SqlCommand c = new SqlCommand(
//                    "SELECT TimeIn, TimeOut FROM Attendance " +
//                    "WHERE EmployeeID=@id AND AttendanceDate=@d", conn))
//                {
//                    c.Parameters.AddWithValue("@id", employeeID);
//                    c.Parameters.AddWithValue("@d", today);
//                    using (var r = c.ExecuteReader())
//                    {
//                        if (r.Read())
//                        {
//                            recordExists = true;
//                            if (!r.IsDBNull(0)) timeIn = r.GetDateTime(0);
//                            if (!r.IsDBNull(1)) timeOut = r.GetDateTime(1);
//                        }
//                    }
//                }

//                // ── TIME IN ───────────────────────────────────────────────────
//                if (action == "Time In")
//                {
//                    if (timeIn != null)
//                    {
//                        failReason = "Already timed in.";
//                        displayMessage = $"Already timed in at {timeIn.Value:hh:mm tt}";
//                        return false;
//                    }

//                    if (currentTime < EarliestTimeIn)
//                    {
//                        failReason = $"Time In not allowed before {EarliestTimeIn:hh\\:mm} AM";
//                        return false;
//                    }

//                    if (currentTime > LateEnd)
//                    {
//                        if (currentTime <= AdminReviewEnd)
//                        {
//                            failReason = "Latest Time In is 9:00 AM. Consult The Owner First.";
//                            displayMessage = "⚠️ Admin Approval Required";
//                        }
//                        else
//                        {
//                            failReason = "Time In window closed. Only Time Out is allowed after 10:00 AM.";
//                        }
//                        return false;
//                    }

//                    bool isLate = currentTime > OnTimeEnd;
//                    int lateMinutes = isLate ? (int)(currentTime - ShiftStart).TotalMinutes : 0;
//                    string status = isLate ? "Late" : "Present";
//                    string remarks = isLate ? $"Late by {lateMinutes} min/s" : "On time";

//                    string sql = recordExists
//                        ? @"UPDATE Attendance
//                            SET TimeIn=@t, Status=@s, Remarks=@r, IsLate=@il, LateMinutes=@lm
//                            WHERE EmployeeID=@id AND AttendanceDate=@d"
//                        : @"INSERT INTO Attendance
//                            (EmployeeID, AttendanceDate, TimeIn, Status, Remarks, IsLate, LateMinutes)
//                            VALUES (@id, @d, @t, @s, @r, @il, @lm)";

//                    using (SqlCommand cmd = new SqlCommand(sql, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@t", now);
//                        cmd.Parameters.AddWithValue("@s", status);
//                        cmd.Parameters.AddWithValue("@r", remarks);
//                        cmd.Parameters.AddWithValue("@il", isLate);
//                        cmd.Parameters.AddWithValue("@lm", lateMinutes);
//                        cmd.Parameters.AddWithValue("@id", employeeID);
//                        cmd.Parameters.AddWithValue("@d", today);
//                        cmd.ExecuteNonQuery();
//                    }

//                    displayMessage = $"Time In: {now:hh:mm:ss tt}";
//                    attendanceRecorded = true;
//                }
//                // ── TIME OUT ──────────────────────────────────────────────────
//                else if (action == "Time Out")
//                {
//                    if (timeOut != null)
//                    {
//                        failReason = "Already timed out.";
//                        displayMessage = $"Already timed out at {timeOut.Value:hh:mm tt}";
//                        return false;
//                    }

//                    if (currentTime < TimeOutStart || currentTime > TimeOutEnd)
//                    {
//                        failReason =
//                            $"Time Out is only allowed between " +
//                            $"{TimeOutStart:hh\\:mm} AM and {TimeOutEnd:hh\\:mm} PM";
//                        return false;
//                    }

//                    if (timeIn == null)
//                    {
//                        string sql = recordExists
//                            ? @"UPDATE Attendance
//                                SET TimeOut=@t, Status=@s, Remarks=@r, MissingTimeLogs=@mtl
//                                WHERE EmployeeID=@id AND AttendanceDate=@d"
//                            : @"INSERT INTO Attendance
//                                (EmployeeID, AttendanceDate, TimeOut, Status, Remarks, MissingTimeLogs)
//                                VALUES (@id, @d, @t, @s, @r, @mtl)";

//                        using (SqlCommand cmd = new SqlCommand(sql, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@t", now);
//                            cmd.Parameters.AddWithValue("@s", "Admin Verification Required");
//                            cmd.Parameters.AddWithValue("@r", "Missing Time In – For Verification");
//                            cmd.Parameters.AddWithValue("@mtl", 1);
//                            cmd.Parameters.AddWithValue("@id", employeeID);
//                            cmd.Parameters.AddWithValue("@d", today);
//                            cmd.ExecuteNonQuery();
//                        }

//                        displayMessage = $"Time Out: {now:hh:mm:ss tt}\n⚠️ Admin Verification Required";
//                        failReason = "Time-out recorded, requires admin verification.";
//                        return true;
//                    }
//                    else
//                    {
//                        var (statusFinal, remarksFinal, totalHours, isLate, lateMinutes,
//                             isUndertime, undertimeHours, missingLogs) =
//                            ComputeAttendanceStatus(timeIn, now,
//                                ShiftStart, ShiftEnd, LunchStart, LunchEnd);

//                        using (SqlCommand cmd = new SqlCommand(
//                            @"UPDATE Attendance
//                              SET TimeOut=@o, Status=@s, TotalHoursWorked=@h, Remarks=@r,
//                                  IsLate=@il, LateMinutes=@lm,
//                                  IsUndertime=@iu, UndertimeHours=@uh, MissingTimeLogs=@mtl
//                              WHERE EmployeeID=@id AND AttendanceDate=@d", conn))
//                        {
//                            cmd.Parameters.AddWithValue("@o", now);
//                            cmd.Parameters.AddWithValue("@s", statusFinal);
//                            cmd.Parameters.AddWithValue("@h", totalHours);
//                            cmd.Parameters.AddWithValue("@r", remarksFinal);
//                            cmd.Parameters.AddWithValue("@il", isLate);
//                            cmd.Parameters.AddWithValue("@lm", lateMinutes);
//                            cmd.Parameters.AddWithValue("@iu", isUndertime);
//                            cmd.Parameters.AddWithValue("@uh", undertimeHours);
//                            cmd.Parameters.AddWithValue("@mtl", missingLogs);
//                            cmd.Parameters.AddWithValue("@id", employeeID);
//                            cmd.Parameters.AddWithValue("@d", today);
//                            cmd.ExecuteNonQuery();
//                        }

//                        displayMessage = $"Time Out: {now:hh:mm:ss tt}";
//                        attendanceRecorded = true;
//                    }
//                }
//            }

//            return attendanceRecorded;
//        }

//        // ======================================================================
//        // COMPUTE ATTENDANCE STATUS
//        // ======================================================================
//        private (string status, string remarks, double totalHoursWorked,
//                 bool isLate, int lateMinutes,
//                 bool isUndertime, decimal undertimeHours, int missingTimeLogs)
//            ComputeAttendanceStatus(
//                DateTime? timeIn, DateTime? timeOut,
//                TimeSpan shiftStart, TimeSpan shiftEnd,
//                TimeSpan lunchStart, TimeSpan lunchEnd)
//        {
//            if (!timeIn.HasValue && !timeOut.HasValue)
//                return ("Absent", "No Time In/Out recorded", 0, false, 0, false, 0, 2);

//            if (!timeIn.HasValue)
//                return ("Admin Verification Required",
//                        "Missing Time In – For Verification", 0, false, 0, false, 0, 1);

//            if (!timeOut.HasValue)
//                return ("Admin Verification Required",
//                        "Missing Time Out – For Verification", 0, false, 0, false, 0, 1);

//            bool isLate = timeIn.Value.TimeOfDay > shiftStart;
//            int lateMinutes = isLate ? (int)(timeIn.Value.TimeOfDay - shiftStart).TotalMinutes : 0;
//            bool isUndertime = timeOut.Value.TimeOfDay < shiftEnd;
//            decimal undertimeHours = isUndertime
//                ? (decimal)(shiftEnd - timeOut.Value.TimeOfDay).TotalHours : 0;

//            DateTime adjIn = timeIn.Value < timeIn.Value.Date + shiftStart
//                ? timeIn.Value.Date + shiftStart : timeIn.Value;
//            DateTime adjOut = timeOut.Value > timeOut.Value.Date + shiftEnd
//                ? timeOut.Value.Date + shiftEnd : timeOut.Value;

//            double hours = (adjOut - adjIn).TotalHours;
//            if (adjIn.TimeOfDay < lunchStart && adjOut.TimeOfDay > lunchEnd) hours -= 1;
//            hours = Math.Max(0, hours);

//            bool isHalfDay = hours < 4;

//            if (!isLate && !isUndertime && hours >= 7)
//                return ("Present", "On time / Full Day – Completed 8 hours",
//                        hours, false, 0, false, 0, 0);

//            if (isLate && !isUndertime && hours >= 7)
//            {
//                int h = lateMinutes / 60, m = lateMinutes % 60;
//                string t = h > 0 ? $"Late by {h} hr/s and {m} min/s" : $"Late by {m} min/s";
//                return ("Late", t, hours, true, lateMinutes, false, 0, 0);
//            }

//            if (!isLate && isUndertime && hours >= 4)
//            {
//                var by = shiftEnd - timeOut.Value.TimeOfDay;
//                return ("Present / Undertime",
//                        $"Undertime by {by.Hours} hr/s and {by.Minutes} min/s",
//                        hours, false, 0, true, undertimeHours, 0);
//            }

//            if (isLate && isUndertime && hours >= 4)
//            {
//                var lb = timeIn.Value.TimeOfDay - shiftStart;
//                var ub = shiftEnd - timeOut.Value.TimeOfDay;
//                return ("Late / Undertime",
//                        $"Late by {lb.Minutes} min/s, Undertime by {ub.Hours} hr/s and {ub.Minutes} min/s",
//                        hours, true, lateMinutes, true, undertimeHours, 0);
//            }

//            if (isHalfDay && !isLate)
//                return ("Half-Day – Admin Adjustment Required",
//                        $"Half-Day – Worked {Math.Round(hours, 2)} hrs",
//                        hours, false, 0, true, undertimeHours, 0);

//            if (isHalfDay && isLate)
//            {
//                int h = lateMinutes / 60, m = lateMinutes % 60;
//                string t = h > 0 ? $"Late by {h} hr/s and {m} min/s" : $"Late by {m} min/s";
//                return ("Half-Day – Admin Adjustment Required",
//                        $"{t}, Half-Day – Worked {Math.Round(hours, 2)} hrs",
//                        hours, true, lateMinutes, true, undertimeHours, 0);
//            }

//            return ("Present", "Attendance recorded", hours, isLate, lateMinutes,
//                    isUndertime, undertimeHours, 0);
//        }

//        // ======================================================================
//        // UI LABEL HELPERS
//        // ======================================================================
//        private void UpdateLabelsForEmployee(int employeeID, string employeeName,
//            string action, bool success, string displayMessage)
//        {
//            if (EmpIdLbl.InvokeRequired)
//            {
//                EmpIdLbl.BeginInvoke((Action)(() =>
//                    UpdateLabelsForEmployee(employeeID, employeeName,
//                        action, success, displayMessage)));
//                return;
//            }

//            labelResetTimer?.Stop();
//            labelResetTimer?.Dispose();

//            EmpIdLbl.Text = $"EMPLOYEE ID: {employeeID}";
//            EmpIdLbl.ForeColor = success ? Color.Green : Color.Red;

//            if (success)
//            {
//                EmployeeName.Text = action == "Time In"
//                    ? $"Welcome, {employeeName}" : $"Goodbye, {employeeName}";
//                EmployeeName.ForeColor = Color.Green;
//            }
//            else
//            {
//                EmployeeName.Text = employeeName;
//                EmployeeName.ForeColor = Color.Red;
//            }

//            AttendanceStatusLbl.Text = displayMessage;
//            AttendanceStatusLbl.ForeColor = success ? Color.Green : Color.Red;

//            labelResetTimer = new System.Windows.Forms.Timer { Interval = 6000 };
//            labelResetTimer.Tick += (s, e) =>
//            {
//                ResetLabelsToDefault();
//                labelResetTimer.Stop();
//                labelResetTimer.Dispose();
//                labelResetTimer = null;
//            };
//            labelResetTimer.Start();
//        }

//        private void ResetLabelsToDefault()
//        {
//            if (EmpIdLbl.InvokeRequired)
//            {
//                EmpIdLbl.BeginInvoke((Action)ResetLabelsToDefault);
//                return;
//            }

//            EmpIdLbl.Text = "EMPLOYEE ID:";
//            EmpIdLbl.ForeColor = Color.White;
//            EmployeeName.Text = "Ready to Scan";
//            EmployeeName.ForeColor = Color.White;
//            AttendanceStatusLbl.Text = "Please position your face";
//            AttendanceStatusLbl.ForeColor = Color.White;
//        }

//        // ======================================================================
//        // CAPTURE FACE BUTTON
//        // ======================================================================
//        private async void CapturefaceBtn_Click(object sender, EventArgs e)
//        {
//            if (isCaptureInProgress) return;
//            isCaptureInProgress = true;
//            CapturefaceBtn.Enabled = false;

//            try
//            {
//                if (capture == null || !capture.IsOpened())
//                {
//                    MessageBox.Show("Camera not initialized.",
//                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                Mat frame = new Mat();
//                Mat resizedFrame = new Mat();

//                try
//                {
//                    // ── 1. Capture one frame ──────────────────────────────────
//                    lock (captureLock)
//                    {
//                        if (!capture.Read(frame) || frame.Empty())
//                        {
//                            MessageBox.Show("No camera frame detected.",
//                                "Camera Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                            return;
//                        }
//                    }

//                    Cv2.Flip(frame, frame, FlipMode.Y);
//                    Cv2.Resize(frame, resizedFrame, new OcvSize(680, 389));

//                    // ── 2. Detect face ────────────────────────────────────────
//                    Rect[] faces = DetectFacesSafely(resizedFrame);
//                    if (faces.Length == 0)
//                    {
//                        MessageBox.Show(
//                            "❌ No face detected!\n\n" +
//                            "Please ensure:\n" +
//                            "• Your face is visible to the camera\n" +
//                            "• You are positioned in the oval guide\n" +
//                            "• There is adequate lighting",
//                            "No Face Detected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                        return;
//                    }

//                    var largestFace = faces.OrderByDescending(f => f.Width * f.Height).First();

//                    // ── 3. Alignment check ────────────────────────────────────
//                    if (_faceGuide != null && !_faceGuide.IsFaceProperlyAligned(largestFace))
//                    {
//                        var alignment = _faceGuide.CheckFaceAlignment(largestFace);
//                        string alignMsg;
//                        switch (alignment)
//                        {
//                            case FaceGuideOverlay.FaceAlignment.TooClose:
//                                alignMsg = "⚠️ Please move back — you're too close.\n\n" +
//                                           "Step back until the oval guide turns GREEN."; break;
//                            case FaceGuideOverlay.FaceAlignment.TooFar:
//                                alignMsg = "⚠️ Please move closer to the camera.\n\n" +
//                                           "Step forward until the oval guide turns GREEN."; break;
//                            case FaceGuideOverlay.FaceAlignment.OffCenter:
//                                alignMsg = "⚠️ Please centre your face in the oval guide.\n\n" +
//                                           "Adjust your position until centred."; break;
//                            default:
//                                alignMsg = "⚠️ Please align your face properly.\n\n" +
//                                           "Wait until the oval guide turns GREEN before scanning."; break;
//                        }
//                        MessageBox.Show(alignMsg, "Face Not Aligned",
//                            MessageBoxButtons.OK, MessageBoxIcon.Information);
//                        return;
//                    }

//                    // ── 4. Minimum face-size check ────────────────────────────
//                    int faceArea = largestFace.Width * largestFace.Height;
//                    int frameArea = 680 * 389;
//                    double faceAreaRatio = (double)faceArea / frameArea;

//                    if (faceAreaRatio < MIN_FACE_AREA_RATIO)
//                    {
//                        MessageBox.Show(
//                            "⚠️ Please move closer to the camera.\n\n" +
//                            "Your face must be clearly visible for verification.",
//                            "Too Far", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                        return;
//                    }

//                    // ── 5. Extract face ROI from original high-res frame ──────
//                    float scaleX = (float)frame.Width / 680f;
//                    float scaleY = (float)frame.Height / 389f;

//                    Rect originalFaceRect = new Rect(
//                        (int)(largestFace.X * scaleX),
//                        (int)(largestFace.Y * scaleY),
//                        (int)(largestFace.Width * scaleX),
//                        (int)(largestFace.Height * scaleY));

//                    originalFaceRect = new Rect(
//                        Math.Max(0, originalFaceRect.X),
//                        Math.Max(0, originalFaceRect.Y),
//                        Math.Min(originalFaceRect.Width, frame.Width - originalFaceRect.X),
//                        Math.Min(originalFaceRect.Height, frame.Height - originalFaceRect.Y));

//                    using (Mat faceROI = new Mat(frame, originalFaceRect))
//                    {
//                        // ── 6+7. NEW: dlib landmark liveness check ────────────
//                        //   Gates: blink detection (EAR) + micro-motion
//                        //          + texture + glare — all in one call.
//                        if (_livenessDetector == null)
//                        {
//                            MessageBox.Show(
//                                "❌ Liveness detection is unavailable.\n\n" +
//                                "The landmark model file (shape_predictor_68_face_landmarks.dat) " +
//                                "is missing from the Release folder.\n\n" +
//                                "Please contact your administrator.",
//                                "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                            return;
//                        }

//                        SetStatusLabel("👁 Please blink naturally…", Color.Yellow);

//                        var (livenessOk, livenessReason) =
//                            await _livenessDetector.RunAsync(
//                                capture,        // VideoCapture field
//                                captureLock,    // lock object field
//                                resizedFrame,   // already flipped + resized
//                                largestFace);   // face Rect in 680×389 space

//                        if (!livenessOk)
//                        {
//                            LogSpoofingAttempt(null, livenessReason);
//                            MessageBox.Show(
//                                $"{livenessReason}\n\nThis attempt has been logged.",
//                                "Liveness Check Failed",
//                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                            return;
//                        }

//                        // ── 8. Generate face embedding ────────────────────────
//                        SetStatusLabel("🔍 Recognising face…", Color.Cyan);

//                        float[] liveEmbedding = GenerateEmbedding(faceROI);
//                        if (liveEmbedding == null)
//                        {
//                            MessageBox.Show(
//                                "❌ Failed to generate face embedding.\n\nPlease try again.",
//                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                            return;
//                        }

//                        // ── 9. Load DB embeddings and find best match ─────────
//                        var employeeList = LoadAllEmployeeEmbeddings();
//                        if (employeeList.Count == 0)
//                        {
//                            MessageBox.Show(
//                                "⚠️ No registered employees found in database.\n\n" +
//                                "Please register employees first.",
//                                "Database Empty",
//                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                            return;
//                        }

//                        float bestSimilarity = 0f;
//                        EmployeeFaceData bestMatch = null;

//                        foreach (var emp in employeeList)
//                        {
//                            float sim = CosineSimilarity(liveEmbedding, emp.Embedding);
//                            if (sim > bestSimilarity) { bestSimilarity = sim; bestMatch = emp; }
//                        }

//                        // ── 10. Similarity threshold ──────────────────────────
//                        if (bestSimilarity < 0.85f)
//                        {
//                            LogSpoofingAttempt(null,
//                                $"Face not recognised. Best similarity: {bestSimilarity * 100:F1}%");

//                            MessageBox.Show(
//                                $"❌ Face not recognised.\n\n" +
//                                $"Best match: {bestSimilarity * 100:F2}%  (required: 85%)\n\n" +
//                                "If you are a registered employee, please ensure:\n" +
//                                "• Good lighting conditions\n" +
//                                "• Face is clearly visible\n" +
//                                "• You are looking directly at the camera\n\n" +
//                                "If the problem persists, contact your administrator.",
//                                "Unknown Face",
//                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                            return;
//                        }

//                        // ── 11. Determine action (Time In / Time Out) ─────────
//                        string employeeName = bestMatch.Name;
//                        int employeeID = bestMatch.EmployeeID;

//                        DateTime now = DateTime.Now;
//                        TimeSpan currentTime = now.TimeOfDay;

//                        using (SqlConnection conn = new SqlConnection(ConnString))
//                        {
//                            conn.Open();

//                            DateTime? timeIn = null;
//                            DateTime? timeOut = null;

//                            using (SqlCommand cmd = new SqlCommand(
//                                "SELECT TimeIn, TimeOut FROM Attendance " +
//                                "WHERE EmployeeID=@id AND AttendanceDate=@date", conn))
//                            {
//                                cmd.Parameters.AddWithValue("@id", employeeID);
//                                cmd.Parameters.AddWithValue("@date", now.Date);
//                                using (SqlDataReader reader = cmd.ExecuteReader())
//                                {
//                                    if (reader.Read())
//                                    {
//                                        if (!reader.IsDBNull(0)) timeIn = reader.GetDateTime(0);
//                                        if (!reader.IsDBNull(1)) timeOut = reader.GetDateTime(1);
//                                    }
//                                }
//                            }

//                            string actionStr;

//                            if (timeIn == null)
//                            {
//                                if (currentTime >= EarliestTimeIn && currentTime <= LateEnd)
//                                {
//                                    actionStr = "Time In";
//                                }
//                                else if (currentTime > LateEnd && currentTime <= AdminReviewEnd)
//                                {
//                                    UpdateLabelsForEmployee(employeeID, employeeName,
//                                        "Time In", false, "⚠️ Latest Time In is 9:00 AM");
//                                    MessageBox.Show(
//                                        $"⚠️ Latest Time In is 9:00 AM.\n\n" +
//                                        $"Current time: {now:hh:mm tt}\n" +
//                                        $"Employee: {employeeName}\n\n" +
//                                        "Please consult the Owner for approval.",
//                                        "Admin Approval Required",
//                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                                    return;
//                                }
//                                else if (currentTime >= TimeOutStart && currentTime <= TimeOutEnd)
//                                {
//                                    actionStr = "Time Out";
//                                }
//                                else
//                                {
//                                    UpdateLabelsForEmployee(employeeID, employeeName,
//                                        "", false, "❌ Attendance window closed");
//                                    MessageBox.Show(
//                                        $"❌ Attendance window closed.\n\n" +
//                                        $"Current time: {now:hh:mm tt}\n" +
//                                        $"Employee: {employeeName}\n\n" +
//                                        "Please contact your administrator.",
//                                        "Outside Operating Hours",
//                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                                    return;
//                                }
//                            }
//                            else if (timeOut == null)
//                            {
//                                if (currentTime >= TimeOutStart && currentTime <= TimeOutEnd)
//                                {
//                                    actionStr = "Time Out";
//                                }
//                                else
//                                {
//                                    UpdateLabelsForEmployee(employeeID, employeeName,
//                                        "Time Out", false,
//                                        "❌ Time Out: 10:01 AM – 6:00 PM only");
//                                    MessageBox.Show(
//                                        $"❌ Time Out is only allowed between 10:01 AM and 6:00 PM.\n\n" +
//                                        $"Current time: {now:hh:mm tt}\n" +
//                                        $"Employee: {employeeName}",
//                                        "Outside Time Out Window",
//                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                                    return;
//                                }
//                            }
//                            else
//                            {
//                                UpdateLabelsForEmployee(employeeID, employeeName,
//                                    "", false, "✅ Already completed for today");
//                                MessageBox.Show(
//                                    $"✅ Attendance already completed for today.\n\n" +
//                                    $"Time In:  {timeIn.Value:hh:mm tt}\n" +
//                                    $"Time Out: {timeOut.Value:hh:mm tt}\n\n" +
//                                    $"Employee: {employeeName}",
//                                    "Already Complete",
//                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
//                                return;
//                            }

//                            // ── 12. Record attendance ─────────────────────────
//                            bool success = RecordAttendance(employeeID, actionStr,
//                                out string failReason, out string empName,
//                                out string displayMsg);

//                            UpdateLabelsForEmployee(employeeID, employeeName,
//                                actionStr, success, displayMsg);

//                            if (success)
//                            {
//                                string successMsg =
//                                    $"✅ {actionStr} successful!\n\n" +
//                                    $"Employee:    {employeeName}\n" +
//                                    $"Employee ID: {employeeID}\n\n" +
//                                    $"{displayMsg}";

//                                if (actionStr == "Time Out" && timeIn == null)
//                                    successMsg +=
//                                        "\n\n⚠️ Note: This time-out requires admin " +
//                                        "verification due to missing time-in.";

//                                MessageBox.Show(successMsg, "Attendance Recorded",
//                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

//                                await Task.Delay(5000);
//                            }
//                            else
//                            {
//                                string title = string.IsNullOrEmpty(displayMsg) ? "Failed" : "Notice";
//                                string icon_msg = string.IsNullOrEmpty(displayMsg)
//                                    ? $"❌ {actionStr} failed.\n\nReason: {failReason}\n\nEmployee: {employeeName}"
//                                    : $"ℹ️ {displayMsg}\n\nReason: {failReason}\n\nEmployee: {employeeName}";

//                                MessageBox.Show(icon_msg, title, MessageBoxButtons.OK,
//                                    string.IsNullOrEmpty(displayMsg)
//                                        ? MessageBoxIcon.Error
//                                        : MessageBoxIcon.Information);
//                            }
//                        }
//                    }
//                }
//                finally
//                {
//                    frame?.Dispose();
//                    resizedFrame?.Dispose();
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    $"An error occurred:\n\n{ex.Message}\n\n" +
//                    "Please try again or contact your administrator.",
//                    "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//            finally
//            {
//                CapturefaceBtn.Enabled = true;
//                isCaptureInProgress = false;
//                SetStatusLabel("Please position your face", Color.White);
//            }
//        }
//    }
//}


//working with stopping of camera 10seconds ithink

//using AForge.Video.DirectShow;
//using OpenCvSharp;
//using OpenCvSharp.Dnn;
//using OpenCvSharp.Extensions;
//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using Microsoft.ML.OnnxRuntime;
//using Microsoft.ML.OnnxRuntime.Tensors;
//using System.Data.SqlClient;

//using OcvSize = OpenCvSharp.Size;

//namespace Siticone_hrms
//{
//    public partial class Facerecognitionkioskmode : Form
//    {
//        private FaceGuideOverlay _faceGuide;
//        private LivenessDetector _livenessDetector;

//        public DateTime CurrentTime { get; private set; }
//        private System.Windows.Forms.Timer labelResetTimer;

//        private VideoCapture capture;
//        private PictureBox previewBox;
//        private volatile bool isCameraRunning = false;
//        private Task cameraTask;
//        private CancellationTokenSource cameraCts;
//        private Net faceNet;

//        private Rect smoothedFace = new Rect();
//        private bool hasFace = false;

//        private readonly int dimThresholdSeconds = 15;
//        private readonly int sleepThresholdSeconds = 30;

//        private DateTime lastFaceTime;
//        private bool isDimMode = false;
//        private bool isSleepMode = false;
//        private int detectionInterval;

//        private double wakeBrightness = 0.3;
//        private int wakeFaceCounter = 0;
//        private DateTime sleepStartTime;

//        private Dictionary<int, string> LastAttendanceAction = new Dictionary<int, string>();

//        // ── Attendance time windows ───────────────────────────────────────────
//        private readonly TimeSpan EarliestTimeIn = new TimeSpan(7, 0, 0);
//        private readonly TimeSpan OnTimeEnd = new TimeSpan(8, 0, 0);
//        private readonly TimeSpan LateEnd = new TimeSpan(9, 0, 0);
//        private readonly TimeSpan AdminReviewEnd = new TimeSpan(10, 0, 0);
//        private readonly TimeSpan TimeOutStart = new TimeSpan(10, 1, 0);
//        private readonly TimeSpan TimeOutEnd = new TimeSpan(18, 0, 0);
//        private readonly TimeSpan ShiftStart = new TimeSpan(8, 0, 0);
//        private readonly TimeSpan ShiftEnd = new TimeSpan(17, 0, 0);
//        private readonly TimeSpan LunchStart = new TimeSpan(12, 0, 0);
//        private readonly TimeSpan LunchEnd = new TimeSpan(13, 0, 0);
//        // ─────────────────────────────────────────────────────────────────────

//        // Legacy fields
//        private byte[] lastFaceFrameHash = null;
//        private DateTime lastFaceFrameTime = DateTime.MinValue;
//        private bool timeInCooldownActive = false;

//        private readonly object captureLock = new object();
//        private bool isCaptureInProgress = false;
//        private Bitmap previewBitmap = null;
//        private readonly object previewLock = new object();
//        private const int TARGET_FPS = 25;
//        private const int TARGET_FRAME_MS = 1000 / TARGET_FPS;   // 40 ms
//        private const int FACE_DETECT_EVERY_N = 8;                   // ~3 detections/sec
//        private volatile bool _detectionPending = false;
//        private Rect[] _lastDetectedFaces = Array.Empty<Rect>();
//        private readonly object _detectionLock = new object();

//        // ── Minimum face area ────────────────────────────────────────────────
//        private const double MIN_FACE_AREA_RATIO = 0.04;

//        private const string ConnString =
//            @"Data Source=(LocalDB)\MSSQLLocalDB;" +
//            @"AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;" +
//            @"Integrated Security=True;Connect Timeout=30";

//        private readonly decimal PenaltyPerMinute = 1.00m;
//        private readonly decimal MissingLogPenalty = 50.00m;

//        // ======================================================================
//        // CONSTRUCTOR
//        // ======================================================================
//        public Facerecognitionkioskmode()
//        {
//            InitializeComponent();
//            this.Disposed += Facerecognitionkioskmode_Disposed;
//        }

//        // ======================================================================
//        // ENUMS
//        // ======================================================================
//        public enum AttendanceAction { TimeIn, TimeOut, AdminReview, Block }

//        public enum AttendanceState
//        {
//            None = 0, NoLog = 1, TimedIn = 2, TimedOut = 3,
//            Completed = 4, HalfDay = 5, Undertime = 6,
//            MissingTimeIn = 7, AdminReview = 8,
//            ForVerification = 9, Blocked = 10,
//        }

//        public class EmployeeFaceData
//        {
//            public int EmployeeID { get; set; }
//            public string Name { get; set; }
//            public float[] Embedding { get; set; }
//        }

//        // ======================================================================
//        // SPOOFING LOG
//        // ======================================================================
//        private void LogSpoofingAttempt(int? employeeID = null,
//            string details = "Liveness check failed — possible photo/video attack")
//        {
//            try
//            {
//                using (var conn = new SqlConnection(ConnString))
//                {
//                    conn.Open();
//                    const string createTable = @"
//                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='SecurityLog' AND xtype='U')
//                        CREATE TABLE SecurityLog (
//                            LogID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
//                            EventType NVARCHAR(50) NOT NULL, EventTime DATETIME NOT NULL,
//                            MachineName NVARCHAR(100) NULL, EmployeeID INT NULL,
//                            Details NVARCHAR(500) NULL)";
//                    using (var c = new SqlCommand(createTable, conn)) c.ExecuteNonQuery();

//                    const string insert = @"INSERT INTO SecurityLog
//                        (EventType,EventTime,MachineName,EmployeeID,Details)
//                        VALUES(@type,@time,@machine,@empId,@details)";
//                    using (var cmd = new SqlCommand(insert, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@type", "SpoofingAttempt");
//                        cmd.Parameters.AddWithValue("@time", DateTime.Now);
//                        cmd.Parameters.AddWithValue("@machine", Environment.MachineName);
//                        cmd.Parameters.AddWithValue("@empId", (object)employeeID ?? DBNull.Value);
//                        cmd.Parameters.AddWithValue("@details", details);
//                        cmd.ExecuteNonQuery();
//                    }
//                }
//            }
//            catch (Exception ex) { Console.WriteLine($"[SecurityLog] {ex.Message}"); }
//        }

//        // ======================================================================
//        // UI HELPERS
//        // ======================================================================
//        private void SetStatusLabel(string text, Color color)
//        {
//            if (AttendanceStatusLbl.InvokeRequired)
//                AttendanceStatusLbl.BeginInvoke((Action)(() =>
//                {
//                    AttendanceStatusLbl.Text = text;
//                    AttendanceStatusLbl.ForeColor = color;
//                }));
//            else
//            {
//                AttendanceStatusLbl.Text = text;
//                AttendanceStatusLbl.ForeColor = color;
//            }
//        }

//        // ======================================================================
//        // MISC UTILITIES
//        // ======================================================================
//        private byte[] ComputeFrameHash(Mat frame)
//        {
//            using (var resized = new Mat())
//            {
//                Cv2.Resize(frame, resized, new OcvSize(64, 64));
//                return resized.ImEncode(".bmp");
//            }
//        }

//        public void SetCurrentTime() { CurrentTime = DateTime.Now; }
//        public void DisplaySystemTime()
//        {
//            Currenttime.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy | hh:mm:ss tt");
//        }

//        // ======================================================================
//        // FORM LOAD
//        // ======================================================================
//        private void Facerecognitionkioskmode_Load(object sender, EventArgs e)
//        {
//            StopCamera();
//            faceNet?.Dispose();

//            try
//            {
//                string modelDir =
//                    @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release";

//                string modelFile = Path.Combine(modelDir, "res10_300x300_ssd_iter_140000_fp16.caffemodel");
//                string configFile = Path.Combine(modelDir, "deploy.prototxt");

//                if (!File.Exists(modelFile) || !File.Exists(configFile))
//                {
//                    MessageBox.Show(
//                        $"❌ DNN model or config file not found!\n\nExpected:\n{modelFile}\n{configFile}",
//                        "Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                faceNet = CvDnn.ReadNetFromCaffe(configFile, modelFile);
//                _faceGuide = new FaceGuideOverlay(680, 389);

//                // ── Liveness detector ────────────────────────────────────────
//                try
//                {
//                    _livenessDetector = new LivenessDetector(modelDir);
//                }
//                catch (Exception ex)
//                {
//                    string folderContents;
//                    try
//                    {
//                        var files = Directory.GetFiles(modelDir).Select(Path.GetFileName).ToArray();
//                        folderContents = files.Length == 0
//                            ? "(folder is empty)"
//                            : string.Join("\n  • ", files);
//                    }
//                    catch { folderContents = "(could not read folder)"; }

//                    MessageBox.Show(
//                        "⚠️ Could not load dlib landmark model.\n\n" +
//                        "── Error ──────────────────────────────\n" +
//                        ex.Message + "\n\n" +
//                        "── Files in Release folder ────────────\n  • " + folderContents + "\n\n" +
//                        "── What to do ─────────────────────────\n" +
//                        "1. Download: http://dlib.net/files/shape_predictor_68_face_landmarks.dat.bz2\n" +
//                        "2. Extract with 7-Zip → Extract Here\n" +
//                        "3. File must be named: shape_predictor_68_face_landmarks.dat\n" +
//                        "4. Place in: " + modelDir,
//                        "Liveness Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                }
//                // ─────────────────────────────────────────────────────────────

//                SetCurrentTime();
//                InitializeRealtimeClock();

//                lastFaceTime = DateTime.Now;
//                sleepStartTime = DateTime.Now;

//                InitializeCameraPreview();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error initializing: " + ex.Message);
//            }
//        }

//        // ======================================================================
//        // CAMERA INITIALISATION
//        // ======================================================================
//        public void InitializeCameraPreview()
//        {
//            if (previewBox == null)
//            {
//                previewBox = new PictureBox
//                {
//                    Dock = DockStyle.Fill,
//                    BackColor = Color.Black,
//                    SizeMode = PictureBoxSizeMode.StretchImage
//                };
//                Campanel.Controls.Add(previewBox);
//                Campanel.Controls.SetChildIndex(previewBox, 0);
//            }

//            int cameraIndex = GetCameraIndexByName("eMeet");
//            if (cameraIndex == -1)
//            {
//                MessageBox.Show("eMeet webcam not found. Please connect it first.");
//                return;
//            }

//            StartCamera(cameraIndex);
//        }

//        private int GetCameraIndexByName(string keyword)
//        {
//            var videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
//            for (int i = 0; i < videoDevices.Count; i++)
//                if (videoDevices[i].Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
//                    return i;
//            return -1;
//        }

//        private void StartCamera(int selectedCameraIndex)
//        {
//            try
//            {
//                StopCamera();

//                capture = new VideoCapture(selectedCameraIndex);
//                if (!capture.IsOpened())
//                {
//                    MessageBox.Show("Unable to open camera. Make sure your eMeet webcam is connected!");
//                    return;
//                }

//                // Ask the camera for 30 FPS at 640×480.
//                // The driver may give less — we accept whatever it provides
//                // and pace ourselves with TARGET_FPS below.
//                capture.Set(VideoCaptureProperties.FrameWidth, 640);
//                capture.Set(VideoCaptureProperties.FrameHeight, 480);
//                capture.Set(VideoCaptureProperties.Fps, 30);

//                // Read back what the camera actually agreed to
//                double actualFps = capture.Get(VideoCaptureProperties.Fps);
//                Console.WriteLine($"[Camera] Agreed FPS: {actualFps}");

//                smoothedFace = new Rect();
//                hasFace = false;
//                isDimMode = false;
//                isSleepMode = false;
//                lastFaceTime = DateTime.Now;
//                wakeBrightness = 1.0;
//                wakeFaceCounter = 0;
//                _detectionPending = false;

//                isCameraRunning = true;
//                cameraCts = new CancellationTokenSource();
//                var token = cameraCts.Token;
//                cameraTask = Task.Run(() => CameraLoop(token), token);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error starting camera: " + ex.Message);
//            }
//        }

//        // ======================================================================
//        // CAMERA LOOP  — high-FPS, non-blocking
//        // ======================================================================
//        private void CameraLoop(CancellationToken token)
//        {
//            // Pre-allocate all Mats once — reuse every frame to avoid GC pressure
//            var frame = new Mat();
//            var resizedFrame = new Mat();
//            var displayFrame = new Mat();

//            int frameCounter = 0;

//            // Frame-rate limiter: track when the NEXT frame should be sent to
//            // the UI so we sleep only the exact remainder, not a fixed 140 ms.
//            var nextFrameAt = DateTime.UtcNow;

//            try
//            {
//                while (!token.IsCancellationRequested && isCameraRunning)
//                {
//                    // ── 1. Read frame from camera ─────────────────────────────
//                    bool success;
//                    lock (captureLock)
//                    {
//                        if (capture == null || !capture.IsOpened())
//                        { Thread.Sleep(50); continue; }
//                        success = capture.Read(frame);
//                    }

//                    if (!success || frame.Empty()) { Thread.Sleep(5); continue; }

//                    // ── 2. Mirror + resize ────────────────────────────────────
//                    Cv2.Flip(frame, frame, FlipMode.Y);
//                    Cv2.Resize(frame, resizedFrame, new OcvSize(680, 389));

//                    frameCounter++;

//                    // ── 3. Kick off async face detection every N frames ───────
//                    // Detection runs on the thread pool — the camera loop
//                    // continues immediately without waiting for the DNN result.
//                    if (frameCounter % FACE_DETECT_EVERY_N == 0 && !_detectionPending)
//                    {
//                        _detectionPending = true;
//                        var frameForDetect = resizedFrame.Clone(); // clone for the async task

//                        Task.Run(() =>
//                        {
//                            try
//                            {
//                                Rect[] faces = DetectFacesSafely(frameForDetect);
//                                lock (_detectionLock)
//                                    _lastDetectedFaces = faces;
//                            }
//                            catch (Exception ex)
//                            {
//                                Console.WriteLine("[Detection] " + ex.Message);
//                            }
//                            finally
//                            {
//                                frameForDetect.Dispose();
//                                _detectionPending = false;
//                            }
//                        });
//                    }

//                    // ── 4. Apply latest detection results ─────────────────────
//                    Rect[] latestFaces;
//                    lock (_detectionLock) latestFaces = _lastDetectedFaces;

//                    UpdateIdleState(latestFaces.Length > 0);

//                    if (latestFaces.Length > 0)
//                    {
//                        var lf = latestFaces.OrderByDescending(f => f.Width * f.Height).First();
//                        smoothedFace = hasFace
//                            ? new Rect(
//                                (lf.X + smoothedFace.X * 2) / 3,
//                                (lf.Y + smoothedFace.Y * 2) / 3,
//                                (lf.Width + smoothedFace.Width * 2) / 3,
//                                (lf.Height + smoothedFace.Height * 2) / 3)
//                            : lf;
//                        hasFace = true;
//                    }
//                    else
//                    {
//                        hasFace = false;
//                    }

//                    // ── 5. Build display frame ────────────────────────────────
//                    resizedFrame.CopyTo(displayFrame);

//                    if (isSleepMode && !hasFace)
//                    {
//                        displayFrame *= 0.3;
//                        PutCenteredText(displayFrame, "SLEEP MODE");
//                    }
//                    else if (isDimMode && !hasFace)
//                    {
//                        displayFrame *= 0.7;
//                    }
//                    else if (_faceGuide != null)
//                    {
//                        try
//                        {
//                            _faceGuide.DrawGuide(displayFrame,
//                                hasFace ? smoothedFace : (Rect?)null,
//                                showInstructions: true);
//                        }
//                        catch (Exception ex) { Console.WriteLine("FaceGuide: " + ex.Message); }
//                    }

//                    // ── 6. Push to UI using BeginInvoke (non-blocking) ────────
//                    // BeginInvoke returns immediately — the camera thread never
//                    // stalls waiting for the UI thread to finish painting.
//                    DisplayFrameNonBlocking(displayFrame);

//                    // ── 7. Precise frame-rate limiter ─────────────────────────
//                    // Sleep only the remaining time until the next frame slot.
//                    // If processing took longer than TARGET_FRAME_MS we skip the
//                    // sleep entirely and go straight to the next frame.
//                    nextFrameAt = nextFrameAt.AddMilliseconds(TARGET_FRAME_MS);
//                    var sleepFor = nextFrameAt - DateTime.UtcNow;
//                    if (sleepFor.TotalMilliseconds > 1)
//                        Thread.Sleep((int)sleepFor.TotalMilliseconds);
//                    else
//                        nextFrameAt = DateTime.UtcNow; // reset if we fell behind
//                }
//            }
//            catch (Exception ex) { Console.WriteLine("CameraLoop error: " + ex.Message); }
//            finally
//            {
//                frame?.Dispose();
//                resizedFrame?.Dispose();
//                displayFrame?.Dispose();
//            }
//        }

//        // ── Idle/dim/sleep state machine (extracted so CameraLoop stays clean) ─
//        private void UpdateIdleState(bool facePresent)
//        {
//            if (facePresent)
//            {
//                lastFaceTime = DateTime.Now;
//                isSleepMode = false;
//                isDimMode = false;
//                return;
//            }

//            TimeSpan idle = DateTime.Now - lastFaceTime;

//            if (!isSleepMode && idle.TotalSeconds > sleepThresholdSeconds)
//            { isSleepMode = true; isDimMode = false; sleepStartTime = DateTime.Now; }
//            else if (!isDimMode && idle.TotalSeconds > dimThresholdSeconds)
//            { isDimMode = true; }
//            else if (isDimMode && idle.TotalSeconds <= dimThresholdSeconds)
//            { isDimMode = false; }
//        }

//        // ── Non-blocking display: convert + BeginInvoke ───────────────────────
//        // The Bitmap is created on the camera thread then handed to the UI thread
//        // via BeginInvoke. The camera thread does NOT wait for the UI to finish.
//        private void DisplayFrameNonBlocking(Mat frame)
//        {
//            if (previewBox == null || previewBox.IsDisposed || frame == null || frame.Empty())
//                return;

//            try
//            {
//                // Convert while still on the camera thread (no UI involvement)
//                Bitmap newBmp = BitmapConverter.ToBitmap(frame);

//                // BeginInvoke: fire-and-forget to the UI thread
//                if (previewBox.IsHandleCreated && !previewBox.IsDisposed)
//                {
//                    previewBox.BeginInvoke((Action)(() =>
//                    {
//                        if (previewBox.IsDisposed) { newBmp.Dispose(); return; }
//                        try
//                        {
//                            var old = previewBox.Image;
//                            previewBox.Image = newBmp;
//                            old?.Dispose();
//                        }
//                        catch { newBmp?.Dispose(); }
//                    }));
//                }
//                else
//                {
//                    newBmp.Dispose();
//                }
//            }
//            catch (Exception ex) { Console.WriteLine("Display error: " + ex.Message); }
//        }

//        // ======================================================================
//        // FACE DETECTION
//        // ======================================================================
//        private Rect[] DetectFacesSafely(Mat frame)
//        {
//            try
//            {
//                using (Mat blob = CvDnn.BlobFromImage(frame, 1.0,
//                    new OcvSize(300, 300), new Scalar(104, 177, 123), false, false))
//                {
//                    lock (faceNet)
//                    {
//                        faceNet.SetInput(blob);
//                        using (Mat det = faceNet.Forward())
//                        {
//                            var faces = new List<Rect>();
//                            for (int i = 0; i < det.Size(2); i++)
//                            {
//                                float conf = det.At<float>(0, 0, i, 2);
//                                if (conf > 0.5f)
//                                {
//                                    int x1 = (int)(det.At<float>(0, 0, i, 3) * frame.Width);
//                                    int y1 = (int)(det.At<float>(0, 0, i, 4) * frame.Height);
//                                    int x2 = (int)(det.At<float>(0, 0, i, 5) * frame.Width);
//                                    int y2 = (int)(det.At<float>(0, 0, i, 6) * frame.Height);
//                                    faces.Add(new Rect(x1, y1, x2 - x1, y2 - y1));
//                                }
//                            }
//                            return faces.ToArray();
//                        }
//                    }
//                }
//            }
//            catch { return Array.Empty<Rect>(); }
//        }

//        private void PutCenteredText(Mat mat, string text)
//        {
//            Cv2.PutText(mat, text,
//                new OpenCvSharp.Point(mat.Width / 4, mat.Height / 2),
//                HersheyFonts.HersheySimplex, 1.2, Scalar.Red, 3);
//        }

//        // ======================================================================
//        // DISPOSE / STOP
//        // ======================================================================
//        private void Facerecognitionkioskmode_Disposed(object sender, EventArgs e)
//        {
//            StopCamera();
//            faceNet?.Dispose();
//            _livenessDetector?.Dispose();
//        }

//        private void StopCamera()
//        {
//            try
//            {
//                isCameraRunning = false;
//                cameraCts?.Cancel();

//                if (cameraTask != null && !cameraTask.IsCompleted)
//                    cameraTask.Wait(1500);

//                lock (captureLock)
//                {
//                    if (capture != null)
//                    {
//                        try { if (capture.IsOpened()) capture.Release(); capture.Dispose(); }
//                        catch (Exception ex) { Console.WriteLine("Camera release: " + ex.Message); }
//                        finally { capture = null; }
//                    }
//                }

//                lock (previewLock) { previewBitmap?.Dispose(); previewBitmap = null; }

//                if (previewBox != null && !previewBox.IsDisposed)
//                {
//                    void ClearPreview()
//                    {
//                        var old = previewBox.Image;
//                        previewBox.Image = null;
//                        old?.Dispose();
//                    }
//                    if (previewBox.InvokeRequired)
//                        try { previewBox.Invoke((Action)ClearPreview); } catch { }
//                    else
//                        ClearPreview();
//                }

//                cameraCts?.Dispose();
//                cameraCts = null;
//                cameraTask = null;
//            }
//            catch (Exception ex) { Console.WriteLine("StopCamera: " + ex.Message); }
//        }

//        private void InitializeRealtimeClock()
//        {
//            var timer = new System.Windows.Forms.Timer { Interval = 1000 };
//            timer.Tick += (s, e) => DisplaySystemTime();
//            timer.Start();
//        }

//        protected override void OnFormClosing(FormClosingEventArgs e)
//        {
//            StopCamera();
//            base.OnFormClosing(e);
//        }

//        private void Campanel_Paint(object sender, PaintEventArgs e) { }
//        private void Currenttimelabel_Click(object sender, EventArgs e) { }

//        // ======================================================================
//        // ADMIN ACCESS
//        // ======================================================================
//        private void AdminAccess_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            using (AdminLoginForm loginForm = new AdminLoginForm())
//            {
//                DialogResult result = loginForm.ShowDialog();
//                if (result == DialogResult.OK && AdminLoginForm.IsAuthenticated)
//                {
//                    if (AdminLoginForm.LoggedInRole == "Owner" ||
//                        AdminLoginForm.LoggedInRole == "SuperAdmin" ||
//                        AdminLoginForm.LoggedInRole == "Admin")
//                    {
//                        try
//                        {
//                            Siticone_hrms.Helpers.AuditLogger.LogEvent(
//                            "Admin Access",
//                            $"{AdminLoginForm.LoggedInRole} accessed HRMS from kiosk",
//                            AdminLoginForm.LoggedInEmail, true);
//                        }
//                        catch { }
//                        new JeffnJessHRMgmtSystem().Show();
//                    }
//                    else
//                    {
//                        MessageBox.Show(
//                            $"Access denied.\n\nYour role: {AdminLoginForm.LoggedInRole}\n" +
//                            "Required: Owner, SuperAdmin, or Admin",
//                            "Unauthorized Access", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                        try
//                        {
//                            Siticone_hrms.Helpers.AuditLogger.LogEvent(
//                            "Access Denied",
//                            $"Role '{AdminLoginForm.LoggedInRole}' attempted admin access",
//                            AdminLoginForm.LoggedInEmail, false);
//                        }
//                        catch { }
//                    }
//                }
//                else if (result != DialogResult.Cancel)
//                    MessageBox.Show("Authentication failed or was cancelled.",
//                        "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Information);
//            }
//        }

//        // ======================================================================
//        // EMBEDDING GENERATION
//        // ======================================================================
//        private float[] GenerateEmbedding(Mat faceImage)
//        {
//            try
//            {
//                Cv2.Resize(faceImage, faceImage, new OpenCvSharp.Size(112, 112));
//                var blob = new float[1 * 3 * 112 * 112];
//                int index = 0;
//                for (int y = 0; y < 112; y++)
//                    for (int x = 0; x < 112; x++)
//                    {
//                        var color = faceImage.At<Vec3b>(y, x);
//                        blob[index++] = color[2] / 255.0f;
//                        blob[index++] = color[1] / 255.0f;
//                        blob[index++] = color[0] / 255.0f;
//                    }
//                var inputTensor = new DenseTensor<float>(blob, new[] { 1, 3, 112, 112 });
//                string modelPath =
//                    @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release\w600k_mbf.onnx";
//                using (var session = new InferenceSession(modelPath))
//                {
//                    var inputs = new List<NamedOnnxValue>
//                        { NamedOnnxValue.CreateFromTensor("input.1", inputTensor) };
//                    using (var results = session.Run(inputs))
//                        return results.First().AsEnumerable<float>().ToArray();
//                }
//            }
//            catch (Exception ex) { MessageBox.Show("Embedding failed: " + ex.Message); return null; }
//        }

//        private float CosineSimilarity(float[] v1, float[] v2)
//        {
//            float dot = 0f, mag1 = 0f, mag2 = 0f;
//            int len = Math.Min(v1.Length, v2.Length);
//            for (int i = 0; i < len; i++)
//            { dot += v1[i] * v2[i]; mag1 += v1[i] * v1[i]; mag2 += v2[i] * v2[i]; }
//            double denom = Math.Sqrt(mag1) * Math.Sqrt(mag2);
//            return denom <= 1e-12 ? 0f : (float)(dot / denom);
//        }

//        private List<EmployeeFaceData> LoadAllEmployeeEmbeddings()
//        {
//            var list = new List<EmployeeFaceData>();
//            try
//            {
//                using (var conn = new SqlConnection(ConnString))
//                {
//                    conn.Open();
//                    const string query =
//                        "SELECT EmployeeID,FullName,FaceEmbedding FROM Employees WHERE FaceEmbedding IS NOT NULL";
//                    using (var cmd = new SqlCommand(query, conn))
//                    using (var reader = cmd.ExecuteReader())
//                    {
//                        while (reader.Read())
//                        {
//                            byte[] bytes = (byte[])reader["FaceEmbedding"];
//                            float[] emb = new float[bytes.Length / 4];
//                            Buffer.BlockCopy(bytes, 0, emb, 0, bytes.Length);
//                            list.Add(new EmployeeFaceData
//                            {
//                                EmployeeID = reader.GetInt32(0),
//                                Name = reader.GetString(1),
//                                Embedding = emb
//                            });
//                        }
//                    }
//                }
//            }
//            catch (Exception ex) { MessageBox.Show("Database error: " + ex.Message); }
//            return list;
//        }

//        // ======================================================================
//        // DUPLICATE-SCAN THROTTLE
//        // ======================================================================
//        private static readonly Dictionary<int, DateTime> LastScan = new Dictionary<int, DateTime>();

//        // ======================================================================
//        // RECORD ATTENDANCE
//        // ======================================================================
//        private bool RecordAttendance(int employeeID, string action,
//            out string failReason, out string employeeName, out string displayMessage)
//        {
//            failReason = employeeName = displayMessage = string.Empty;

//            DateTime now = DateTime.Now;
//            DateTime today = now.Date;
//            TimeSpan currentTime = now.TimeOfDay;

//            if (LastScan.TryGetValue(employeeID, out DateTime last) &&
//                (now - last).TotalSeconds < 30)
//            { failReason = "Duplicate scan. Please wait before scanning again."; return false; }
//            LastScan[employeeID] = now;

//            bool attendanceRecorded = false;

//            using (var conn = new SqlConnection(ConnString))
//            {
//                conn.Open();

//                using (var cmd = new SqlCommand("SELECT FullName FROM Employees WHERE EmployeeID=@id", conn))
//                {
//                    cmd.Parameters.AddWithValue("@id", employeeID);
//                    var r = cmd.ExecuteScalar();
//                    if (r != null) employeeName = r.ToString();
//                }

//                DateTime? timeIn = null, timeOut = null;
//                bool recordExists = false;

//                using (var c = new SqlCommand(
//                    "SELECT TimeIn,TimeOut FROM Attendance WHERE EmployeeID=@id AND AttendanceDate=@d", conn))
//                {
//                    c.Parameters.AddWithValue("@id", employeeID);
//                    c.Parameters.AddWithValue("@d", today);
//                    using (var r = c.ExecuteReader())
//                    {
//                        if (r.Read())
//                        {
//                            recordExists = true;
//                            if (!r.IsDBNull(0)) timeIn = r.GetDateTime(0);
//                            if (!r.IsDBNull(1)) timeOut = r.GetDateTime(1);
//                        }
//                    }
//                }

//                if (action == "Time In")
//                {
//                    if (timeIn != null)
//                    { failReason = "Already timed in."; displayMessage = $"Already timed in at {timeIn.Value:hh:mm tt}"; return false; }

//                    if (currentTime < EarliestTimeIn)
//                    { failReason = $"Time In not allowed before {EarliestTimeIn:hh\\:mm} AM"; return false; }

//                    if (currentTime > LateEnd)
//                    {
//                        if (currentTime <= AdminReviewEnd)
//                        { failReason = "Latest Time In is 9:00 AM. Consult The Owner First."; displayMessage = "⚠️ Admin Approval Required"; }
//                        else
//                        { failReason = "Time In window closed. Only Time Out allowed after 10:00 AM."; }
//                        return false;
//                    }

//                    bool isLate = currentTime > OnTimeEnd;
//                    int lateMinutes = isLate ? (int)(currentTime - ShiftStart).TotalMinutes : 0;
//                    string status = isLate ? "Late" : "Present";
//                    string remarks = isLate ? $"Late by {lateMinutes} min/s" : "On time";

//                    string sql = recordExists
//                        ? "UPDATE Attendance SET TimeIn=@t,Status=@s,Remarks=@r,IsLate=@il,LateMinutes=@lm WHERE EmployeeID=@id AND AttendanceDate=@d"
//                        : "INSERT INTO Attendance(EmployeeID,AttendanceDate,TimeIn,Status,Remarks,IsLate,LateMinutes) VALUES(@id,@d,@t,@s,@r,@il,@lm)";

//                    using (var cmd = new SqlCommand(sql, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@t", now);
//                        cmd.Parameters.AddWithValue("@s", status);
//                        cmd.Parameters.AddWithValue("@r", remarks);
//                        cmd.Parameters.AddWithValue("@il", isLate);
//                        cmd.Parameters.AddWithValue("@lm", lateMinutes);
//                        cmd.Parameters.AddWithValue("@id", employeeID);
//                        cmd.Parameters.AddWithValue("@d", today);
//                        cmd.ExecuteNonQuery();
//                    }
//                    displayMessage = $"Time In: {now:hh:mm:ss tt}";
//                    attendanceRecorded = true;
//                }
//                else if (action == "Time Out")
//                {
//                    if (timeOut != null)
//                    { failReason = "Already timed out."; displayMessage = $"Already timed out at {timeOut.Value:hh:mm tt}"; return false; }

//                    if (currentTime < TimeOutStart || currentTime > TimeOutEnd)
//                    { failReason = $"Time Out only allowed between {TimeOutStart:hh\\:mm} AM and {TimeOutEnd:hh\\:mm} PM"; return false; }

//                    if (timeIn == null)
//                    {
//                        string sql = recordExists
//                            ? "UPDATE Attendance SET TimeOut=@t,Status=@s,Remarks=@r,MissingTimeLogs=@mtl WHERE EmployeeID=@id AND AttendanceDate=@d"
//                            : "INSERT INTO Attendance(EmployeeID,AttendanceDate,TimeOut,Status,Remarks,MissingTimeLogs) VALUES(@id,@d,@t,@s,@r,@mtl)";
//                        using (var cmd = new SqlCommand(sql, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@t", now);
//                            cmd.Parameters.AddWithValue("@s", "Admin Verification Required");
//                            cmd.Parameters.AddWithValue("@r", "Missing Time In – For Verification");
//                            cmd.Parameters.AddWithValue("@mtl", 1);
//                            cmd.Parameters.AddWithValue("@id", employeeID);
//                            cmd.Parameters.AddWithValue("@d", today);
//                            cmd.ExecuteNonQuery();
//                        }
//                        displayMessage = $"Time Out: {now:hh:mm:ss tt}\n⚠️ Admin Verification Required";
//                        failReason = "Time-out recorded, requires admin verification.";
//                        return true;
//                    }
//                    else
//                    {
//                        var (statusFinal, remarksFinal, totalHours, isLate, lateMinutes,
//                             isUndertime, undertimeHours, missingLogs) =
//                            ComputeAttendanceStatus(timeIn, now, ShiftStart, ShiftEnd, LunchStart, LunchEnd);

//                        using (var cmd = new SqlCommand(
//                            @"UPDATE Attendance SET TimeOut=@o,Status=@s,TotalHoursWorked=@h,Remarks=@r,
//                              IsLate=@il,LateMinutes=@lm,IsUndertime=@iu,UndertimeHours=@uh,MissingTimeLogs=@mtl
//                              WHERE EmployeeID=@id AND AttendanceDate=@d", conn))
//                        {
//                            cmd.Parameters.AddWithValue("@o", now);
//                            cmd.Parameters.AddWithValue("@s", statusFinal);
//                            cmd.Parameters.AddWithValue("@h", totalHours);
//                            cmd.Parameters.AddWithValue("@r", remarksFinal);
//                            cmd.Parameters.AddWithValue("@il", isLate);
//                            cmd.Parameters.AddWithValue("@lm", lateMinutes);
//                            cmd.Parameters.AddWithValue("@iu", isUndertime);
//                            cmd.Parameters.AddWithValue("@uh", undertimeHours);
//                            cmd.Parameters.AddWithValue("@mtl", missingLogs);
//                            cmd.Parameters.AddWithValue("@id", employeeID);
//                            cmd.Parameters.AddWithValue("@d", today);
//                            cmd.ExecuteNonQuery();
//                        }
//                        displayMessage = $"Time Out: {now:hh:mm:ss tt}";
//                        attendanceRecorded = true;
//                    }
//                }
//            }
//            return attendanceRecorded;
//        }

//        // ======================================================================
//        // COMPUTE ATTENDANCE STATUS
//        // ======================================================================
//        private (string status, string remarks, double totalHoursWorked,
//                 bool isLate, int lateMinutes,
//                 bool isUndertime, decimal undertimeHours, int missingTimeLogs)
//            ComputeAttendanceStatus(
//                DateTime? timeIn, DateTime? timeOut,
//                TimeSpan shiftStart, TimeSpan shiftEnd,
//                TimeSpan lunchStart, TimeSpan lunchEnd)
//        {
//            if (!timeIn.HasValue && !timeOut.HasValue)
//                return ("Absent", "No Time In/Out recorded", 0, false, 0, false, 0, 2);
//            if (!timeIn.HasValue)
//                return ("Admin Verification Required", "Missing Time In – For Verification", 0, false, 0, false, 0, 1);
//            if (!timeOut.HasValue)
//                return ("Admin Verification Required", "Missing Time Out – For Verification", 0, false, 0, false, 0, 1);

//            bool isLate = timeIn.Value.TimeOfDay > shiftStart;
//            int lateMinutes = isLate ? (int)(timeIn.Value.TimeOfDay - shiftStart).TotalMinutes : 0;
//            bool isUndertime = timeOut.Value.TimeOfDay < shiftEnd;
//            decimal undertimeHours = isUndertime ? (decimal)(shiftEnd - timeOut.Value.TimeOfDay).TotalHours : 0;

//            DateTime adjIn = timeIn.Value < timeIn.Value.Date + shiftStart ? timeIn.Value.Date + shiftStart : timeIn.Value;
//            DateTime adjOut = timeOut.Value > timeOut.Value.Date + shiftEnd ? timeOut.Value.Date + shiftEnd : timeOut.Value;

//            double hours = (adjOut - adjIn).TotalHours;
//            if (adjIn.TimeOfDay < lunchStart && adjOut.TimeOfDay > lunchEnd) hours -= 1;
//            hours = Math.Max(0, hours);

//            bool isHalfDay = hours < 4;

//            if (!isLate && !isUndertime && hours >= 7)
//                return ("Present", "On time / Full Day – Completed 8 hours", hours, false, 0, false, 0, 0);
//            if (isLate && !isUndertime && hours >= 7)
//            {
//                int h = lateMinutes / 60, m = lateMinutes % 60;
//                string t = h > 0 ? $"Late by {h} hr/s and {m} min/s" : $"Late by {m} min/s";
//                return ("Late", t, hours, true, lateMinutes, false, 0, 0);
//            }
//            if (!isLate && isUndertime && hours >= 4)
//            {
//                var by = shiftEnd - timeOut.Value.TimeOfDay;
//                return ("Present / Undertime", $"Undertime by {by.Hours} hr/s and {by.Minutes} min/s",
//                        hours, false, 0, true, undertimeHours, 0);
//            }
//            if (isLate && isUndertime && hours >= 4)
//            {
//                var lb = timeIn.Value.TimeOfDay - shiftStart;
//                var ub = shiftEnd - timeOut.Value.TimeOfDay;
//                return ("Late / Undertime",
//                        $"Late by {lb.Minutes} min/s, Undertime by {ub.Hours} hr/s and {ub.Minutes} min/s",
//                        hours, true, lateMinutes, true, undertimeHours, 0);
//            }
//            if (isHalfDay && !isLate)
//                return ("Half-Day – Admin Adjustment Required", $"Half-Day – Worked {Math.Round(hours, 2)} hrs",
//                        hours, false, 0, true, undertimeHours, 0);
//            if (isHalfDay && isLate)
//            {
//                int h = lateMinutes / 60, m = lateMinutes % 60;
//                string t = h > 0 ? $"Late by {h} hr/s and {m} min/s" : $"Late by {m} min/s";
//                return ("Half-Day – Admin Adjustment Required",
//                        $"{t}, Half-Day – Worked {Math.Round(hours, 2)} hrs",
//                        hours, true, lateMinutes, true, undertimeHours, 0);
//            }
//            return ("Present", "Attendance recorded", hours, isLate, lateMinutes, isUndertime, undertimeHours, 0);
//        }

//        // ======================================================================
//        // UI LABEL HELPERS
//        // ======================================================================
//        private void UpdateLabelsForEmployee(int employeeID, string employeeName,
//            string action, bool success, string displayMessage)
//        {
//            if (EmpIdLbl.InvokeRequired)
//            {
//                EmpIdLbl.BeginInvoke((Action)(() =>
//                    UpdateLabelsForEmployee(employeeID, employeeName, action, success, displayMessage)));
//                return;
//            }

//            labelResetTimer?.Stop();
//            labelResetTimer?.Dispose();

//            EmpIdLbl.Text = $"EMPLOYEE ID: {employeeID}";
//            EmpIdLbl.ForeColor = success ? Color.Green : Color.Red;

//            if (success)
//            {
//                EmployeeName.Text = action == "Time In" ? $"Welcome, {employeeName}" : $"Goodbye, {employeeName}";
//                EmployeeName.ForeColor = Color.Green;
//            }
//            else
//            {
//                EmployeeName.Text = employeeName;
//                EmployeeName.ForeColor = Color.Red;
//            }

//            AttendanceStatusLbl.Text = displayMessage;
//            AttendanceStatusLbl.ForeColor = success ? Color.Green : Color.Red;

//            labelResetTimer = new System.Windows.Forms.Timer { Interval = 6000 };
//            labelResetTimer.Tick += (s, e) =>
//            {
//                ResetLabelsToDefault();
//                labelResetTimer.Stop();
//                labelResetTimer.Dispose();
//                labelResetTimer = null;
//            };
//            labelResetTimer.Start();
//        }

//        private void ResetLabelsToDefault()
//        {
//            if (EmpIdLbl.InvokeRequired) { EmpIdLbl.BeginInvoke((Action)ResetLabelsToDefault); return; }
//            EmpIdLbl.Text = "EMPLOYEE ID:";
//            EmpIdLbl.ForeColor = Color.White;
//            EmployeeName.Text = "Ready to Scan";
//            EmployeeName.ForeColor = Color.White;
//            AttendanceStatusLbl.Text = "Please position your face";
//            AttendanceStatusLbl.ForeColor = Color.White;
//        }

//        // ======================================================================
//        // CAPTURE FACE BUTTON
//        // ======================================================================
//        private async void CapturefaceBtn_Click(object sender, EventArgs e)
//        {
//            if (isCaptureInProgress) return;
//            isCaptureInProgress = true;
//            CapturefaceBtn.Enabled = false;

//            try
//            {
//                if (capture == null || !capture.IsOpened())
//                {
//                    MessageBox.Show("Camera not initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                Mat frame = new Mat();
//                Mat resizedFrame = new Mat();

//                try
//                {
//                    lock (captureLock)
//                    {
//                        if (!capture.Read(frame) || frame.Empty())
//                        {
//                            MessageBox.Show("No camera frame detected.", "Camera Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                            return;
//                        }
//                    }

//                    Cv2.Flip(frame, frame, FlipMode.Y);
//                    Cv2.Resize(frame, resizedFrame, new OcvSize(680, 389));

//                    Rect[] faces = DetectFacesSafely(resizedFrame);
//                    if (faces.Length == 0)
//                    {
//                        MessageBox.Show(
//                            "❌ No face detected!\n\nPlease ensure:\n• Your face is visible\n• You are in the oval guide\n• There is adequate lighting",
//                            "No Face Detected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                        return;
//                    }

//                    var largestFace = faces.OrderByDescending(f => f.Width * f.Height).First();

//                    if (_faceGuide != null && !_faceGuide.IsFaceProperlyAligned(largestFace))
//                    {
//                        var alignment = _faceGuide.CheckFaceAlignment(largestFace);
//                        string alignMsg;
//                        switch (alignment)
//                        {
//                            case FaceGuideOverlay.FaceAlignment.TooClose:
//                                alignMsg = "⚠️ Please move back — you're too close.\n\nStep back until the oval guide turns GREEN."; break;
//                            case FaceGuideOverlay.FaceAlignment.TooFar:
//                                alignMsg = "⚠️ Please move closer to the camera.\n\nStep forward until the oval guide turns GREEN."; break;
//                            case FaceGuideOverlay.FaceAlignment.OffCenter:
//                                alignMsg = "⚠️ Please centre your face in the oval guide.\n\nAdjust your position until centred."; break;
//                            default:
//                                alignMsg = "⚠️ Please align your face properly.\n\nWait until the oval guide turns GREEN before scanning."; break;
//                        }
//                        MessageBox.Show(alignMsg, "Face Not Aligned", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                        return;
//                    }

//                    int faceArea = largestFace.Width * largestFace.Height;
//                    double faceAreaRatio = (double)faceArea / (680 * 389);
//                    if (faceAreaRatio < MIN_FACE_AREA_RATIO)
//                    {
//                        MessageBox.Show("⚠️ Please move closer to the camera.\n\nYour face must be clearly visible.",
//                            "Too Far", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                        return;
//                    }

//                    float scaleX = (float)frame.Width / 680f;
//                    float scaleY = (float)frame.Height / 389f;
//                    Rect originalFaceRect = new Rect(
//                        (int)(largestFace.X * scaleX), (int)(largestFace.Y * scaleY),
//                        (int)(largestFace.Width * scaleX), (int)(largestFace.Height * scaleY));
//                    originalFaceRect = new Rect(
//                        Math.Max(0, originalFaceRect.X), Math.Max(0, originalFaceRect.Y),
//                        Math.Min(originalFaceRect.Width, frame.Width - originalFaceRect.X),
//                        Math.Min(originalFaceRect.Height, frame.Height - originalFaceRect.Y));

//                    using (Mat faceROI = new Mat(frame, originalFaceRect))
//                    {
//                        if (_livenessDetector == null)
//                        {
//                            MessageBox.Show(
//                                "❌ Liveness detection unavailable.\n\nThe landmark model file is missing.\nPlease contact your administrator.",
//                                "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                            return;
//                        }

//                        SetStatusLabel("👁 Please blink naturally…", Color.Yellow);

//                        var (livenessOk, livenessReason) =
//                            await _livenessDetector.RunAsync(capture, captureLock, resizedFrame, largestFace);

//                        if (!livenessOk)
//                        {
//                            LogSpoofingAttempt(null, livenessReason);
//                            MessageBox.Show($"{livenessReason}\n\nThis attempt has been logged.",
//                                "Liveness Check Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                            return;
//                        }

//                        SetStatusLabel("🔍 Recognising face…", Color.Cyan);

//                        float[] liveEmbedding = GenerateEmbedding(faceROI);
//                        if (liveEmbedding == null)
//                        {
//                            MessageBox.Show("❌ Failed to generate face embedding.\n\nPlease try again.",
//                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                            return;
//                        }

//                        var employeeList = LoadAllEmployeeEmbeddings();
//                        if (employeeList.Count == 0)
//                        {
//                            MessageBox.Show("⚠️ No registered employees found in database.",
//                                "Database Empty", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                            return;
//                        }

//                        float bestSimilarity = 0f;
//                        EmployeeFaceData bestMatch = null;
//                        foreach (var emp in employeeList)
//                        {
//                            float sim = CosineSimilarity(liveEmbedding, emp.Embedding);
//                            if (sim > bestSimilarity) { bestSimilarity = sim; bestMatch = emp; }
//                        }

//                        if (bestSimilarity < 0.85f)
//                        {
//                            LogSpoofingAttempt(null, $"Face not recognised. Best similarity: {bestSimilarity * 100:F1}%");
//                            MessageBox.Show(
//                                $"❌ Face not recognised.\n\nBest match: {bestSimilarity * 100:F2}%  (required: 85%)\n\n" +
//                                "Please ensure good lighting and look directly at the camera.\n" +
//                                "If the problem persists, contact your administrator.",
//                                "Unknown Face", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                            return;
//                        }

//                        string employeeName = bestMatch.Name;
//                        int employeeID = bestMatch.EmployeeID;
//                        DateTime now = DateTime.Now;
//                        TimeSpan currentTime = now.TimeOfDay;

//                        using (var conn = new SqlConnection(ConnString))
//                        {
//                            conn.Open();
//                            DateTime? timeIn = null, timeOut = null;

//                            using (var cmd = new SqlCommand(
//                                "SELECT TimeIn,TimeOut FROM Attendance WHERE EmployeeID=@id AND AttendanceDate=@date", conn))
//                            {
//                                cmd.Parameters.AddWithValue("@id", employeeID);
//                                cmd.Parameters.AddWithValue("@date", now.Date);
//                                using (var reader = cmd.ExecuteReader())
//                                {
//                                    if (reader.Read())
//                                    {
//                                        if (!reader.IsDBNull(0)) timeIn = reader.GetDateTime(0);
//                                        if (!reader.IsDBNull(1)) timeOut = reader.GetDateTime(1);
//                                    }
//                                }
//                            }

//                            string actionStr;
//                            if (timeIn == null)
//                            {
//                                if (currentTime >= EarliestTimeIn && currentTime <= LateEnd)
//                                    actionStr = "Time In";
//                                else if (currentTime > LateEnd && currentTime <= AdminReviewEnd)
//                                {
//                                    UpdateLabelsForEmployee(employeeID, employeeName, "Time In", false, "⚠️ Latest Time In is 9:00 AM");
//                                    MessageBox.Show($"⚠️ Latest Time In is 9:00 AM.\n\nCurrent time: {now:hh:mm tt}\nEmployee: {employeeName}\n\nPlease consult the Owner.",
//                                        "Admin Approval Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                                    return;
//                                }
//                                else if (currentTime >= TimeOutStart && currentTime <= TimeOutEnd)
//                                    actionStr = "Time Out";
//                                else
//                                {
//                                    UpdateLabelsForEmployee(employeeID, employeeName, "", false, "❌ Attendance window closed");
//                                    MessageBox.Show($"❌ Attendance window closed.\n\nCurrent time: {now:hh:mm tt}\nEmployee: {employeeName}",
//                                        "Outside Operating Hours", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                                    return;
//                                }
//                            }
//                            else if (timeOut == null)
//                            {
//                                if (currentTime >= TimeOutStart && currentTime <= TimeOutEnd)
//                                    actionStr = "Time Out";
//                                else
//                                {
//                                    UpdateLabelsForEmployee(employeeID, employeeName, "Time Out", false, "❌ Time Out: 10:01 AM – 6:00 PM only");
//                                    MessageBox.Show($"❌ Time Out only allowed between 10:01 AM and 6:00 PM.\n\nCurrent time: {now:hh:mm tt}\nEmployee: {employeeName}",
//                                        "Outside Time Out Window", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                                    return;
//                                }
//                            }
//                            else
//                            {
//                                UpdateLabelsForEmployee(employeeID, employeeName, "", false, "✅ Already completed for today");
//                                MessageBox.Show($"✅ Attendance already completed for today.\n\nTime In:  {timeIn.Value:hh:mm tt}\nTime Out: {timeOut.Value:hh:mm tt}\n\nEmployee: {employeeName}",
//                                    "Already Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                                return;
//                            }

//                            bool success = RecordAttendance(employeeID, actionStr,
//                                out string failReason, out string empName, out string displayMsg);

//                            UpdateLabelsForEmployee(employeeID, employeeName, actionStr, success, displayMsg);

//                            if (success)
//                            {
//                                string successMsg = $"✅ {actionStr} successful!\n\nEmployee:    {employeeName}\nEmployee ID: {employeeID}\n\n{displayMsg}";
//                                if (actionStr == "Time Out" && timeIn == null)
//                                    successMsg += "\n\n⚠️ Note: Admin verification required — missing time-in.";
//                                MessageBox.Show(successMsg, "Attendance Recorded", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                                await Task.Delay(5000);
//                            }
//                            else
//                            {
//                                string title = string.IsNullOrEmpty(displayMsg) ? "Failed" : "Notice";
//                                string icon_msg = string.IsNullOrEmpty(displayMsg)
//                                    ? $"❌ {actionStr} failed.\n\nReason: {failReason}\n\nEmployee: {employeeName}"
//                                    : $"ℹ️ {displayMsg}\n\nReason: {failReason}\n\nEmployee: {employeeName}";
//                                MessageBox.Show(icon_msg, title, MessageBoxButtons.OK,
//                                    string.IsNullOrEmpty(displayMsg) ? MessageBoxIcon.Error : MessageBoxIcon.Information);
//                            }
//                        }
//                    }
//                }
//                finally { frame?.Dispose(); resizedFrame?.Dispose(); }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"An error occurred:\n\n{ex.Message}\n\nPlease try again or contact your administrator.",
//                    "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//            finally
//            {
//                CapturefaceBtn.Enabled = true;
//                isCaptureInProgress = false;
//                SetStatusLabel("Please position your face", Color.White);
//            }
//        }
//    }
//}


//working bago baguhin ang design at kulay

//using AForge.Video.DirectShow;
//using OpenCvSharp;
//using OpenCvSharp.Dnn;
//using OpenCvSharp.Extensions;
//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using Microsoft.ML.OnnxRuntime;
//using Microsoft.ML.OnnxRuntime.Tensors;
//using System.Data.SqlClient;

//using OcvSize = OpenCvSharp.Size;

//namespace Siticone_hrms
//{
//    public partial class Facerecognitionkioskmode : Form
//    {
//        // ======================================================================
//        // FIELDS
//        // ======================================================================
//        private FaceGuideOverlay _faceGuide;
//        private LivenessDetector _livenessDetector;
//        // Shared frame buffer — camera loop writes here, liveness reads from here.
//        // This is what eliminates the camera pause during blink verification.
//        private readonly FrameBuffer _frameBuffer = new FrameBuffer();

//        public DateTime CurrentTime { get; private set; }
//        private System.Windows.Forms.Timer labelResetTimer;

//        private VideoCapture capture;
//        private PictureBox previewBox;
//        private volatile bool isCameraRunning = false;
//        private Task cameraTask;
//        private CancellationTokenSource cameraCts;
//        private Net faceNet;

//        private Rect smoothedFace = new Rect();
//        private bool hasFace = false;

//        private readonly int dimThresholdSeconds = 15;
//        private readonly int sleepThresholdSeconds = 30;

//        private DateTime lastFaceTime;
//        private bool isDimMode = false;
//        private bool isSleepMode = false;
//        private int detectionInterval;

//        private double wakeBrightness = 0.3;
//        private int wakeFaceCounter = 0;
//        private DateTime sleepStartTime;

//        private Dictionary<int, string> LastAttendanceAction = new Dictionary<int, string>();

//        // ── Attendance time windows ───────────────────────────────────────────
//        private readonly TimeSpan EarliestTimeIn = new TimeSpan(7, 0, 0);
//        private readonly TimeSpan OnTimeEnd = new TimeSpan(8, 0, 0);
//        private readonly TimeSpan LateEnd = new TimeSpan(9, 0, 0);
//        private readonly TimeSpan AdminReviewEnd = new TimeSpan(10, 0, 0);
//        private readonly TimeSpan TimeOutStart = new TimeSpan(10, 1, 0);
//        private readonly TimeSpan TimeOutEnd = new TimeSpan(18, 0, 0);
//        private readonly TimeSpan ShiftStart = new TimeSpan(8, 0, 0);
//        private readonly TimeSpan ShiftEnd = new TimeSpan(17, 0, 0);
//        private readonly TimeSpan LunchStart = new TimeSpan(12, 0, 0);
//        private readonly TimeSpan LunchEnd = new TimeSpan(13, 0, 0);
//        // ─────────────────────────────────────────────────────────────────────

//        // Legacy fields
//        private byte[] lastFaceFrameHash = null;
//        private DateTime lastFaceFrameTime = DateTime.MinValue;
//        private bool timeInCooldownActive = false;

//        private readonly object captureLock = new object();
//        private bool isCaptureInProgress = false;
//        private Bitmap previewBitmap = null;
//        private readonly object previewLock = new object();

//        // ── FPS CONTROL ───────────────────────────────────────────────────────
//        // Target: 25 FPS preview, face detection every 8 frames (~3/sec)
//        // Thread.Sleep is replaced by a precise frame-timer so we never
//        // oversleep and waste frames.
//        private const int TARGET_FPS = 25;
//        private const int TARGET_FRAME_MS = 1000 / TARGET_FPS;   // 40 ms
//        private const int FACE_DETECT_EVERY_N = 8;                   // ~3 detections/sec

//        // ── Non-blocking face detection ───────────────────────────────────────
//        // Detection runs on a SEPARATE thread pool task so the camera
//        // loop never stalls waiting for the DNN forward pass.
//        private volatile bool _detectionPending = false;
//        private Rect[] _lastDetectedFaces = Array.Empty<Rect>();
//        private readonly object _detectionLock = new object();

//        // ── Minimum face area ────────────────────────────────────────────────
//        private const double MIN_FACE_AREA_RATIO = 0.04;

//        private const string ConnString =
//            @"Data Source=(LocalDB)\MSSQLLocalDB;" +
//            @"AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;" +
//            @"Integrated Security=True;Connect Timeout=30";

//        private readonly decimal PenaltyPerMinute = 1.00m;
//        private readonly decimal MissingLogPenalty = 50.00m;

//        // ======================================================================
//        // CONSTRUCTOR
//        // ======================================================================
//        public Facerecognitionkioskmode()
//        {
//            InitializeComponent();
//            this.Disposed += Facerecognitionkioskmode_Disposed;
//        }

//        // ======================================================================
//        // ENUMS
//        // ======================================================================
//        public enum AttendanceAction { TimeIn, TimeOut, AdminReview, Block }

//        public enum AttendanceState
//        {
//            None = 0, NoLog = 1, TimedIn = 2, TimedOut = 3,
//            Completed = 4, HalfDay = 5, Undertime = 6,
//            MissingTimeIn = 7, AdminReview = 8,
//            ForVerification = 9, Blocked = 10,
//        }

//        public class EmployeeFaceData
//        {
//            public int EmployeeID { get; set; }
//            public string Name { get; set; }
//            public float[] Embedding { get; set; }
//        }

//        // ======================================================================
//        // SPOOFING LOG
//        // ======================================================================
//        private void LogSpoofingAttempt(int? employeeID = null,
//            string details = "Liveness check failed — possible photo/video attack")
//        {
//            try
//            {
//                using (var conn = new SqlConnection(ConnString))
//                {
//                    conn.Open();
//                    const string createTable = @"
//                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='SecurityLog' AND xtype='U')
//                        CREATE TABLE SecurityLog (
//                            LogID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
//                            EventType NVARCHAR(50) NOT NULL, EventTime DATETIME NOT NULL,
//                            MachineName NVARCHAR(100) NULL, EmployeeID INT NULL,
//                            Details NVARCHAR(500) NULL)";
//                    using (var c = new SqlCommand(createTable, conn)) c.ExecuteNonQuery();

//                    const string insert = @"INSERT INTO SecurityLog
//                        (EventType,EventTime,MachineName,EmployeeID,Details)
//                        VALUES(@type,@time,@machine,@empId,@details)";
//                    using (var cmd = new SqlCommand(insert, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@type", "SpoofingAttempt");
//                        cmd.Parameters.AddWithValue("@time", DateTime.Now);
//                        cmd.Parameters.AddWithValue("@machine", Environment.MachineName);
//                        cmd.Parameters.AddWithValue("@empId", (object)employeeID ?? DBNull.Value);
//                        cmd.Parameters.AddWithValue("@details", details);
//                        cmd.ExecuteNonQuery();
//                    }
//                }
//            }
//            catch (Exception ex) { Console.WriteLine($"[SecurityLog] {ex.Message}"); }
//        }

//        // ======================================================================
//        // UI HELPERS
//        // ======================================================================
//        private void SetStatusLabel(string text, Color color)
//        {
//            if (AttendanceStatusLbl.InvokeRequired)
//                AttendanceStatusLbl.BeginInvoke((Action)(() =>
//                {
//                    AttendanceStatusLbl.Text = text;
//                    AttendanceStatusLbl.ForeColor = color;
//                }));
//            else
//            {
//                AttendanceStatusLbl.Text = text;
//                AttendanceStatusLbl.ForeColor = color;
//            }
//        }

//        // ======================================================================
//        // MISC UTILITIES
//        // ======================================================================
//        private byte[] ComputeFrameHash(Mat frame)
//        {
//            using (var resized = new Mat())
//            {
//                Cv2.Resize(frame, resized, new OcvSize(64, 64));
//                return resized.ImEncode(".bmp");
//            }
//        }

//        public void SetCurrentTime() { CurrentTime = DateTime.Now; }
//        public void DisplaySystemTime()
//        {
//            Currenttime.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy | hh:mm:ss tt");
//        }

//        // ======================================================================
//        // FORM LOAD
//        // ======================================================================
//        private void Facerecognitionkioskmode_Load(object sender, EventArgs e)
//        {
//            StopCamera();
//            faceNet?.Dispose();

//            try
//            {
//                string modelDir =
//                    @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release";

//                string modelFile = Path.Combine(modelDir, "res10_300x300_ssd_iter_140000_fp16.caffemodel");
//                string configFile = Path.Combine(modelDir, "deploy.prototxt");

//                if (!File.Exists(modelFile) || !File.Exists(configFile))
//                {
//                    MessageBox.Show(
//                        $"❌ DNN model or config file not found!\n\nExpected:\n{modelFile}\n{configFile}",
//                        "Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                faceNet = CvDnn.ReadNetFromCaffe(configFile, modelFile);
//                _faceGuide = new FaceGuideOverlay(680, 389);

//                // ── Liveness detector ────────────────────────────────────────
//                try
//                {
//                    _livenessDetector = new LivenessDetector(modelDir);
//                }
//                catch (Exception ex)
//                {
//                    string folderContents;
//                    try
//                    {
//                        var files = Directory.GetFiles(modelDir).Select(Path.GetFileName).ToArray();
//                        folderContents = files.Length == 0
//                            ? "(folder is empty)"
//                            : string.Join("\n  • ", files);
//                    }
//                    catch { folderContents = "(could not read folder)"; }

//                    MessageBox.Show(
//                        "⚠️ Could not load dlib landmark model.\n\n" +
//                        "── Error ──────────────────────────────\n" +
//                        ex.Message + "\n\n" +
//                        "── Files in Release folder ────────────\n  • " + folderContents + "\n\n" +
//                        "── What to do ─────────────────────────\n" +
//                        "1. Download: http://dlib.net/files/shape_predictor_68_face_landmarks.dat.bz2\n" +
//                        "2. Extract with 7-Zip → Extract Here\n" +
//                        "3. File must be named: shape_predictor_68_face_landmarks.dat\n" +
//                        "4. Place in: " + modelDir,
//                        "Liveness Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                }
//                // ─────────────────────────────────────────────────────────────

//                SetCurrentTime();
//                InitializeRealtimeClock();

//                lastFaceTime = DateTime.Now;
//                sleepStartTime = DateTime.Now;

//                InitializeCameraPreview();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error initializing: " + ex.Message);
//            }
//        }

//        // ======================================================================
//        // CAMERA INITIALISATION
//        // ======================================================================
//        public void InitializeCameraPreview()
//        {
//            if (previewBox == null)
//            {
//                previewBox = new PictureBox
//                {
//                    Dock = DockStyle.Fill,
//                    BackColor = Color.Black,
//                    SizeMode = PictureBoxSizeMode.StretchImage
//                };
//                Campanel.Controls.Add(previewBox);
//                Campanel.Controls.SetChildIndex(previewBox, 0);
//            }

//            int cameraIndex = GetCameraIndexByName("eMeet");
//            if (cameraIndex == -1)
//            {
//                MessageBox.Show("eMeet webcam not found. Please connect it first.");
//                return;
//            }

//            StartCamera(cameraIndex);
//        }

//        private int GetCameraIndexByName(string keyword)
//        {
//            var videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
//            for (int i = 0; i < videoDevices.Count; i++)
//                if (videoDevices[i].Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
//                    return i;
//            return -1;
//        }

//        private void StartCamera(int selectedCameraIndex)
//        {
//            try
//            {
//                StopCamera();

//                capture = new VideoCapture(selectedCameraIndex);
//                if (!capture.IsOpened())
//                {
//                    MessageBox.Show("Unable to open camera. Make sure your eMeet webcam is connected!");
//                    return;
//                }

//                // Ask the camera for 30 FPS at 640×480.
//                // The driver may give less — we accept whatever it provides
//                // and pace ourselves with TARGET_FPS below.
//                capture.Set(VideoCaptureProperties.FrameWidth, 640);
//                capture.Set(VideoCaptureProperties.FrameHeight, 480);
//                capture.Set(VideoCaptureProperties.Fps, 30);

//                // Read back what the camera actually agreed to
//                double actualFps = capture.Get(VideoCaptureProperties.Fps);
//                Console.WriteLine($"[Camera] Agreed FPS: {actualFps}");

//                smoothedFace = new Rect();
//                hasFace = false;
//                isDimMode = false;
//                isSleepMode = false;
//                lastFaceTime = DateTime.Now;
//                wakeBrightness = 1.0;
//                wakeFaceCounter = 0;
//                _detectionPending = false;

//                isCameraRunning = true;
//                cameraCts = new CancellationTokenSource();
//                var token = cameraCts.Token;
//                cameraTask = Task.Run(() => CameraLoop(token), token);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error starting camera: " + ex.Message);
//            }
//        }

//        // ======================================================================
//        // CAMERA LOOP  — high-FPS, non-blocking
//        // ======================================================================
//        private void CameraLoop(CancellationToken token)
//        {
//            // Pre-allocate all Mats once — reuse every frame to avoid GC pressure
//            var frame = new Mat();
//            var resizedFrame = new Mat();
//            var displayFrame = new Mat();

//            int frameCounter = 0;

//            // Frame-rate limiter: track when the NEXT frame should be sent to
//            // the UI so we sleep only the exact remainder, not a fixed 140 ms.
//            var nextFrameAt = DateTime.UtcNow;

//            try
//            {
//                while (!token.IsCancellationRequested && isCameraRunning)
//                {
//                    // ── 1. Read frame from camera ─────────────────────────────
//                    bool success;
//                    lock (captureLock)
//                    {
//                        if (capture == null || !capture.IsOpened())
//                        { Thread.Sleep(50); continue; }
//                        success = capture.Read(frame);
//                    }

//                    if (!success || frame.Empty()) { Thread.Sleep(5); continue; }

//                    // ── 2. Mirror + resize ────────────────────────────────────
//                    Cv2.Flip(frame, frame, FlipMode.Y);
//                    Cv2.Resize(frame, resizedFrame, new OcvSize(680, 389));

//                    // Push every frame into the shared buffer so liveness
//                    // detection can read without touching the VideoCapture lock.
//                    _frameBuffer.Push(resizedFrame);

//                    frameCounter++;

//                    // ── 3. Kick off async face detection every N frames ───────
//                    // Detection runs on the thread pool — the camera loop
//                    // continues immediately without waiting for the DNN result.
//                    if (frameCounter % FACE_DETECT_EVERY_N == 0 && !_detectionPending)
//                    {
//                        _detectionPending = true;
//                        var frameForDetect = resizedFrame.Clone(); // clone for the async task

//                        Task.Run(() =>
//                        {
//                            try
//                            {
//                                Rect[] faces = DetectFacesSafely(frameForDetect);
//                                lock (_detectionLock)
//                                    _lastDetectedFaces = faces;
//                            }
//                            catch (Exception ex)
//                            {
//                                Console.WriteLine("[Detection] " + ex.Message);
//                            }
//                            finally
//                            {
//                                frameForDetect.Dispose();
//                                _detectionPending = false;
//                            }
//                        });
//                    }

//                    // ── 4. Apply latest detection results ─────────────────────
//                    Rect[] latestFaces;
//                    lock (_detectionLock) latestFaces = _lastDetectedFaces;

//                    UpdateIdleState(latestFaces.Length > 0);

//                    if (latestFaces.Length > 0)
//                    {
//                        var lf = latestFaces.OrderByDescending(f => f.Width * f.Height).First();
//                        smoothedFace = hasFace
//                            ? new Rect(
//                                (lf.X + smoothedFace.X * 2) / 3,
//                                (lf.Y + smoothedFace.Y * 2) / 3,
//                                (lf.Width + smoothedFace.Width * 2) / 3,
//                                (lf.Height + smoothedFace.Height * 2) / 3)
//                            : lf;
//                        hasFace = true;
//                    }
//                    else
//                    {
//                        hasFace = false;
//                    }

//                    // ── 5. Build display frame ────────────────────────────────
//                    resizedFrame.CopyTo(displayFrame);

//                    if (isSleepMode && !hasFace)
//                    {
//                        displayFrame *= 0.3;
//                        PutCenteredText(displayFrame, "SLEEP MODE");
//                    }
//                    else if (isDimMode && !hasFace)
//                    {
//                        displayFrame *= 0.7;
//                    }
//                    else if (_faceGuide != null)
//                    {
//                        try
//                        {
//                            _faceGuide.DrawGuide(displayFrame,
//                                hasFace ? smoothedFace : (Rect?)null,
//                                showInstructions: true);
//                        }
//                        catch (Exception ex) { Console.WriteLine("FaceGuide: " + ex.Message); }
//                    }

//                    // ── 6. Push to UI using BeginInvoke (non-blocking) ────────
//                    // BeginInvoke returns immediately — the camera thread never
//                    // stalls waiting for the UI thread to finish painting.
//                    DisplayFrameNonBlocking(displayFrame);

//                    // ── 7. Precise frame-rate limiter ─────────────────────────
//                    // Sleep only the remaining time until the next frame slot.
//                    // If processing took longer than TARGET_FRAME_MS we skip the
//                    // sleep entirely and go straight to the next frame.
//                    nextFrameAt = nextFrameAt.AddMilliseconds(TARGET_FRAME_MS);
//                    var sleepFor = nextFrameAt - DateTime.UtcNow;
//                    if (sleepFor.TotalMilliseconds > 1)
//                        Thread.Sleep((int)sleepFor.TotalMilliseconds);
//                    else
//                        nextFrameAt = DateTime.UtcNow; // reset if we fell behind
//                }
//            }
//            catch (Exception ex) { Console.WriteLine("CameraLoop error: " + ex.Message); }
//            finally
//            {
//                frame?.Dispose();
//                resizedFrame?.Dispose();
//                displayFrame?.Dispose();
//            }
//        }

//        // ── Idle/dim/sleep state machine (extracted so CameraLoop stays clean) ─
//        private void UpdateIdleState(bool facePresent)
//        {
//            if (facePresent)
//            {
//                lastFaceTime = DateTime.Now;
//                isSleepMode = false;
//                isDimMode = false;
//                return;
//            }

//            TimeSpan idle = DateTime.Now - lastFaceTime;

//            if (!isSleepMode && idle.TotalSeconds > sleepThresholdSeconds)
//            { isSleepMode = true; isDimMode = false; sleepStartTime = DateTime.Now; }
//            else if (!isDimMode && idle.TotalSeconds > dimThresholdSeconds)
//            { isDimMode = true; }
//            else if (isDimMode && idle.TotalSeconds <= dimThresholdSeconds)
//            { isDimMode = false; }
//        }

//        // ── Non-blocking display: convert + BeginInvoke ───────────────────────
//        // The Bitmap is created on the camera thread then handed to the UI thread
//        // via BeginInvoke. The camera thread does NOT wait for the UI to finish.
//        private void DisplayFrameNonBlocking(Mat frame)
//        {
//            if (previewBox == null || previewBox.IsDisposed || frame == null || frame.Empty())
//                return;

//            try
//            {
//                // Convert while still on the camera thread (no UI involvement)
//                Bitmap newBmp = BitmapConverter.ToBitmap(frame);

//                // BeginInvoke: fire-and-forget to the UI thread
//                if (previewBox.IsHandleCreated && !previewBox.IsDisposed)
//                {
//                    previewBox.BeginInvoke((Action)(() =>
//                    {
//                        if (previewBox.IsDisposed) { newBmp.Dispose(); return; }
//                        try
//                        {
//                            var old = previewBox.Image;
//                            previewBox.Image = newBmp;
//                            old?.Dispose();
//                        }
//                        catch { newBmp?.Dispose(); }
//                    }));
//                }
//                else
//                {
//                    newBmp.Dispose();
//                }
//            }
//            catch (Exception ex) { Console.WriteLine("Display error: " + ex.Message); }
//        }

//        // ======================================================================
//        // FACE DETECTION
//        // ======================================================================
//        private Rect[] DetectFacesSafely(Mat frame)
//        {
//            try
//            {
//                using (Mat blob = CvDnn.BlobFromImage(frame, 1.0,
//                    new OcvSize(300, 300), new Scalar(104, 177, 123), false, false))
//                {
//                    lock (faceNet)
//                    {
//                        faceNet.SetInput(blob);
//                        using (Mat det = faceNet.Forward())
//                        {
//                            var faces = new List<Rect>();
//                            for (int i = 0; i < det.Size(2); i++)
//                            {
//                                float conf = det.At<float>(0, 0, i, 2);
//                                if (conf > 0.5f)
//                                {
//                                    int x1 = (int)(det.At<float>(0, 0, i, 3) * frame.Width);
//                                    int y1 = (int)(det.At<float>(0, 0, i, 4) * frame.Height);
//                                    int x2 = (int)(det.At<float>(0, 0, i, 5) * frame.Width);
//                                    int y2 = (int)(det.At<float>(0, 0, i, 6) * frame.Height);
//                                    faces.Add(new Rect(x1, y1, x2 - x1, y2 - y1));
//                                }
//                            }
//                            return faces.ToArray();
//                        }
//                    }
//                }
//            }
//            catch { return Array.Empty<Rect>(); }
//        }

//        private void PutCenteredText(Mat mat, string text)
//        {
//            Cv2.PutText(mat, text,
//                new OpenCvSharp.Point(mat.Width / 4, mat.Height / 2),
//                HersheyFonts.HersheySimplex, 1.2, Scalar.Red, 3);
//        }

//        // ======================================================================
//        // DISPOSE / STOP
//        // ======================================================================
//        private void Facerecognitionkioskmode_Disposed(object sender, EventArgs e)
//        {
//            StopCamera();
//            faceNet?.Dispose();
//            _livenessDetector?.Dispose();
//            _frameBuffer?.Dispose();
//        }

//        private void StopCamera()
//        {
//            try
//            {
//                isCameraRunning = false;
//                cameraCts?.Cancel();

//                if (cameraTask != null && !cameraTask.IsCompleted)
//                    cameraTask.Wait(1500);

//                lock (captureLock)
//                {
//                    if (capture != null)
//                    {
//                        try { if (capture.IsOpened()) capture.Release(); capture.Dispose(); }
//                        catch (Exception ex) { Console.WriteLine("Camera release: " + ex.Message); }
//                        finally { capture = null; }
//                    }
//                }

//                lock (previewLock) { previewBitmap?.Dispose(); previewBitmap = null; }

//                if (previewBox != null && !previewBox.IsDisposed)
//                {
//                    void ClearPreview()
//                    {
//                        var old = previewBox.Image;
//                        previewBox.Image = null;
//                        old?.Dispose();
//                    }
//                    if (previewBox.InvokeRequired)
//                        try { previewBox.Invoke((Action)ClearPreview); } catch { }
//                    else
//                        ClearPreview();
//                }

//                cameraCts?.Dispose();
//                cameraCts = null;
//                cameraTask = null;
//            }
//            catch (Exception ex) { Console.WriteLine("StopCamera: " + ex.Message); }
//        }

//        private void InitializeRealtimeClock()
//        {
//            var timer = new System.Windows.Forms.Timer { Interval = 1000 };
//            timer.Tick += (s, e) => DisplaySystemTime();
//            timer.Start();
//        }

//        protected override void OnFormClosing(FormClosingEventArgs e)
//        {
//            StopCamera();
//            base.OnFormClosing(e);
//        }

//        private void Campanel_Paint(object sender, PaintEventArgs e) { }
//        private void Currenttimelabel_Click(object sender, EventArgs e) { }

//        // ======================================================================
//        // ADMIN ACCESS
//        // ======================================================================
//        private void AdminAccess_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
//        {
//            using (AdminLoginForm loginForm = new AdminLoginForm())
//            {
//                DialogResult result = loginForm.ShowDialog();
//                if (result == DialogResult.OK && AdminLoginForm.IsAuthenticated)
//                {
//                    if (AdminLoginForm.LoggedInRole == "Owner" ||
//                        AdminLoginForm.LoggedInRole == "SuperAdmin" ||
//                        AdminLoginForm.LoggedInRole == "Admin")
//                    {
//                        try
//                        {
//                            Siticone_hrms.Helpers.AuditLogger.LogEvent(
//                            "Admin Access",
//                            $"{AdminLoginForm.LoggedInRole} accessed HRMS from kiosk",
//                            AdminLoginForm.LoggedInEmail, true);
//                        }
//                        catch { }
//                        new JeffnJessHRMgmtSystem().Show();
//                    }
//                    else
//                    {
//                        MessageBox.Show(
//                            $"Access denied.\n\nYour role: {AdminLoginForm.LoggedInRole}\n" +
//                            "Required: Owner, SuperAdmin, or Admin",
//                            "Unauthorized Access", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                        try
//                        {
//                            Siticone_hrms.Helpers.AuditLogger.LogEvent(
//                            "Access Denied",
//                            $"Role '{AdminLoginForm.LoggedInRole}' attempted admin access",
//                            AdminLoginForm.LoggedInEmail, false);
//                        }
//                        catch { }
//                    }
//                }
//                else if (result != DialogResult.Cancel)
//                    MessageBox.Show("Authentication failed or was cancelled.",
//                        "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Information);
//            }
//        }

//        // ======================================================================
//        // EMBEDDING GENERATION
//        // ======================================================================
//        private float[] GenerateEmbedding(Mat faceImage)
//        {
//            try
//            {
//                Cv2.Resize(faceImage, faceImage, new OpenCvSharp.Size(112, 112));
//                var blob = new float[1 * 3 * 112 * 112];
//                int index = 0;
//                for (int y = 0; y < 112; y++)
//                    for (int x = 0; x < 112; x++)
//                    {
//                        var color = faceImage.At<Vec3b>(y, x);
//                        blob[index++] = color[2] / 255.0f;
//                        blob[index++] = color[1] / 255.0f;
//                        blob[index++] = color[0] / 255.0f;
//                    }
//                var inputTensor = new DenseTensor<float>(blob, new[] { 1, 3, 112, 112 });
//                string modelPath =
//                    @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release\w600k_mbf.onnx";
//                using (var session = new InferenceSession(modelPath))
//                {
//                    var inputs = new List<NamedOnnxValue>
//                        { NamedOnnxValue.CreateFromTensor("input.1", inputTensor) };
//                    using (var results = session.Run(inputs))
//                        return results.First().AsEnumerable<float>().ToArray();
//                }
//            }
//            catch (Exception ex) { MessageBox.Show("Embedding failed: " + ex.Message); return null; }
//        }

//        private float CosineSimilarity(float[] v1, float[] v2)
//        {
//            float dot = 0f, mag1 = 0f, mag2 = 0f;
//            int len = Math.Min(v1.Length, v2.Length);
//            for (int i = 0; i < len; i++)
//            { dot += v1[i] * v2[i]; mag1 += v1[i] * v1[i]; mag2 += v2[i] * v2[i]; }
//            double denom = Math.Sqrt(mag1) * Math.Sqrt(mag2);
//            return denom <= 1e-12 ? 0f : (float)(dot / denom);
//        }

//        private List<EmployeeFaceData> LoadAllEmployeeEmbeddings()
//        {
//            var list = new List<EmployeeFaceData>();
//            try
//            {
//                using (var conn = new SqlConnection(ConnString))
//                {
//                    conn.Open();
//                    const string query =
//                        "SELECT EmployeeID,FullName,FaceEmbedding FROM Employees WHERE FaceEmbedding IS NOT NULL";
//                    using (var cmd = new SqlCommand(query, conn))
//                    using (var reader = cmd.ExecuteReader())
//                    {
//                        while (reader.Read())
//                        {
//                            byte[] bytes = (byte[])reader["FaceEmbedding"];
//                            float[] emb = new float[bytes.Length / 4];
//                            Buffer.BlockCopy(bytes, 0, emb, 0, bytes.Length);
//                            list.Add(new EmployeeFaceData
//                            {
//                                EmployeeID = reader.GetInt32(0),
//                                Name = reader.GetString(1),
//                                Embedding = emb
//                            });
//                        }
//                    }
//                }
//            }
//            catch (Exception ex) { MessageBox.Show("Database error: " + ex.Message); }
//            return list;
//        }

//        // ======================================================================
//        // DUPLICATE-SCAN THROTTLE
//        // ======================================================================
//        private static readonly Dictionary<int, DateTime> LastScan = new Dictionary<int, DateTime>();

//        // ======================================================================
//        // RECORD ATTENDANCE
//        // ======================================================================
//        private bool RecordAttendance(int employeeID, string action,
//            out string failReason, out string employeeName, out string displayMessage)
//        {
//            failReason = employeeName = displayMessage = string.Empty;

//            DateTime now = DateTime.Now;
//            DateTime today = now.Date;
//            TimeSpan currentTime = now.TimeOfDay;

//            if (LastScan.TryGetValue(employeeID, out DateTime last) &&
//                (now - last).TotalSeconds < 30)
//            { failReason = "Duplicate scan. Please wait before scanning again."; return false; }
//            LastScan[employeeID] = now;

//            bool attendanceRecorded = false;

//            using (var conn = new SqlConnection(ConnString))
//            {
//                conn.Open();

//                using (var cmd = new SqlCommand("SELECT FullName FROM Employees WHERE EmployeeID=@id", conn))
//                {
//                    cmd.Parameters.AddWithValue("@id", employeeID);
//                    var r = cmd.ExecuteScalar();
//                    if (r != null) employeeName = r.ToString();
//                }

//                DateTime? timeIn = null, timeOut = null;
//                bool recordExists = false;

//                using (var c = new SqlCommand(
//                    "SELECT TimeIn,TimeOut FROM Attendance WHERE EmployeeID=@id AND AttendanceDate=@d", conn))
//                {
//                    c.Parameters.AddWithValue("@id", employeeID);
//                    c.Parameters.AddWithValue("@d", today);
//                    using (var r = c.ExecuteReader())
//                    {
//                        if (r.Read())
//                        {
//                            recordExists = true;
//                            if (!r.IsDBNull(0)) timeIn = r.GetDateTime(0);
//                            if (!r.IsDBNull(1)) timeOut = r.GetDateTime(1);
//                        }
//                    }
//                }

//                if (action == "Time In")
//                {
//                    if (timeIn != null)
//                    { failReason = "Already timed in."; displayMessage = $"Already timed in at {timeIn.Value:hh:mm tt}"; return false; }

//                    if (currentTime < EarliestTimeIn)
//                    { failReason = $"Time In not allowed before {EarliestTimeIn:hh\\:mm} AM"; return false; }

//                    if (currentTime > LateEnd)
//                    {
//                        if (currentTime <= AdminReviewEnd)
//                        { failReason = "Latest Time In is 9:00 AM. Consult The Owner First."; displayMessage = "⚠️ Admin Approval Required"; }
//                        else
//                        { failReason = "Time In window closed. Only Time Out allowed after 10:00 AM."; }
//                        return false;
//                    }

//                    bool isLate = currentTime > OnTimeEnd;
//                    int lateMinutes = isLate ? (int)(currentTime - ShiftStart).TotalMinutes : 0;
//                    string status = isLate ? "Late" : "Present";
//                    string remarks = isLate ? $"Late by {lateMinutes} min/s" : "On time";

//                    string sql = recordExists
//                        ? "UPDATE Attendance SET TimeIn=@t,Status=@s,Remarks=@r,IsLate=@il,LateMinutes=@lm WHERE EmployeeID=@id AND AttendanceDate=@d"
//                        : "INSERT INTO Attendance(EmployeeID,AttendanceDate,TimeIn,Status,Remarks,IsLate,LateMinutes) VALUES(@id,@d,@t,@s,@r,@il,@lm)";

//                    using (var cmd = new SqlCommand(sql, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@t", now);
//                        cmd.Parameters.AddWithValue("@s", status);
//                        cmd.Parameters.AddWithValue("@r", remarks);
//                        cmd.Parameters.AddWithValue("@il", isLate);
//                        cmd.Parameters.AddWithValue("@lm", lateMinutes);
//                        cmd.Parameters.AddWithValue("@id", employeeID);
//                        cmd.Parameters.AddWithValue("@d", today);
//                        cmd.ExecuteNonQuery();
//                    }
//                    displayMessage = $"Time In: {now:hh:mm:ss tt}";
//                    attendanceRecorded = true;
//                }
//                else if (action == "Time Out")
//                {
//                    if (timeOut != null)
//                    { failReason = "Already timed out."; displayMessage = $"Already timed out at {timeOut.Value:hh:mm tt}"; return false; }

//                    if (currentTime < TimeOutStart || currentTime > TimeOutEnd)
//                    { failReason = $"Time Out only allowed between {TimeOutStart:hh\\:mm} AM and {TimeOutEnd:hh\\:mm} PM"; return false; }

//                    if (timeIn == null)
//                    {
//                        string sql = recordExists
//                            ? "UPDATE Attendance SET TimeOut=@t,Status=@s,Remarks=@r,MissingTimeLogs=@mtl WHERE EmployeeID=@id AND AttendanceDate=@d"
//                            : "INSERT INTO Attendance(EmployeeID,AttendanceDate,TimeOut,Status,Remarks,MissingTimeLogs) VALUES(@id,@d,@t,@s,@r,@mtl)";
//                        using (var cmd = new SqlCommand(sql, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@t", now);
//                            cmd.Parameters.AddWithValue("@s", "Admin Verification Required");
//                            cmd.Parameters.AddWithValue("@r", "Missing Time In – For Verification");
//                            cmd.Parameters.AddWithValue("@mtl", 1);
//                            cmd.Parameters.AddWithValue("@id", employeeID);
//                            cmd.Parameters.AddWithValue("@d", today);
//                            cmd.ExecuteNonQuery();
//                        }
//                        displayMessage = $"Time Out: {now:hh:mm:ss tt}\n⚠️ Admin Verification Required";
//                        failReason = "Time-out recorded, requires admin verification.";
//                        return true;
//                    }
//                    else
//                    {
//                        var (statusFinal, remarksFinal, totalHours, isLate, lateMinutes,
//                             isUndertime, undertimeHours, missingLogs) =
//                            ComputeAttendanceStatus(timeIn, now, ShiftStart, ShiftEnd, LunchStart, LunchEnd);

//                        using (var cmd = new SqlCommand(
//                            @"UPDATE Attendance SET TimeOut=@o,Status=@s,TotalHoursWorked=@h,Remarks=@r,
//                              IsLate=@il,LateMinutes=@lm,IsUndertime=@iu,UndertimeHours=@uh,MissingTimeLogs=@mtl
//                              WHERE EmployeeID=@id AND AttendanceDate=@d", conn))
//                        {
//                            cmd.Parameters.AddWithValue("@o", now);
//                            cmd.Parameters.AddWithValue("@s", statusFinal);
//                            cmd.Parameters.AddWithValue("@h", totalHours);
//                            cmd.Parameters.AddWithValue("@r", remarksFinal);
//                            cmd.Parameters.AddWithValue("@il", isLate);
//                            cmd.Parameters.AddWithValue("@lm", lateMinutes);
//                            cmd.Parameters.AddWithValue("@iu", isUndertime);
//                            cmd.Parameters.AddWithValue("@uh", undertimeHours);
//                            cmd.Parameters.AddWithValue("@mtl", missingLogs);
//                            cmd.Parameters.AddWithValue("@id", employeeID);
//                            cmd.Parameters.AddWithValue("@d", today);
//                            cmd.ExecuteNonQuery();
//                        }
//                        displayMessage = $"Time Out: {now:hh:mm:ss tt}";
//                        attendanceRecorded = true;
//                    }
//                }
//            }
//            return attendanceRecorded;
//        }

//        // ======================================================================
//        // COMPUTE ATTENDANCE STATUS
//        // ======================================================================
//        private (string status, string remarks, double totalHoursWorked,
//                 bool isLate, int lateMinutes,
//                 bool isUndertime, decimal undertimeHours, int missingTimeLogs)
//            ComputeAttendanceStatus(
//                DateTime? timeIn, DateTime? timeOut,
//                TimeSpan shiftStart, TimeSpan shiftEnd,
//                TimeSpan lunchStart, TimeSpan lunchEnd)
//        {
//            if (!timeIn.HasValue && !timeOut.HasValue)
//                return ("Absent", "No Time In/Out recorded", 0, false, 0, false, 0, 2);
//            if (!timeIn.HasValue)
//                return ("Admin Verification Required", "Missing Time In – For Verification", 0, false, 0, false, 0, 1);
//            if (!timeOut.HasValue)
//                return ("Admin Verification Required", "Missing Time Out – For Verification", 0, false, 0, false, 0, 1);

//            bool isLate = timeIn.Value.TimeOfDay > shiftStart;
//            int lateMinutes = isLate ? (int)(timeIn.Value.TimeOfDay - shiftStart).TotalMinutes : 0;
//            bool isUndertime = timeOut.Value.TimeOfDay < shiftEnd;
//            decimal undertimeHours = isUndertime ? (decimal)(shiftEnd - timeOut.Value.TimeOfDay).TotalHours : 0;

//            DateTime adjIn = timeIn.Value < timeIn.Value.Date + shiftStart ? timeIn.Value.Date + shiftStart : timeIn.Value;
//            DateTime adjOut = timeOut.Value > timeOut.Value.Date + shiftEnd ? timeOut.Value.Date + shiftEnd : timeOut.Value;

//            double hours = (adjOut - adjIn).TotalHours;
//            if (adjIn.TimeOfDay < lunchStart && adjOut.TimeOfDay > lunchEnd) hours -= 1;
//            hours = Math.Max(0, hours);

//            bool isHalfDay = hours < 4;

//            if (!isLate && !isUndertime && hours >= 7)
//                return ("Present", "On time / Full Day – Completed 8 hours", hours, false, 0, false, 0, 0);
//            if (isLate && !isUndertime && hours >= 7)
//            {
//                int h = lateMinutes / 60, m = lateMinutes % 60;
//                string t = h > 0 ? $"Late by {h} hr/s and {m} min/s" : $"Late by {m} min/s";
//                return ("Late", t, hours, true, lateMinutes, false, 0, 0);
//            }
//            if (!isLate && isUndertime && hours >= 4)
//            {
//                var by = shiftEnd - timeOut.Value.TimeOfDay;
//                return ("Present / Undertime", $"Undertime by {by.Hours} hr/s and {by.Minutes} min/s",
//                        hours, false, 0, true, undertimeHours, 0);
//            }
//            if (isLate && isUndertime && hours >= 4)
//            {
//                var lb = timeIn.Value.TimeOfDay - shiftStart;
//                var ub = shiftEnd - timeOut.Value.TimeOfDay;
//                return ("Late / Undertime",
//                        $"Late by {lb.Minutes} min/s, Undertime by {ub.Hours} hr/s and {ub.Minutes} min/s",
//                        hours, true, lateMinutes, true, undertimeHours, 0);
//            }
//            if (isHalfDay && !isLate)
//                return ("Half-Day – Admin Adjustment Required", $"Half-Day – Worked {Math.Round(hours, 2)} hrs",
//                        hours, false, 0, true, undertimeHours, 0);
//            if (isHalfDay && isLate)
//            {
//                int h = lateMinutes / 60, m = lateMinutes % 60;
//                string t = h > 0 ? $"Late by {h} hr/s and {m} min/s" : $"Late by {m} min/s";
//                return ("Half-Day – Admin Adjustment Required",
//                        $"{t}, Half-Day – Worked {Math.Round(hours, 2)} hrs",
//                        hours, true, lateMinutes, true, undertimeHours, 0);
//            }
//            return ("Present", "Attendance recorded", hours, isLate, lateMinutes, isUndertime, undertimeHours, 0);
//        }

//        // ======================================================================
//        // UI LABEL HELPERS
//        // ======================================================================
//        private void UpdateLabelsForEmployee(int employeeID, string employeeName,
//            string action, bool success, string displayMessage)
//        {
//            if (EmpIdLbl.InvokeRequired)
//            {
//                EmpIdLbl.BeginInvoke((Action)(() =>
//                    UpdateLabelsForEmployee(employeeID, employeeName, action, success, displayMessage)));
//                return;
//            }

//            labelResetTimer?.Stop();
//            labelResetTimer?.Dispose();

//            EmpIdLbl.Text = $"EMPLOYEE ID: {employeeID}";
//            EmpIdLbl.ForeColor = success ? Color.Green : Color.Red;

//            if (success)
//            {
//                EmployeeName.Text = action == "Time In" ? $"Welcome, {employeeName}" : $"Goodbye, {employeeName}";
//                EmployeeName.ForeColor = Color.Green;
//            }
//            else
//            {
//                EmployeeName.Text = employeeName;
//                EmployeeName.ForeColor = Color.Red;
//            }

//            AttendanceStatusLbl.Text = displayMessage;
//            AttendanceStatusLbl.ForeColor = success ? Color.Green : Color.Red;

//            labelResetTimer = new System.Windows.Forms.Timer { Interval = 6000 };
//            labelResetTimer.Tick += (s, e) =>
//            {
//                ResetLabelsToDefault();
//                labelResetTimer.Stop();
//                labelResetTimer.Dispose();
//                labelResetTimer = null;
//            };
//            labelResetTimer.Start();
//        }

//        private void ResetLabelsToDefault()
//        {
//            if (EmpIdLbl.InvokeRequired) { EmpIdLbl.BeginInvoke((Action)ResetLabelsToDefault); return; }
//            EmpIdLbl.Text = "EMPLOYEE ID:";
//            EmpIdLbl.ForeColor = Color.White;
//            EmployeeName.Text = "Ready to Scan";
//            EmployeeName.ForeColor = Color.White;
//            AttendanceStatusLbl.Text = "Please position your face";
//            AttendanceStatusLbl.ForeColor = Color.White;
//        }

//        // ======================================================================
//        // CAPTURE FACE BUTTON
//        // ======================================================================
//        private async void CapturefaceBtn_Click(object sender, EventArgs e)
//        {
//            if (isCaptureInProgress) return;
//            isCaptureInProgress = true;
//            CapturefaceBtn.Enabled = false;

//            try
//            {
//                if (capture == null || !capture.IsOpened())
//                {
//                    MessageBox.Show("Camera not initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    return;
//                }

//                Mat frame = new Mat();
//                Mat resizedFrame = new Mat();

//                try
//                {
//                    lock (captureLock)
//                    {
//                        if (!capture.Read(frame) || frame.Empty())
//                        {
//                            MessageBox.Show("No camera frame detected.", "Camera Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                            return;
//                        }
//                    }

//                    Cv2.Flip(frame, frame, FlipMode.Y);
//                    Cv2.Resize(frame, resizedFrame, new OcvSize(680, 389));

//                    Rect[] faces = DetectFacesSafely(resizedFrame);
//                    if (faces.Length == 0)
//                    {
//                        MessageBox.Show(
//                            "❌ No face detected!\n\nPlease ensure:\n• Your face is visible\n• You are in the oval guide\n• There is adequate lighting",
//                            "No Face Detected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                        return;
//                    }

//                    var largestFace = faces.OrderByDescending(f => f.Width * f.Height).First();

//                    if (_faceGuide != null && !_faceGuide.IsFaceProperlyAligned(largestFace))
//                    {
//                        var alignment = _faceGuide.CheckFaceAlignment(largestFace);
//                        string alignMsg;
//                        switch (alignment)
//                        {
//                            case FaceGuideOverlay.FaceAlignment.TooClose:
//                                alignMsg = "⚠️ Please move back — you're too close.\n\nStep back until the oval guide turns GREEN."; break;
//                            case FaceGuideOverlay.FaceAlignment.TooFar:
//                                alignMsg = "⚠️ Please move closer to the camera.\n\nStep forward until the oval guide turns GREEN."; break;
//                            case FaceGuideOverlay.FaceAlignment.OffCenter:
//                                alignMsg = "⚠️ Please centre your face in the oval guide.\n\nAdjust your position until centred."; break;
//                            default:
//                                alignMsg = "⚠️ Please align your face properly.\n\nWait until the oval guide turns GREEN before scanning."; break;
//                        }
//                        MessageBox.Show(alignMsg, "Face Not Aligned", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                        return;
//                    }

//                    int faceArea = largestFace.Width * largestFace.Height;
//                    double faceAreaRatio = (double)faceArea / (680 * 389);
//                    if (faceAreaRatio < MIN_FACE_AREA_RATIO)
//                    {
//                        MessageBox.Show("⚠️ Please move closer to the camera.\n\nYour face must be clearly visible.",
//                            "Too Far", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                        return;
//                    }

//                    float scaleX = (float)frame.Width / 680f;
//                    float scaleY = (float)frame.Height / 389f;
//                    Rect originalFaceRect = new Rect(
//                        (int)(largestFace.X * scaleX), (int)(largestFace.Y * scaleY),
//                        (int)(largestFace.Width * scaleX), (int)(largestFace.Height * scaleY));
//                    originalFaceRect = new Rect(
//                        Math.Max(0, originalFaceRect.X), Math.Max(0, originalFaceRect.Y),
//                        Math.Min(originalFaceRect.Width, frame.Width - originalFaceRect.X),
//                        Math.Min(originalFaceRect.Height, frame.Height - originalFaceRect.Y));

//                    using (Mat faceROI = new Mat(frame, originalFaceRect))
//                    {
//                        if (_livenessDetector == null)
//                        {
//                            MessageBox.Show(
//                                "❌ Liveness detection unavailable.\n\nThe landmark model file is missing.\nPlease contact your administrator.",
//                                "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                            return;
//                        }

//                        SetStatusLabel("👁 Please blink naturally…", Color.Yellow);

//                        // Clone resizedFrame BEFORE passing to RunAsync.
//                        // The camera loop reuses its own resizedFrame Mat every frame;
//                        // without this clone, AnalyseLandmarks reads a disposed buffer.
//                        bool livenessOk;
//                        string livenessReason;
//                        using (Mat frameForLiveness = resizedFrame.Clone())
//                        {
//                            (livenessOk, livenessReason) =
//                                await _livenessDetector.RunAsync(_frameBuffer, frameForLiveness, largestFace);
//                        }

//                        if (!livenessOk)
//                        {
//                            LogSpoofingAttempt(null, livenessReason);
//                            MessageBox.Show($"{livenessReason}\n\nThis attempt has been logged.",
//                                "Liveness Check Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                            return;
//                        }

//                        SetStatusLabel("🔍 Recognising face…", Color.Cyan);

//                        float[] liveEmbedding = GenerateEmbedding(faceROI);
//                        if (liveEmbedding == null)
//                        {
//                            MessageBox.Show("❌ Failed to generate face embedding.\n\nPlease try again.",
//                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                            return;
//                        }

//                        var employeeList = LoadAllEmployeeEmbeddings();
//                        if (employeeList.Count == 0)
//                        {
//                            MessageBox.Show("⚠️ No registered employees found in database.",
//                                "Database Empty", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                            return;
//                        }

//                        float bestSimilarity = 0f;
//                        EmployeeFaceData bestMatch = null;
//                        foreach (var emp in employeeList)
//                        {
//                            float sim = CosineSimilarity(liveEmbedding, emp.Embedding);
//                            if (sim > bestSimilarity) { bestSimilarity = sim; bestMatch = emp; }
//                        }

//                        if (bestSimilarity < 0.85f)
//                        {
//                            LogSpoofingAttempt(null, $"Face not recognised. Best similarity: {bestSimilarity * 100:F1}%");
//                            MessageBox.Show(
//                                $"❌ Face not recognised.\n\nBest match: {bestSimilarity * 100:F2}%  (required: 85%)\n\n" +
//                                "Please ensure good lighting and look directly at the camera.\n" +
//                                "If the problem persists, contact your administrator.",
//                                "Unknown Face", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                            return;
//                        }

//                        string employeeName = bestMatch.Name;
//                        int employeeID = bestMatch.EmployeeID;
//                        DateTime now = DateTime.Now;
//                        TimeSpan currentTime = now.TimeOfDay;

//                        using (var conn = new SqlConnection(ConnString))
//                        {
//                            conn.Open();
//                            DateTime? timeIn = null, timeOut = null;

//                            using (var cmd = new SqlCommand(
//                                "SELECT TimeIn,TimeOut FROM Attendance WHERE EmployeeID=@id AND AttendanceDate=@date", conn))
//                            {
//                                cmd.Parameters.AddWithValue("@id", employeeID);
//                                cmd.Parameters.AddWithValue("@date", now.Date);
//                                using (var reader = cmd.ExecuteReader())
//                                {
//                                    if (reader.Read())
//                                    {
//                                        if (!reader.IsDBNull(0)) timeIn = reader.GetDateTime(0);
//                                        if (!reader.IsDBNull(1)) timeOut = reader.GetDateTime(1);
//                                    }
//                                }
//                            }

//                            string actionStr;
//                            if (timeIn == null)
//                            {
//                                if (currentTime >= EarliestTimeIn && currentTime <= LateEnd)
//                                    actionStr = "Time In";
//                                else if (currentTime > LateEnd && currentTime <= AdminReviewEnd)
//                                {
//                                    UpdateLabelsForEmployee(employeeID, employeeName, "Time In", false, "⚠️ Latest Time In is 9:00 AM");
//                                    MessageBox.Show($"⚠️ Latest Time In is 9:00 AM.\n\nCurrent time: {now:hh:mm tt}\nEmployee: {employeeName}\n\nPlease consult the Owner.",
//                                        "Admin Approval Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                                    return;
//                                }
//                                else if (currentTime >= TimeOutStart && currentTime <= TimeOutEnd)
//                                    actionStr = "Time Out";
//                                else
//                                {
//                                    UpdateLabelsForEmployee(employeeID, employeeName, "", false, "❌ Attendance window closed");
//                                    MessageBox.Show($"❌ Attendance window closed.\n\nCurrent time: {now:hh:mm tt}\nEmployee: {employeeName}",
//                                        "Outside Operating Hours", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                                    return;
//                                }
//                            }
//                            else if (timeOut == null)
//                            {
//                                if (currentTime >= TimeOutStart && currentTime <= TimeOutEnd)
//                                    actionStr = "Time Out";
//                                else
//                                {
//                                    UpdateLabelsForEmployee(employeeID, employeeName, "Time Out", false, "❌ Time Out: 10:01 AM – 6:00 PM only");
//                                    MessageBox.Show($"❌ Time Out only allowed between 10:01 AM and 6:00 PM.\n\nCurrent time: {now:hh:mm tt}\nEmployee: {employeeName}",
//                                        "Outside Time Out Window", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                                    return;
//                                }
//                            }
//                            else
//                            {
//                                UpdateLabelsForEmployee(employeeID, employeeName, "", false, "✅ Already completed for today");
//                                MessageBox.Show($"✅ Attendance already completed for today.\n\nTime In:  {timeIn.Value:hh:mm tt}\nTime Out: {timeOut.Value:hh:mm tt}\n\nEmployee: {employeeName}",
//                                    "Already Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                                return;
//                            }

//                            bool success = RecordAttendance(employeeID, actionStr,
//                                out string failReason, out string empName, out string displayMsg);

//                            UpdateLabelsForEmployee(employeeID, employeeName, actionStr, success, displayMsg);

//                            if (success)
//                            {
//                                string successMsg = $"✅ {actionStr} successful!\n\nEmployee:    {employeeName}\nEmployee ID: {employeeID}\n\n{displayMsg}";
//                                if (actionStr == "Time Out" && timeIn == null)
//                                    successMsg += "\n\n⚠️ Note: Admin verification required — missing time-in.";
//                                MessageBox.Show(successMsg, "Attendance Recorded", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                                await Task.Delay(5000);
//                            }
//                            else
//                            {
//                                string title = string.IsNullOrEmpty(displayMsg) ? "Failed" : "Notice";
//                                string icon_msg = string.IsNullOrEmpty(displayMsg)
//                                    ? $"❌ {actionStr} failed.\n\nReason: {failReason}\n\nEmployee: {employeeName}"
//                                    : $"ℹ️ {displayMsg}\n\nReason: {failReason}\n\nEmployee: {employeeName}";
//                                MessageBox.Show(icon_msg, title, MessageBoxButtons.OK,
//                                    string.IsNullOrEmpty(displayMsg) ? MessageBoxIcon.Error : MessageBoxIcon.Information);
//                            }
//                        }
//                    }
//                }
//                finally { frame?.Dispose(); resizedFrame?.Dispose(); }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"An error occurred:\n\n{ex.Message}\n\nPlease try again or contact your administrator.",
//                    "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//            finally
//            {
//                CapturefaceBtn.Enabled = true;
//                isCaptureInProgress = false;
//                SetStatusLabel("Please position your face", Color.White);
//            }
//        }
//    }
//}

using AForge.Video.DirectShow;
using OpenCvSharp;
using OpenCvSharp.Dnn;
using OpenCvSharp.Extensions;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using System.Data.SqlClient;

using OcvSize = OpenCvSharp.Size;

namespace Siticone_hrms
{
    public partial class Facerecognitionkioskmode : Form
    {
        // ======================================================================
        // FIELDS  —  ALL ORIGINAL, UNTOUCHED
        // ======================================================================
        private FaceGuideOverlay _faceGuide;
        private LivenessDetector _livenessDetector;
        private readonly FrameBuffer _frameBuffer = new FrameBuffer();

        public DateTime CurrentTime { get; private set; }
        private System.Windows.Forms.Timer labelResetTimer;

        private VideoCapture capture;
        private PictureBox previewBox;
        private volatile bool isCameraRunning = false;
        private Task cameraTask;
        private CancellationTokenSource cameraCts;
        private Net faceNet;

        private Rect smoothedFace = new Rect();
        private bool hasFace = false;

        private readonly int dimThresholdSeconds = 15;
        private readonly int sleepThresholdSeconds = 30;

        private DateTime lastFaceTime;
        private bool isDimMode = false;
        private bool isSleepMode = false;
        private int detectionInterval;

        private double wakeBrightness = 0.3;
        private int wakeFaceCounter = 0;
        private DateTime sleepStartTime;

        private Dictionary<int, string> LastAttendanceAction = new Dictionary<int, string>();

        // ── Attendance time windows ───────────────────────────────────────────
        private readonly TimeSpan EarliestTimeIn = new TimeSpan(7, 0, 0);
        private readonly TimeSpan OnTimeEnd = new TimeSpan(8, 0, 0);
        private readonly TimeSpan LateEnd = new TimeSpan(9, 0, 0);
        private readonly TimeSpan AdminReviewEnd = new TimeSpan(10, 0, 0);
        private readonly TimeSpan TimeOutStart = new TimeSpan(10, 1, 0);
        private readonly TimeSpan TimeOutEnd = new TimeSpan(18, 0, 0);
        private readonly TimeSpan ShiftStart = new TimeSpan(8, 0, 0);
        private readonly TimeSpan ShiftEnd = new TimeSpan(17, 0, 0);
        private readonly TimeSpan LunchStart = new TimeSpan(12, 0, 0);
        private readonly TimeSpan LunchEnd = new TimeSpan(13, 0, 0);

        private byte[] lastFaceFrameHash = null;
        private DateTime lastFaceFrameTime = DateTime.MinValue;
        private bool timeInCooldownActive = false;

        private readonly object captureLock = new object();
        private bool isCaptureInProgress = false;
        private Bitmap previewBitmap = null;
        private readonly object previewLock = new object();

        private const int TARGET_FPS = 25;
        private const int TARGET_FRAME_MS = 1000 / TARGET_FPS;
        private const int FACE_DETECT_EVERY_N = 8;

        private volatile bool _detectionPending = false;
        private Rect[] _lastDetectedFaces = Array.Empty<Rect>();
        private readonly object _detectionLock = new object();

        private const double MIN_FACE_AREA_RATIO = 0.04;

        private const string ConnString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;" +
            @"AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;" +
            @"Integrated Security=True;Connect Timeout=30";

        private readonly decimal PenaltyPerMinute = 1.00m;
        private readonly decimal MissingLogPenalty = 50.00m;

        // ======================================================================
        // CONSTRUCTOR
        // ======================================================================
        public Facerecognitionkioskmode()
        {
            InitializeComponent();
            this.Disposed += Facerecognitionkioskmode_Disposed;
        }

        // ======================================================================
        // ENUMS / DATA CLASSES  —  ORIGINAL
        // ======================================================================
        public enum AttendanceAction { TimeIn, TimeOut, AdminReview, Block }

        public enum AttendanceState
        {
            None = 0, NoLog = 1, TimedIn = 2, TimedOut = 3,
            Completed = 4, HalfDay = 5, Undertime = 6,
            MissingTimeIn = 7, AdminReview = 8,
            ForVerification = 9, Blocked = 10,
        }

        public class EmployeeFaceData
        {
            public int EmployeeID { get; set; }
            public string Name { get; set; }
            public float[] Embedding { get; set; }
        }

        // ======================================================================
        // ENTERPRISE PAINT HANDLERS
        // New: draws the luminous blue accent line at the bottom of the header.
        // Does NOT change any logic, layout or event.
        // ======================================================================
        private void HeaderPanel_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            var r = HeaderPanel.ClientRectangle;

            // Bottom accent line — blue gradient matching palette
            // AFTER
            using (var lg = new LinearGradientBrush(
                new System.Drawing.Point(0, r.Bottom - 2), new System.Drawing.Point(r.Width, r.Bottom - 2),
                            Color.Transparent, Color.Transparent))
            {
                var cb = new ColorBlend(4);
                cb.Colors = new[]
                {
                    Color.Transparent,
                    Color.FromArgb(160, 36, 134, 214),
                    Color.FromArgb(180, 85, 174, 250),
                    Color.Transparent
                };
                cb.Positions = new[] { 0f, 0.25f, 0.75f, 1f };
                lg.InterpolationColors = cb;
                g.FillRectangle(lg, 0, r.Bottom - 2, r.Width, 2);
            }
        }

        // ======================================================================
        // SPOOFING LOG  —  ORIGINAL
        // ======================================================================
        private void LogSpoofingAttempt(int? employeeID = null,
            string details = "Liveness check failed — possible photo/video attack")
        {
            try
            {
                using (var conn = new SqlConnection(ConnString))
                {
                    conn.Open();
                    const string createTable = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='SecurityLog' AND xtype='U')
                        CREATE TABLE SecurityLog (
                            LogID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                            EventType NVARCHAR(50) NOT NULL, EventTime DATETIME NOT NULL,
                            MachineName NVARCHAR(100) NULL, EmployeeID INT NULL,
                            Details NVARCHAR(500) NULL)";
                    using (var c = new SqlCommand(createTable, conn)) c.ExecuteNonQuery();

                    const string insert = @"INSERT INTO SecurityLog
                        (EventType,EventTime,MachineName,EmployeeID,Details)
                        VALUES(@type,@time,@machine,@empId,@details)";
                    using (var cmd = new SqlCommand(insert, conn))
                    {
                        cmd.Parameters.AddWithValue("@type", "SpoofingAttempt");
                        cmd.Parameters.AddWithValue("@time", DateTime.Now);
                        cmd.Parameters.AddWithValue("@machine", Environment.MachineName);
                        cmd.Parameters.AddWithValue("@empId", (object)employeeID ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@details", details);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine($"[SecurityLog] {ex.Message}"); }
        }

        // ======================================================================
        // UI HELPERS  —  ORIGINAL
        // ======================================================================
        private void SetStatusLabel(string text, Color color)
        {
            if (AttendanceStatusLbl.InvokeRequired)
                AttendanceStatusLbl.BeginInvoke((Action)(() =>
                {
                    AttendanceStatusLbl.Text = text;
                    AttendanceStatusLbl.ForeColor = color;
                }));
            else
            {
                AttendanceStatusLbl.Text = text;
                AttendanceStatusLbl.ForeColor = color;
            }
        }

        // ======================================================================
        // MISC UTILITIES  —  ORIGINAL
        // ======================================================================
        private byte[] ComputeFrameHash(Mat frame)
        {
            using (var resized = new Mat())
            {
                Cv2.Resize(frame, resized, new OcvSize(64, 64));
                return resized.ImEncode(".bmp");
            }
        }

        public void SetCurrentTime() { CurrentTime = DateTime.Now; }
        public void DisplaySystemTime()
        {
            Currenttime.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy | hh:mm:ss tt");
        }

        // ======================================================================
        // FORM LOAD  —  ORIGINAL
        // ======================================================================
        private void Facerecognitionkioskmode_Load(object sender, EventArgs e)
        {
            StopCamera();
            faceNet?.Dispose();

            try
            {
                string modelDir =
                    @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release";

                string modelFile = Path.Combine(modelDir, "res10_300x300_ssd_iter_140000_fp16.caffemodel");
                string configFile = Path.Combine(modelDir, "deploy.prototxt");

                if (!File.Exists(modelFile) || !File.Exists(configFile))
                {
                    MessageBox.Show(
                        $"❌ DNN model or config file not found!\n\nExpected:\n{modelFile}\n{configFile}",
                        "Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                faceNet = CvDnn.ReadNetFromCaffe(configFile, modelFile);
                _faceGuide = new FaceGuideOverlay(680, 389);

                try
                {
                    _livenessDetector = new LivenessDetector(modelDir);
                }
                catch (Exception ex)
                {
                    string folderContents;
                    try
                    {
                        var files = Directory.GetFiles(modelDir).Select(Path.GetFileName).ToArray();
                        folderContents = files.Length == 0
                            ? "(folder is empty)"
                            : string.Join("\n  • ", files);
                    }
                    catch { folderContents = "(could not read folder)"; }

                    MessageBox.Show(
                        "⚠️ Could not load dlib landmark model.\n\n" +
                        "── Error ──────────────────────────────\n" +
                        ex.Message + "\n\n" +
                        "── Files in Release folder ────────────\n  • " + folderContents + "\n\n" +
                        "── What to do ─────────────────────────\n" +
                        "1. Download: http://dlib.net/files/shape_predictor_68_face_landmarks.dat.bz2\n" +
                        "2. Extract with 7-Zip → Extract Here\n" +
                        "3. File must be named: shape_predictor_68_face_landmarks.dat\n" +
                        "4. Place in: " + modelDir,
                        "Liveness Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                SetCurrentTime();
                InitializeRealtimeClock();

                lastFaceTime = DateTime.Now;
                sleepStartTime = DateTime.Now;

                InitializeCameraPreview();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing: " + ex.Message);
            }
        }

        // ======================================================================
        // CAMERA INITIALISATION  —  ORIGINAL
        // ======================================================================
        public void InitializeCameraPreview()
        {
            if (previewBox == null)
            {
                previewBox = new PictureBox
                {
                    Dock = DockStyle.Fill,
                    BackColor = Color.Black,
                    SizeMode = PictureBoxSizeMode.StretchImage
                };
                Campanel.Controls.Add(previewBox);
                Campanel.Controls.SetChildIndex(previewBox, 0);
            }

            int cameraIndex = GetCameraIndexByName("eMeet");
            if (cameraIndex == -1)
            {
                MessageBox.Show("eMeet webcam not found. Please connect it first.");
                return;
            }

            StartCamera(cameraIndex);
        }

        private int GetCameraIndexByName(string keyword)
        {
            var videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            for (int i = 0; i < videoDevices.Count; i++)
                if (videoDevices[i].Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                    return i;
            return -1;
        }

        private void StartCamera(int selectedCameraIndex)
        {
            try
            {
                StopCamera();

                capture = new VideoCapture(selectedCameraIndex);
                if (!capture.IsOpened())
                {
                    MessageBox.Show("Unable to open camera. Make sure your eMeet webcam is connected!");
                    return;
                }

                capture.Set(VideoCaptureProperties.FrameWidth, 640);
                capture.Set(VideoCaptureProperties.FrameHeight, 480);
                capture.Set(VideoCaptureProperties.Fps, 30);

                double actualFps = capture.Get(VideoCaptureProperties.Fps);
                Console.WriteLine($"[Camera] Agreed FPS: {actualFps}");

                smoothedFace = new Rect();
                hasFace = false;
                isDimMode = false;
                isSleepMode = false;
                lastFaceTime = DateTime.Now;
                wakeBrightness = 1.0;
                wakeFaceCounter = 0;
                _detectionPending = false;

                isCameraRunning = true;
                cameraCts = new CancellationTokenSource();
                var token = cameraCts.Token;
                cameraTask = Task.Run(() => CameraLoop(token), token);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error starting camera: " + ex.Message);
            }
        }

        // ======================================================================
        // CAMERA LOOP  —  ORIGINAL
        // ======================================================================
        private void CameraLoop(CancellationToken token)
        {
            var frame = new Mat();
            var resizedFrame = new Mat();
            var displayFrame = new Mat();

            int frameCounter = 0;
            var nextFrameAt = DateTime.UtcNow;

            try
            {
                while (!token.IsCancellationRequested && isCameraRunning)
                {
                    bool success;
                    lock (captureLock)
                    {
                        if (capture == null || !capture.IsOpened())
                        { Thread.Sleep(50); continue; }
                        success = capture.Read(frame);
                    }

                    if (!success || frame.Empty()) { Thread.Sleep(5); continue; }

                    Cv2.Flip(frame, frame, FlipMode.Y);
                    Cv2.Resize(frame, resizedFrame, new OcvSize(680, 389));

                    _frameBuffer.Push(resizedFrame);

                    frameCounter++;

                    if (frameCounter % FACE_DETECT_EVERY_N == 0 && !_detectionPending)
                    {
                        _detectionPending = true;
                        var frameForDetect = resizedFrame.Clone();

                        Task.Run(() =>
                        {
                            try
                            {
                                Rect[] faces = DetectFacesSafely(frameForDetect);
                                lock (_detectionLock)
                                    _lastDetectedFaces = faces;
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("[Detection] " + ex.Message);
                            }
                            finally
                            {
                                frameForDetect.Dispose();
                                _detectionPending = false;
                            }
                        });
                    }

                    Rect[] latestFaces;
                    lock (_detectionLock) latestFaces = _lastDetectedFaces;

                    UpdateIdleState(latestFaces.Length > 0);

                    if (latestFaces.Length > 0)
                    {
                        var lf = latestFaces.OrderByDescending(f => f.Width * f.Height).First();
                        smoothedFace = hasFace
                            ? new Rect(
                                (lf.X + smoothedFace.X * 2) / 3,
                                (lf.Y + smoothedFace.Y * 2) / 3,
                                (lf.Width + smoothedFace.Width * 2) / 3,
                                (lf.Height + smoothedFace.Height * 2) / 3)
                            : lf;
                        hasFace = true;
                    }
                    else
                    {
                        hasFace = false;
                    }

                    resizedFrame.CopyTo(displayFrame);

                    if (isSleepMode && !hasFace)
                    {
                        displayFrame *= 0.3;
                        PutCenteredText(displayFrame, "SLEEP MODE");
                    }
                    else if (isDimMode && !hasFace)
                    {
                        displayFrame *= 0.7;
                    }
                    else if (_faceGuide != null)
                    {
                        try
                        {
                            _faceGuide.DrawGuide(displayFrame,
                                hasFace ? smoothedFace : (Rect?)null,
                                showInstructions: true);
                        }
                        catch (Exception ex) { Console.WriteLine("FaceGuide: " + ex.Message); }
                    }

                    DisplayFrameNonBlocking(displayFrame);

                    nextFrameAt = nextFrameAt.AddMilliseconds(TARGET_FRAME_MS);
                    var sleepFor = nextFrameAt - DateTime.UtcNow;
                    if (sleepFor.TotalMilliseconds > 1)
                        Thread.Sleep((int)sleepFor.TotalMilliseconds);
                    else
                        nextFrameAt = DateTime.UtcNow;
                }
            }
            catch (Exception ex) { Console.WriteLine("CameraLoop error: " + ex.Message); }
            finally
            {
                frame?.Dispose();
                resizedFrame?.Dispose();
                displayFrame?.Dispose();
            }
        }

        private void UpdateIdleState(bool facePresent)
        {
            if (facePresent)
            {
                lastFaceTime = DateTime.Now;
                isSleepMode = false;
                isDimMode = false;
                return;
            }

            TimeSpan idle = DateTime.Now - lastFaceTime;

            if (!isSleepMode && idle.TotalSeconds > sleepThresholdSeconds)
            { isSleepMode = true; isDimMode = false; sleepStartTime = DateTime.Now; }
            else if (!isDimMode && idle.TotalSeconds > dimThresholdSeconds)
            { isDimMode = true; }
            else if (isDimMode && idle.TotalSeconds <= dimThresholdSeconds)
            { isDimMode = false; }
        }

        private void DisplayFrameNonBlocking(Mat frame)
        {
            if (previewBox == null || previewBox.IsDisposed || frame == null || frame.Empty())
                return;

            try
            {
                Bitmap newBmp = BitmapConverter.ToBitmap(frame);

                if (previewBox.IsHandleCreated && !previewBox.IsDisposed)
                {
                    previewBox.BeginInvoke((Action)(() =>
                    {
                        if (previewBox.IsDisposed) { newBmp.Dispose(); return; }
                        try
                        {
                            var old = previewBox.Image;
                            previewBox.Image = newBmp;
                            old?.Dispose();
                        }
                        catch { newBmp?.Dispose(); }
                    }));
                }
                else
                {
                    newBmp.Dispose();
                }
            }
            catch (Exception ex) { Console.WriteLine("Display error: " + ex.Message); }
        }

        // ======================================================================
        // FACE DETECTION  —  ORIGINAL
        // ======================================================================
        private Rect[] DetectFacesSafely(Mat frame)
        {
            try
            {
                using (Mat blob = CvDnn.BlobFromImage(frame, 1.0,
                    new OcvSize(300, 300), new Scalar(104, 177, 123), false, false))
                {
                    lock (faceNet)
                    {
                        faceNet.SetInput(blob);
                        using (Mat det = faceNet.Forward())
                        {
                            var faces = new List<Rect>();
                            for (int i = 0; i < det.Size(2); i++)
                            {
                                float conf = det.At<float>(0, 0, i, 2);
                                if (conf > 0.5f)
                                {
                                    int x1 = (int)(det.At<float>(0, 0, i, 3) * frame.Width);
                                    int y1 = (int)(det.At<float>(0, 0, i, 4) * frame.Height);
                                    int x2 = (int)(det.At<float>(0, 0, i, 5) * frame.Width);
                                    int y2 = (int)(det.At<float>(0, 0, i, 6) * frame.Height);
                                    faces.Add(new Rect(x1, y1, x2 - x1, y2 - y1));
                                }
                            }
                            return faces.ToArray();
                        }
                    }
                }
            }
            catch { return Array.Empty<Rect>(); }
        }

        private void PutCenteredText(Mat mat, string text)
        {
            Cv2.PutText(mat, text,
                new OpenCvSharp.Point(mat.Width / 4, mat.Height / 2),
                HersheyFonts.HersheySimplex, 1.2, Scalar.Red, 3);
        }

        // ======================================================================
        // DISPOSE / STOP  —  ORIGINAL
        // ======================================================================
        private void Facerecognitionkioskmode_Disposed(object sender, EventArgs e)
        {
            StopCamera();
            faceNet?.Dispose();
            _livenessDetector?.Dispose();
            _frameBuffer?.Dispose();
        }

        private void StopCamera()
        {
            try
            {
                isCameraRunning = false;
                cameraCts?.Cancel();

                if (cameraTask != null && !cameraTask.IsCompleted)
                    cameraTask.Wait(1500);

                lock (captureLock)
                {
                    if (capture != null)
                    {
                        try { if (capture.IsOpened()) capture.Release(); capture.Dispose(); }
                        catch (Exception ex) { Console.WriteLine("Camera release: " + ex.Message); }
                        finally { capture = null; }
                    }
                }

                lock (previewLock) { previewBitmap?.Dispose(); previewBitmap = null; }

                if (previewBox != null && !previewBox.IsDisposed)
                {
                    void ClearPreview()
                    {
                        var old = previewBox.Image;
                        previewBox.Image = null;
                        old?.Dispose();
                    }
                    if (previewBox.InvokeRequired)
                        try { previewBox.Invoke((Action)ClearPreview); } catch { }
                    else
                        ClearPreview();
                }

                cameraCts?.Dispose();
                cameraCts = null;
                cameraTask = null;
            }
            catch (Exception ex) { Console.WriteLine("StopCamera: " + ex.Message); }
        }

        private void InitializeRealtimeClock()
        {
            var timer = new System.Windows.Forms.Timer { Interval = 1000 };
            timer.Tick += (s, e) => DisplaySystemTime();
            timer.Start();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            StopCamera();
            base.OnFormClosing(e);
        }

        private void Campanel_Paint(object sender, PaintEventArgs e) { }
        private void Currenttimelabel_Click(object sender, EventArgs e) { }
        private void IpFooterPanel_Paint(object sender, PaintEventArgs e) { }
        // ======================================================================
        // ADMIN ACCESS  —  ORIGINAL
        // ======================================================================
        private void AdminAccess_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (AdminLoginForm loginForm = new AdminLoginForm())
            {
                DialogResult result = loginForm.ShowDialog();
                if (result == DialogResult.OK && AdminLoginForm.IsAuthenticated)
                {
                    if (AdminLoginForm.LoggedInRole == "Owner" ||
                        AdminLoginForm.LoggedInRole == "SuperAdmin" ||
                        AdminLoginForm.LoggedInRole == "Admin")
                    {
                        try
                        {
                            Siticone_hrms.Helpers.AuditLogger.LogEvent(
                            "Admin Access",
                            $"{AdminLoginForm.LoggedInRole} accessed HRMS from kiosk",
                            AdminLoginForm.LoggedInEmail, true);
                        }
                        catch { }
                        new JeffnJessHRMgmtSystem().Show();
                    }
                    else
                    {
                        MessageBox.Show(
                            $"Access denied.\n\nYour role: {AdminLoginForm.LoggedInRole}\n" +
                            "Required: Owner, SuperAdmin, or Admin",
                            "Unauthorized Access", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        try
                        {
                            Siticone_hrms.Helpers.AuditLogger.LogEvent(
                            "Access Denied",
                            $"Role '{AdminLoginForm.LoggedInRole}' attempted admin access",
                            AdminLoginForm.LoggedInEmail, false);
                        }
                        catch { }
                    }
                }
                else if (result != DialogResult.Cancel)
                    MessageBox.Show("Authentication failed or was cancelled.",
                        "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ======================================================================
        // EMBEDDING GENERATION  —  ORIGINAL
        // ======================================================================
        private float[] GenerateEmbedding(Mat faceImage)
        {
            try
            {
                Cv2.Resize(faceImage, faceImage, new OpenCvSharp.Size(112, 112));
                var blob = new float[1 * 3 * 112 * 112];
                int index = 0;
                for (int y = 0; y < 112; y++)
                    for (int x = 0; x < 112; x++)
                    {
                        var color = faceImage.At<Vec3b>(y, x);
                        blob[index++] = color[2] / 255.0f;
                        blob[index++] = color[1] / 255.0f;
                        blob[index++] = color[0] / 255.0f;
                    }
                var inputTensor = new DenseTensor<float>(blob, new[] { 1, 3, 112, 112 });
                string modelPath =
                    @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release\w600k_mbf.onnx";
                using (var session = new InferenceSession(modelPath))
                {
                    var inputs = new List<NamedOnnxValue>
                        { NamedOnnxValue.CreateFromTensor("input.1", inputTensor) };
                    using (var results = session.Run(inputs))
                        return results.First().AsEnumerable<float>().ToArray();
                }
            }
            catch (Exception ex) { MessageBox.Show("Embedding failed: " + ex.Message); return null; }
        }

        private float CosineSimilarity(float[] v1, float[] v2)
        {
            float dot = 0f, mag1 = 0f, mag2 = 0f;
            int len = Math.Min(v1.Length, v2.Length);
            for (int i = 0; i < len; i++)
            { dot += v1[i] * v2[i]; mag1 += v1[i] * v1[i]; mag2 += v2[i] * v2[i]; }
            double denom = Math.Sqrt(mag1) * Math.Sqrt(mag2);
            return denom <= 1e-12 ? 0f : (float)(dot / denom);
        }

        private List<EmployeeFaceData> LoadAllEmployeeEmbeddings()
        {
            var list = new List<EmployeeFaceData>();
            try
            {
                using (var conn = new SqlConnection(ConnString))
                {
                    conn.Open();
                    const string query =
                        "SELECT EmployeeID,FullName,FaceEmbedding FROM Employees WHERE FaceEmbedding IS NOT NULL";
                    using (var cmd = new SqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            byte[] bytes = (byte[])reader["FaceEmbedding"];
                            float[] emb = new float[bytes.Length / 4];
                            Buffer.BlockCopy(bytes, 0, emb, 0, bytes.Length);
                            list.Add(new EmployeeFaceData
                            {
                                EmployeeID = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Embedding = emb
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Database error: " + ex.Message); }
            return list;
        }

        // ======================================================================
        // DUPLICATE-SCAN THROTTLE  —  ORIGINAL
        // ======================================================================
        private static readonly Dictionary<int, DateTime> LastScan = new Dictionary<int, DateTime>();

        // ======================================================================
        // RECORD ATTENDANCE  —  ORIGINAL (zero changes)
        // ======================================================================
        private bool RecordAttendance(int employeeID, string action,
            out string failReason, out string employeeName, out string displayMessage)
        {
            failReason = employeeName = displayMessage = string.Empty;

            DateTime now = DateTime.Now;
            DateTime today = now.Date;
            TimeSpan currentTime = now.TimeOfDay;

            if (LastScan.TryGetValue(employeeID, out DateTime last) &&
                (now - last).TotalSeconds < 30)
            { failReason = "Duplicate scan. Please wait before scanning again."; return false; }
            LastScan[employeeID] = now;

            bool attendanceRecorded = false;

            using (var conn = new SqlConnection(ConnString))
            {
                conn.Open();

                using (var cmd = new SqlCommand("SELECT FullName FROM Employees WHERE EmployeeID=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", employeeID);
                    var r = cmd.ExecuteScalar();
                    if (r != null) employeeName = r.ToString();
                }

                DateTime? timeIn = null, timeOut = null;
                bool recordExists = false;

                using (var c = new SqlCommand(
                    "SELECT TimeIn,TimeOut FROM Attendance WHERE EmployeeID=@id AND AttendanceDate=@d", conn))
                {
                    c.Parameters.AddWithValue("@id", employeeID);
                    c.Parameters.AddWithValue("@d", today);
                    using (var r = c.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            recordExists = true;
                            if (!r.IsDBNull(0)) timeIn = r.GetDateTime(0);
                            if (!r.IsDBNull(1)) timeOut = r.GetDateTime(1);
                        }
                    }
                }

                if (action == "Time In")
                {
                    if (timeIn != null)
                    { failReason = "Already timed in."; displayMessage = $"Already timed in at {timeIn.Value:hh:mm tt}"; return false; }

                    if (currentTime < EarliestTimeIn)
                    { failReason = $"Time In not allowed before {EarliestTimeIn:hh\\:mm} AM"; return false; }

                    if (currentTime > LateEnd)
                    {
                        if (currentTime <= AdminReviewEnd)
                        { failReason = "Latest Time In is 9:00 AM. Consult The Owner First."; displayMessage = "⚠️ Admin Approval Required"; }
                        else
                        { failReason = "Time In window closed. Only Time Out allowed after 10:00 AM."; }
                        return false;
                    }

                    bool isLate = currentTime > OnTimeEnd;
                    int lateMinutes = isLate ? (int)(currentTime - ShiftStart).TotalMinutes : 0;
                    string status = isLate ? "Late" : "Present";
                    string remarks = isLate ? $"Late by {lateMinutes} min/s" : "On time";

                    string sql = recordExists
                        ? "UPDATE Attendance SET TimeIn=@t,Status=@s,Remarks=@r,IsLate=@il,LateMinutes=@lm WHERE EmployeeID=@id AND AttendanceDate=@d"
                        : "INSERT INTO Attendance(EmployeeID,AttendanceDate,TimeIn,Status,Remarks,IsLate,LateMinutes) VALUES(@id,@d,@t,@s,@r,@il,@lm)";

                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@t", now);
                        cmd.Parameters.AddWithValue("@s", status);
                        cmd.Parameters.AddWithValue("@r", remarks);
                        cmd.Parameters.AddWithValue("@il", isLate);
                        cmd.Parameters.AddWithValue("@lm", lateMinutes);
                        cmd.Parameters.AddWithValue("@id", employeeID);
                        cmd.Parameters.AddWithValue("@d", today);
                        cmd.ExecuteNonQuery();
                    }
                    displayMessage = $"Time In: {now:hh:mm:ss tt}";
                    attendanceRecorded = true;
                }
                else if (action == "Time Out")
                {
                    if (timeOut != null)
                    { failReason = "Already timed out."; displayMessage = $"Already timed out at {timeOut.Value:hh:mm tt}"; return false; }

                    if (currentTime < TimeOutStart || currentTime > TimeOutEnd)
                    { failReason = $"Time Out only allowed between {TimeOutStart:hh\\:mm} AM and {TimeOutEnd:hh\\:mm} PM"; return false; }

                    if (timeIn == null)
                    {
                        string sql = recordExists
                            ? "UPDATE Attendance SET TimeOut=@t,Status=@s,Remarks=@r,MissingTimeLogs=@mtl WHERE EmployeeID=@id AND AttendanceDate=@d"
                            : "INSERT INTO Attendance(EmployeeID,AttendanceDate,TimeOut,Status,Remarks,MissingTimeLogs) VALUES(@id,@d,@t,@s,@r,@mtl)";
                        using (var cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@t", now);
                            cmd.Parameters.AddWithValue("@s", "Admin Verification Required");
                            cmd.Parameters.AddWithValue("@r", "Missing Time In – For Verification");
                            cmd.Parameters.AddWithValue("@mtl", 1);
                            cmd.Parameters.AddWithValue("@id", employeeID);
                            cmd.Parameters.AddWithValue("@d", today);
                            cmd.ExecuteNonQuery();
                        }
                        displayMessage = $"Time Out: {now:hh:mm:ss tt}\n⚠️ Admin Verification Required";
                        failReason = "Time-out recorded, requires admin verification.";
                        return true;
                    }
                    else
                    {
                        var (statusFinal, remarksFinal, totalHours, isLate, lateMinutes,
                             isUndertime, undertimeHours, missingLogs) =
                            ComputeAttendanceStatus(timeIn, now, ShiftStart, ShiftEnd, LunchStart, LunchEnd);

                        using (var cmd = new SqlCommand(
                            @"UPDATE Attendance SET TimeOut=@o,Status=@s,TotalHoursWorked=@h,Remarks=@r,
                              IsLate=@il,LateMinutes=@lm,IsUndertime=@iu,UndertimeHours=@uh,MissingTimeLogs=@mtl
                              WHERE EmployeeID=@id AND AttendanceDate=@d", conn))
                        {
                            cmd.Parameters.AddWithValue("@o", now);
                            cmd.Parameters.AddWithValue("@s", statusFinal);
                            cmd.Parameters.AddWithValue("@h", totalHours);
                            cmd.Parameters.AddWithValue("@r", remarksFinal);
                            cmd.Parameters.AddWithValue("@il", isLate);
                            cmd.Parameters.AddWithValue("@lm", lateMinutes);
                            cmd.Parameters.AddWithValue("@iu", isUndertime);
                            cmd.Parameters.AddWithValue("@uh", undertimeHours);
                            cmd.Parameters.AddWithValue("@mtl", missingLogs);
                            cmd.Parameters.AddWithValue("@id", employeeID);
                            cmd.Parameters.AddWithValue("@d", today);
                            cmd.ExecuteNonQuery();
                        }
                        displayMessage = $"Time Out: {now:hh:mm:ss tt}";
                        attendanceRecorded = true;
                    }
                }
            }
            return attendanceRecorded;
        }

        // ======================================================================
        // COMPUTE ATTENDANCE STATUS  —  ORIGINAL
        // ======================================================================
        private (string status, string remarks, double totalHoursWorked,
                 bool isLate, int lateMinutes,
                 bool isUndertime, decimal undertimeHours, int missingTimeLogs)
            ComputeAttendanceStatus(
                DateTime? timeIn, DateTime? timeOut,
                TimeSpan shiftStart, TimeSpan shiftEnd,
                TimeSpan lunchStart, TimeSpan lunchEnd)
        {
            if (!timeIn.HasValue && !timeOut.HasValue)
                return ("Absent", "No Time In/Out recorded", 0, false, 0, false, 0, 2);
            if (!timeIn.HasValue)
                return ("Admin Verification Required", "Missing Time In – For Verification", 0, false, 0, false, 0, 1);
            if (!timeOut.HasValue)
                return ("Admin Verification Required", "Missing Time Out – For Verification", 0, false, 0, false, 0, 1);

            bool isLate = timeIn.Value.TimeOfDay > shiftStart;
            int lateMinutes = isLate ? (int)(timeIn.Value.TimeOfDay - shiftStart).TotalMinutes : 0;
            bool isUndertime = timeOut.Value.TimeOfDay < shiftEnd;
            decimal undertimeHours = isUndertime
                ? (decimal)(shiftEnd - timeOut.Value.TimeOfDay).TotalHours : 0;

            DateTime adjIn = timeIn.Value < timeIn.Value.Date + shiftStart
                ? timeIn.Value.Date + shiftStart : timeIn.Value;
            DateTime adjOut = timeOut.Value > timeOut.Value.Date + shiftEnd
                ? timeOut.Value.Date + shiftEnd : timeOut.Value;

            double hours = (adjOut - adjIn).TotalHours;
            if (adjIn.TimeOfDay < lunchStart && adjOut.TimeOfDay > lunchEnd) hours -= 1;
            hours = Math.Max(0, hours);

            bool isHalfDay = hours < 4;

            if (!isLate && !isUndertime && hours >= 7)
                return ("Present", "On time / Full Day – Completed 8 hours", hours, false, 0, false, 0, 0);
            if (isLate && !isUndertime && hours >= 7)
            {
                int h = lateMinutes / 60, m = lateMinutes % 60;
                string t = h > 0 ? $"Late by {h} hr/s and {m} min/s" : $"Late by {m} min/s";
                return ("Late", t, hours, true, lateMinutes, false, 0, 0);
            }
            if (!isLate && isUndertime && hours >= 4)
            {
                var by = shiftEnd - timeOut.Value.TimeOfDay;
                return ("Present / Undertime", $"Undertime by {by.Hours} hr/s and {by.Minutes} min/s",
                        hours, false, 0, true, undertimeHours, 0);
            }
            if (isLate && isUndertime && hours >= 4)
            {
                var lb = timeIn.Value.TimeOfDay - shiftStart;
                var ub = shiftEnd - timeOut.Value.TimeOfDay;
                return ("Late / Undertime",
                        $"Late by {lb.Minutes} min/s, Undertime by {ub.Hours} hr/s and {ub.Minutes} min/s",
                        hours, true, lateMinutes, true, undertimeHours, 0);
            }
            if (isHalfDay && !isLate)
                return ("Half-Day – Admin Adjustment Required", $"Half-Day – Worked {Math.Round(hours, 2)} hrs",
                        hours, false, 0, true, undertimeHours, 0);
            if (isHalfDay && isLate)
            {
                int h = lateMinutes / 60, m = lateMinutes % 60;
                string t = h > 0 ? $"Late by {h} hr/s and {m} min/s" : $"Late by {m} min/s";
                return ("Half-Day – Admin Adjustment Required",
                        $"{t}, Half-Day – Worked {Math.Round(hours, 2)} hrs",
                        hours, true, lateMinutes, true, undertimeHours, 0);
            }
            return ("Present", "Attendance recorded", hours, isLate, lateMinutes, isUndertime, undertimeHours, 0);
        }

        // ======================================================================
        // UI LABEL HELPERS  —  ORIGINAL
        // ======================================================================
        private void UpdateLabelsForEmployee(int employeeID, string employeeName,
            string action, bool success, string displayMessage)
        {
            if (EmpIdLbl.InvokeRequired)
            {
                EmpIdLbl.BeginInvoke((Action)(() =>
                    UpdateLabelsForEmployee(employeeID, employeeName, action, success, displayMessage)));
                return;
            }

            labelResetTimer?.Stop();
            labelResetTimer?.Dispose();

            EmpIdLbl.Text = $"EMPLOYEE ID: {employeeID}";
            EmpIdLbl.ForeColor = success ? Color.FromArgb(0, 200, 130) : Color.FromArgb(255, 70, 100);

            if (success)
            {
                EmployeeName.Text = action == "Time In"
                    ? $"Welcome, {employeeName}"
                    : $"Goodbye, {employeeName}";
                EmployeeName.ForeColor = Color.FromArgb(0, 200, 130);
            }
            else
            {
                EmployeeName.Text = employeeName;
                EmployeeName.ForeColor = Color.FromArgb(255, 70, 100);
            }

            AttendanceStatusLbl.Text = displayMessage;
            AttendanceStatusLbl.ForeColor = success
                ? Color.FromArgb(0, 200, 130)
                : Color.FromArgb(255, 70, 100);

            labelResetTimer = new System.Windows.Forms.Timer { Interval = 6000 };
            labelResetTimer.Tick += (s, e) =>
            {
                ResetLabelsToDefault();
                labelResetTimer.Stop();
                labelResetTimer.Dispose();
                labelResetTimer = null;
            };
            labelResetTimer.Start();
        }

        private void ResetLabelsToDefault()
        {
            if (EmpIdLbl.InvokeRequired)
            { EmpIdLbl.BeginInvoke((Action)ResetLabelsToDefault); return; }

            EmpIdLbl.Text = "EMPLOYEE ID:";
            EmpIdLbl.ForeColor = System.Drawing.Color.FromArgb(85, 174, 250);   // b300 idle
            EmployeeName.Text = "Ready to Scan";
            EmployeeName.ForeColor = Color.White;
            AttendanceStatusLbl.Text = "Please position your face";
            AttendanceStatusLbl.ForeColor = System.Drawing.Color.FromArgb(142, 203, 252); // b200 idle
        }

        // ======================================================================
        // CAPTURE FACE BUTTON  —  ORIGINAL (zero logic changes)
        // ======================================================================
        private async void CapturefaceBtn_Click(object sender, EventArgs e)
        {
            if (isCaptureInProgress) return;
            isCaptureInProgress = true;
            CapturefaceBtn.Enabled = false;

            try
            {
                if (capture == null || !capture.IsOpened())
                {
                    MessageBox.Show("Camera not initialized.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Mat frame = new Mat();
                Mat resizedFrame = new Mat();

                try
                {
                    lock (captureLock)
                    {
                        if (!capture.Read(frame) || frame.Empty())
                        {
                            MessageBox.Show("No camera frame detected.", "Camera Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    Cv2.Flip(frame, frame, FlipMode.Y);
                    Cv2.Resize(frame, resizedFrame, new OcvSize(680, 389));

                    Rect[] faces = DetectFacesSafely(resizedFrame);
                    if (faces.Length == 0)
                    {
                        MessageBox.Show(
                            "❌ No face detected!\n\nPlease ensure:\n• Your face is visible\n" +
                            "• You are in the oval guide\n• There is adequate lighting",
                            "No Face Detected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var largestFace = faces.OrderByDescending(f => f.Width * f.Height).First();

                    if (_faceGuide != null && !_faceGuide.IsFaceProperlyAligned(largestFace))
                    {
                        var alignment = _faceGuide.CheckFaceAlignment(largestFace);
                        string alignMsg;
                        switch (alignment)
                        {
                            case FaceGuideOverlay.FaceAlignment.TooClose:
                                alignMsg = "⚠️ Please move back — you're too close.\n\nStep back until the oval guide turns GREEN."; break;
                            case FaceGuideOverlay.FaceAlignment.TooFar:
                                alignMsg = "⚠️ Please move closer to the camera.\n\nStep forward until the oval guide turns GREEN."; break;
                            case FaceGuideOverlay.FaceAlignment.OffCenter:
                                alignMsg = "⚠️ Please centre your face in the oval guide.\n\nAdjust your position until centred."; break;
                            default:
                                alignMsg = "⚠️ Please align your face properly.\n\nWait until the oval guide turns GREEN before scanning."; break;
                        }
                        MessageBox.Show(alignMsg, "Face Not Aligned", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    int faceArea = largestFace.Width * largestFace.Height;
                    double faceAreaRatio = (double)faceArea / (680 * 389);
                    if (faceAreaRatio < MIN_FACE_AREA_RATIO)
                    {
                        MessageBox.Show(
                            "⚠️ Please move closer to the camera.\n\nYour face must be clearly visible.",
                            "Too Far", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    float scaleX = (float)frame.Width / 680f;
                    float scaleY = (float)frame.Height / 389f;
                    Rect originalFaceRect = new Rect(
                        (int)(largestFace.X * scaleX), (int)(largestFace.Y * scaleY),
                        (int)(largestFace.Width * scaleX), (int)(largestFace.Height * scaleY));
                    originalFaceRect = new Rect(
                        Math.Max(0, originalFaceRect.X), Math.Max(0, originalFaceRect.Y),
                        Math.Min(originalFaceRect.Width, frame.Width - originalFaceRect.X),
                        Math.Min(originalFaceRect.Height, frame.Height - originalFaceRect.Y));

                    using (Mat faceROI = new Mat(frame, originalFaceRect))
                    {
                        if (_livenessDetector == null)
                        {
                            MessageBox.Show(
                                "❌ Liveness detection unavailable.\n\nThe landmark model file is missing.\n" +
                                "Please contact your administrator.",
                                "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        SetStatusLabel("👁 Please blink naturally…", Color.Yellow);

                        bool livenessOk;
                        string livenessReason;
                        using (Mat frameForLiveness = resizedFrame.Clone())
                        {
                            (livenessOk, livenessReason) =
                                await _livenessDetector.RunAsync(_frameBuffer, frameForLiveness, largestFace);
                        }

                        if (!livenessOk)
                        {
                            LogSpoofingAttempt(null, livenessReason);
                            MessageBox.Show($"{livenessReason}\n\nThis attempt has been logged.",
                                "Liveness Check Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        SetStatusLabel("🔍 Recognising face…", Color.Cyan);

                        float[] liveEmbedding = GenerateEmbedding(faceROI);
                        if (liveEmbedding == null)
                        {
                            MessageBox.Show("❌ Failed to generate face embedding.\n\nPlease try again.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        var employeeList = LoadAllEmployeeEmbeddings();
                        if (employeeList.Count == 0)
                        {
                            MessageBox.Show("⚠️ No registered employees found in database.",
                                "Database Empty", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        float bestSimilarity = 0f;
                        EmployeeFaceData bestMatch = null;
                        foreach (var emp in employeeList)
                        {
                            float sim = CosineSimilarity(liveEmbedding, emp.Embedding);
                            if (sim > bestSimilarity) { bestSimilarity = sim; bestMatch = emp; }
                        }

                        if (bestSimilarity < 0.85f)
                        {
                            LogSpoofingAttempt(null, $"Face not recognised. Best similarity: {bestSimilarity * 100:F1}%");
                            MessageBox.Show(
                                $"❌ Face not recognised.\n\nBest match: {bestSimilarity * 100:F2}%  (required: 85%)\n\n" +
                                "Please ensure good lighting and look directly at the camera.\n" +
                                "If the problem persists, contact your administrator.",
                                "Unknown Face", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        string employeeName = bestMatch.Name;
                        int employeeID = bestMatch.EmployeeID;
                        DateTime now = DateTime.Now;
                        TimeSpan currentTime = now.TimeOfDay;

                        using (var conn = new SqlConnection(ConnString))
                        {
                            conn.Open();
                            DateTime? timeIn = null, timeOut = null;

                            using (var cmd = new SqlCommand(
                                "SELECT TimeIn,TimeOut FROM Attendance WHERE EmployeeID=@id AND AttendanceDate=@date", conn))
                            {
                                cmd.Parameters.AddWithValue("@id", employeeID);
                                cmd.Parameters.AddWithValue("@date", now.Date);
                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        if (!reader.IsDBNull(0)) timeIn = reader.GetDateTime(0);
                                        if (!reader.IsDBNull(1)) timeOut = reader.GetDateTime(1);
                                    }
                                }
                            }

                            string actionStr;
                            if (timeIn == null)
                            {
                                if (currentTime >= EarliestTimeIn && currentTime <= LateEnd)
                                    actionStr = "Time In";
                                else if (currentTime > LateEnd && currentTime <= AdminReviewEnd)
                                {
                                    UpdateLabelsForEmployee(employeeID, employeeName, "Time In", false, "⚠️ Latest Time In is 9:00 AM");
                                    MessageBox.Show(
                                        $"⚠️ Latest Time In is 9:00 AM.\n\nCurrent time: {now:hh:mm tt}\nEmployee: {employeeName}\n\nPlease consult the Owner.",
                                        "Admin Approval Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                                else if (currentTime >= TimeOutStart && currentTime <= TimeOutEnd)
                                    actionStr = "Time Out";
                                else
                                {
                                    UpdateLabelsForEmployee(employeeID, employeeName, "", false, "❌ Attendance window closed");
                                    MessageBox.Show(
                                        $"❌ Attendance window closed.\n\nCurrent time: {now:hh:mm tt}\nEmployee: {employeeName}",
                                        "Outside Operating Hours", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }
                            else if (timeOut == null)
                            {
                                if (currentTime >= TimeOutStart && currentTime <= TimeOutEnd)
                                    actionStr = "Time Out";
                                else
                                {
                                    UpdateLabelsForEmployee(employeeID, employeeName, "Time Out", false, "❌ Time Out: 10:01 AM – 6:00 PM only");
                                    MessageBox.Show(
                                        $"❌ Time Out only allowed between 10:01 AM and 6:00 PM.\n\nCurrent time: {now:hh:mm tt}\nEmployee: {employeeName}",
                                        "Outside Time Out Window", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }
                            else
                            {
                                UpdateLabelsForEmployee(employeeID, employeeName, "", false, "✅ Already completed for today");
                                MessageBox.Show(
                                    $"✅ Attendance already completed for today.\n\nTime In:  {timeIn.Value:hh:mm tt}\nTime Out: {timeOut.Value:hh:mm tt}\n\nEmployee: {employeeName}",
                                    "Already Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }

                            bool success = RecordAttendance(employeeID, actionStr,
                                out string failReason, out string empName, out string displayMsg);

                            UpdateLabelsForEmployee(employeeID, employeeName, actionStr, success, displayMsg);

                            if (success)
                            {
                                string successMsg =
                                    $"✅ {actionStr} successful!\n\nEmployee:    {employeeName}\nEmployee ID: {employeeID}\n\n{displayMsg}";
                                if (actionStr == "Time Out" && timeIn == null)
                                    successMsg += "\n\n⚠️ Note: Admin verification required — missing time-in.";
                                MessageBox.Show(successMsg, "Attendance Recorded",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                                await Task.Delay(5000);
                            }
                            else
                            {
                                string title = string.IsNullOrEmpty(displayMsg) ? "Failed" : "Notice";
                                string icon_msg = string.IsNullOrEmpty(displayMsg)
                                    ? $"❌ {actionStr} failed.\n\nReason: {failReason}\n\nEmployee: {employeeName}"
                                    : $"ℹ️ {displayMsg}\n\nReason: {failReason}\n\nEmployee: {employeeName}";
                                MessageBox.Show(icon_msg, title, MessageBoxButtons.OK,
                                    string.IsNullOrEmpty(displayMsg)
                                        ? MessageBoxIcon.Error
                                        : MessageBoxIcon.Information);
                            }
                        }
                    }
                }
                finally { frame?.Dispose(); resizedFrame?.Dispose(); }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An error occurred:\n\n{ex.Message}\n\nPlease try again or contact your administrator.",
                    "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                CapturefaceBtn.Enabled = true;
                isCaptureInProgress = false;
                SetStatusLabel("Please position your face",
                    System.Drawing.Color.FromArgb(142, 203, 252));
            }
        }
    }
}