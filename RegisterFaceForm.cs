
//Okay na oaky na to

//using OpenCvSharp;
//using OpenCvSharp.Extensions;
//using Microsoft.ML.OnnxRuntime;
//using Microsoft.ML.OnnxRuntime.Tensors;
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace Siticone_hrms
//{
//    public partial class RegisterFaceForm : Form
//    {
//        private VideoCapture _camera;
//        private Mat _frame;
//        private Bitmap _currentFrameBitmap;
//        private int _captureCount = 0;
//        private const int RequiredCaptures = 5;
//        private List<float[]> _capturedEmbeddings = new List<float[]>();
//        private float[] _averageEmbedding;
//        private bool _isVerified = false;

//        // ONNX session
//        private InferenceSession _session;

//        // Store employee info
//        private readonly string _employeeName;
//        private readonly string _connectionString = "YourConnectionStringHere";
//        private readonly int _employeeID;

//        public byte[] FaceEmbeddingBytes { get; private set; }

//        public RegisterFaceForm(string employeeName, int employeeID)
//        {
//            InitializeComponent();
//            _employeeName = employeeName;
//            _employeeID = employeeID;
//        }

//        private void RegisterFaceForm_Load(object sender, EventArgs e)
//        {
//            try
//            {
//                // Initialize camera
//                _camera = new VideoCapture(0);
//                _frame = new Mat();
//                Application.Idle += ProcessFrame;

//                // Load ONNX model
//                string modelPath = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release\w600k_mbf.onnx";
//                _session = new InferenceSession(modelPath);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error initializing camera or model: " + ex.Message);
//            }
//        }

//        private void ProcessFrame(object sender, EventArgs e)
//        {
//            if (_camera == null || !_camera.IsOpened()) return;

//            _camera.Read(_frame);
//            if (_frame.Empty()) return;

//            _currentFrameBitmap = BitmapConverter.ToBitmap(_frame);
//            PictureBoxPreview.Image = _currentFrameBitmap;
//        }

//        // ------------------- CAPTURE BUTTON -------------------
//        private async void CaptureBtn_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                if (_captureCount >= RequiredCaptures)
//                {
//                    MessageBox.Show("Already captured 5 images. Click Done.", "Info");
//                    return;
//                }

//                if (_currentFrameBitmap == null)
//                {
//                    MessageBox.Show("Camera not ready. Please wait.", "Warning");
//                    return;
//                }

//                // ✅ 1. Create employee save directory
//                string saveDir = GetSaveDirectory();
//                string filePath = Path.Combine(saveDir, $"{_employeeName}_{_captureCount + 1}.jpg");

//                // ✅ 2. Save the current frame
//                _currentFrameBitmap.Save(filePath);
//                _captureCount++;

//                // ✅ 3. Read saved image into a Mat
//                using (Mat faceMat = Cv2.ImRead(filePath))
//                {
//                    float[] embedding = GenerateEmbedding(faceMat);

//                    if (embedding != null)
//                    {
//                        _capturedEmbeddings.Add(embedding);
//                        MessageBox.Show($"Image {_captureCount} captured successfully!", "Success");
//                    }
//                    else
//                    {
//                        MessageBox.Show("Failed to generate embedding for captured image.", "Error");
//                    }
//                }

//                StatusLbl.Text = $"{_captureCount}/{RequiredCaptures} images captured";

//                await Task.Delay(200);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error during capture: " + ex.Message);
//            }
//        }

//        // ------------------- GENERATE EMBEDDING -------------------
//        private float[] GenerateEmbedding(Mat faceImage)
//        {
//            try
//            {
//                Cv2.Resize(faceImage, faceImage, new OpenCvSharp.Size(112, 112));

//                // Convert to float [0,1]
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

//                var inputs = new List<NamedOnnxValue>
//                {
//                    NamedOnnxValue.CreateFromTensor("input.1", inputTensor)
//                };

//                using (var results = _session.Run(inputs))
//                {
//                    var embedding = results.First().AsEnumerable<float>().ToArray();
//                    return embedding;
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Embedding generation failed: {ex.Message}");
//                return null;
//            }
//        }

//        // ------------------- DONE BUTTON -------------------
//        private void DoneBtn_Click(object sender, EventArgs e)
//        {
//            if (_capturedEmbeddings.Count < RequiredCaptures)
//            {
//                MessageBox.Show("Please capture all 5 images first!");
//                return;
//            }

//            _averageEmbedding = new float[_capturedEmbeddings[0].Length];
//            for (int i = 0; i < _averageEmbedding.Length; i++)
//                _averageEmbedding[i] = _capturedEmbeddings.Average(x => x[i]);

//            FaceEmbeddingBytes = ConvertFloatArrayToBytes(_averageEmbedding);

//            MessageBox.Show("✅ Face embedding captured and calculated (average of 5 images). Ready for verification!");
//        }

//        // ------------------- VERIFY EMBEDDING BUTTON -------------------
//        private void VerifyEmbeddingBtn_Click(object sender, EventArgs e)
//        {
//            if (_averageEmbedding == null)
//            {
//                MessageBox.Show("No embedding to verify. Capture and click Done first.");
//                return;
//            }

//            if (_currentFrameBitmap == null)
//            {
//                MessageBox.Show("Camera not ready.");
//                return;
//            }

//            string tempPath = Path.Combine(Path.GetTempPath(), "live_verify.jpg");
//            _currentFrameBitmap.Save(tempPath);

//            using (Mat liveMat = Cv2.ImRead(tempPath))
//            {
//                float[] liveEmbedding = GenerateEmbedding(liveMat);

//                if (liveEmbedding == null)
//                {
//                    MessageBox.Show("Failed to generate live embedding.");
//                    return;
//                }

//                float similarity = CosineSimilarity(_averageEmbedding, liveEmbedding);
//                float percent = similarity * 100f;

//                SimilarityLbl.Text = $"Similarity: {percent:F2}%";

//                if (similarity > 0.85f)
//                {
//                    _isVerified = true;
//                    ResultLbl.Text = "✅ Face Matched";
//                    ResultLbl.ForeColor = Color.Green;
//                }
//                else
//                {
//                    _isVerified = false;
//                    ResultLbl.Text = "❌ Face Unmatched";
//                    ResultLbl.ForeColor = Color.Red;
//                }
//            }
//        }

//        // ------------------- RETAKE BUTTON -------------------
//        private void RetakeBtn_Click(object sender, EventArgs e)
//        {
//            _capturedEmbeddings.Clear();
//            _averageEmbedding = null;
//            _captureCount = 0;
//            _isVerified = false;
//            FaceEmbeddingBytes = null;

//            ResultLbl.Text = "Awaiting Capture...";
//            SimilarityLbl.Text = "Similarity: 0%";
//            StatusLbl.Text = "0/5 images captured";

//            MessageBox.Show("Retake process started. Please capture again.");
//        }

//        // ------------------- SAVE TO DATABASE BUTTON -------------------
//        private void SaveDBBtn_Click(object sender, EventArgs e)
//        {
//            if (!_isVerified)
//            {
//                MessageBox.Show("Please verify the face first before saving!");
//                return;
//            }

//            if (FaceEmbeddingBytes == null)
//            {
//                MessageBox.Show("No embedding data found!");
//                return;
//            }

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(_connectionString))
//                {
//                    string query = "UPDATE Employees SET FaceEmbedding = @FaceEmbedding WHERE EmployeeID = @EmployeeID";
//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.Add("@FaceEmbedding", SqlDbType.VarBinary).Value = FaceEmbeddingBytes;
//                        cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = _employeeID;

//                        conn.Open();
//                        cmd.ExecuteNonQuery();
//                    }
//                }

//                MessageBox.Show("✅ Face embedding saved to database successfully!");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Database Error: " + ex.Message);
//            }
//        }

//        // ------------------- HELPER METHODS -------------------
//        private byte[] ConvertFloatArrayToBytes(float[] array)
//        {
//            byte[] bytes = new byte[array.Length * 4];
//            Buffer.BlockCopy(array, 0, bytes, 0, bytes.Length);
//            return bytes;
//        }

//        private float CosineSimilarity(float[] v1, float[] v2)
//        {
//            float dot = 0f, mag1 = 0f, mag2 = 0f;
//            for (int i = 0; i < v1.Length; i++)
//            {
//                dot += v1[i] * v2[i];
//                mag1 += v1[i] * v1[i];
//                mag2 += v2[i] * v2[i];
//            }
//            return dot / ((float)(Math.Sqrt(mag1) * Math.Sqrt(mag2)) + 1e-6f);
//        }

//        private string GetSaveDirectory()
//        {
//            string baseDir = @"C:\Users\AdminPc\OneDrive\Scans\Pictures\FaceImagePath";
//            string employeeDir = Path.Combine(baseDir, _employeeName.Replace(" ", "_"));

//            if (!Directory.Exists(employeeDir))
//                Directory.CreateDirectory(employeeDir);

//            return employeeDir;
//        }

//        private void StopCamera()
//        {
//            if (_camera != null && _camera.IsOpened())
//            {
//                Application.Idle -= ProcessFrame;
//                _camera.Release();
//                _camera.Dispose();
//                _camera = null;
//            }
//        }

//        private void RegisterFaceForm_FormClosing(object sender, FormClosingEventArgs e)
//        {
//            StopCamera();
//            _session?.Dispose();
//        }
//    }
//}












//using OpenCvSharp;
//using OpenCvSharp.Extensions;
//using Microsoft.ML.OnnxRuntime;
//using Microsoft.ML.OnnxRuntime.Tensors;
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace Siticone_hrms
//{
//    public partial class RegisterFaceForm : Form
//    {
//        private VideoCapture _camera;
//        private Mat _frame;
//        private Bitmap _currentFrameBitmap;
//        private int _captureCount = 0;
//        private const int RequiredCaptures = 20;
//        private List<float[]> _capturedEmbeddings = new List<float[]>();
//        private float[] _averageEmbedding;
//        private bool _isVerified = false;


//        private InferenceSession _session;

//        // Store employee info
//        private readonly string _employeeName;
//        private readonly string _connectionString = "YourConnectionStringHere";
//        private readonly int _employeeID;

//        public byte[] FaceEmbeddingBytes { get; private set; }

//        public RegisterFaceForm(string employeeName, int employeeID)
//        {
//            InitializeComponent();
//            _employeeName = employeeName;
//            _employeeID = employeeID;
//        }

//        private void RegisterFaceForm_Load(object sender, EventArgs e)
//        {
//            try
//            {
//                // Initialize camera
//                _camera = new VideoCapture(0);
//                _frame = new Mat();
//                Application.Idle += ProcessFrame;

//                // Load ONNX model
//                string modelPath = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release\w600k_mbf.onnx";
//                _session = new InferenceSession(modelPath);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error initializing camera or model: " + ex.Message);
//            }
//        }

//        private void ProcessFrame(object sender, EventArgs e)
//        {
//            if (_camera == null || !_camera.IsOpened()) return;

//            _camera.Read(_frame);
//            if (_frame.Empty()) return;

//            _currentFrameBitmap = BitmapConverter.ToBitmap(_frame);
//            PictureBoxPreview.Image = _currentFrameBitmap;
//        }

//        // ------------------- CAPTURE BUTTON -------------------
//        private async void CaptureBtn_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                if (_captureCount >= RequiredCaptures)
//                {
//                    MessageBox.Show("Already captured 5 images. Click Done.", "Info");
//                    return;
//                }

//                if (_currentFrameBitmap == null)
//                {
//                    MessageBox.Show("Camera not ready. Please wait.", "Warning");
//                    return;
//                }

//                // ✅ 1. Create employee save directory
//                string saveDir = GetSaveDirectory();
//                string filePath = Path.Combine(saveDir, $"{_employeeName}_{_captureCount + 1}.jpg");

//                // ✅ 2. Save the current frame
//                _currentFrameBitmap.Save(filePath);
//                _captureCount++;

//                // ✅ 3. Read saved image into a Mat
//                using (Mat faceMat = Cv2.ImRead(filePath))
//                {
//                    float[] embedding = GenerateEmbedding(faceMat);

//                    if (embedding != null)
//                    {
//                        _capturedEmbeddings.Add(embedding);
//                        MessageBox.Show($"Image {_captureCount} captured successfully!", "Success");
//                    }
//                    else
//                    {
//                        MessageBox.Show("Failed to generate embedding for captured image.", "Error");
//                    }
//                }

//                StatusLbl.Text = $"{_captureCount}/{RequiredCaptures} images captured";

//                await Task.Delay(200);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error during capture: " + ex.Message);
//            }
//        }

//        // ------------------- GENERATE EMBEDDING -------------------
//        private float[] GenerateEmbedding(Mat faceImage)
//        {
//            try
//            {
//                Cv2.Resize(faceImage, faceImage, new OpenCvSharp.Size(112, 112));

//                // Convert to float [0,1]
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

//                var inputs = new List<NamedOnnxValue>
//                {
//                    NamedOnnxValue.CreateFromTensor("input.1", inputTensor)
//                };

//                using (var results = _session.Run(inputs))
//                {
//                    var embedding = results.First().AsEnumerable<float>().ToArray();
//                    return embedding;
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Embedding generation failed: {ex.Message}");
//                return null;
//            }
//        }

//        // ------------------- DONE BUTTON -------------------
//        private void DoneBtn_Click(object sender, EventArgs e)
//        {
//            if (_capturedEmbeddings.Count < RequiredCaptures)
//            {
//                MessageBox.Show("Please capture all 5 images first!");
//                return;
//            }

//            _averageEmbedding = new float[_capturedEmbeddings[0].Length];
//            for (int i = 0; i < _averageEmbedding.Length; i++)
//                _averageEmbedding[i] = _capturedEmbeddings.Average(x => x[i]);

//            FaceEmbeddingBytes = ConvertFloatArrayToBytes(_averageEmbedding);

//            MessageBox.Show("✅ Face embedding captured and calculated (average of 5 images). Ready for verification!");
//        }

//        // ------------------- VERIFY EMBEDDING BUTTON -------------------
//        private void VerifyEmbeddingBtn_Click(object sender, EventArgs e)
//        {
//            if (_averageEmbedding == null)
//            {
//                MessageBox.Show("No embedding to verify. Capture and click Done first.");
//                return;
//            }

//            if (_currentFrameBitmap == null)
//            {
//                MessageBox.Show("Camera not ready.");
//                return;
//            }

//            string tempPath = Path.Combine(Path.GetTempPath(), "live_verify.jpg");
//            _currentFrameBitmap.Save(tempPath);

//            using (Mat liveMat = Cv2.ImRead(tempPath))
//            {
//                float[] liveEmbedding = GenerateEmbedding(liveMat);

//                if (liveEmbedding == null)
//                {
//                    MessageBox.Show("Failed to generate live embedding.");
//                    return;
//                }

//                float similarity = CosineSimilarity(_averageEmbedding, liveEmbedding);
//                float percent = similarity * 100f;

//                SimilarityLbl.Text = $"Similarity: {percent:F2}%";

//                if (similarity > 0.85f)
//                {
//                    _isVerified = true;
//                    ResultLbl.Text = "✅ Face Matched";
//                    ResultLbl.ForeColor = Color.Green;
//                }
//                else
//                {
//                    _isVerified = false;
//                    ResultLbl.Text = "❌ Face Unmatched";
//                    ResultLbl.ForeColor = Color.Red;
//                }
//            }
//        }

//        // ------------------- RETAKE BUTTON -------------------
//        private void RetakeBtn_Click(object sender, EventArgs e)
//        {
//            _capturedEmbeddings.Clear();
//            _averageEmbedding = null;
//            _captureCount = 0;
//            _isVerified = false;
//            FaceEmbeddingBytes = null;

//            ResultLbl.Text = "Awaiting Capture...";
//            SimilarityLbl.Text = "Similarity: 0%";
//            StatusLbl.Text = "0/5 images captured";

//            MessageBox.Show("Retake process started. Please capture again.");
//        }

//        // ------------------- SAVE TO DATABASE BUTTON -------------------
//        private void SaveDBBtn_Click(object sender, EventArgs e)
//        {
//            if (!_isVerified)
//            {
//                MessageBox.Show("Please verify the face first before saving!");
//                return;
//            }

//            if (FaceEmbeddingBytes == null)
//            {
//                MessageBox.Show("No embedding data found!");
//                return;
//            }

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(_connectionString))
//                {
//                    string query = "UPDATE Employees SET FaceEmbedding = @FaceEmbedding WHERE EmployeeID = @EmployeeID";
//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.Add("@FaceEmbedding", SqlDbType.VarBinary).Value = FaceEmbeddingBytes;
//                        cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = _employeeID;

//                        conn.Open();
//                        cmd.ExecuteNonQuery();
//                    }
//                }

//                MessageBox.Show("✅ Face embedding saved to database successfully!");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Database Error: " + ex.Message);
//            }
//        }

//        // ------------------- HELPER METHODS -------------------
//        private byte[] ConvertFloatArrayToBytes(float[] array)
//        {
//            byte[] bytes = new byte[array.Length * 4];
//            Buffer.BlockCopy(array, 0, bytes, 0, bytes.Length);
//            return bytes;
//        }

//        private float CosineSimilarity(float[] v1, float[] v2)
//        {
//            float dot = 0f, mag1 = 0f, mag2 = 0f;
//            for (int i = 0; i < v1.Length; i++)
//            {
//                dot += v1[i] * v2[i];
//                mag1 += v1[i] * v1[i];
//                mag2 += v2[i] * v2[i];
//            }
//            return dot / ((float)(Math.Sqrt(mag1) * Math.Sqrt(mag2)) + 1e-6f);
//        }

//        private string GetSaveDirectory()
//        {
//            string baseDir = @"C:\Users\AdminPc\OneDrive\Scans\Pictures\FaceImagePath";
//            string employeeDir = Path.Combine(baseDir, _employeeName.Replace(" ", "_"));

//            if (!Directory.Exists(employeeDir))
//                Directory.CreateDirectory(employeeDir);

//            return employeeDir;
//        }

//        private void StopCamera()
//        {
//            if (_camera != null && _camera.IsOpened())
//            {
//                Application.Idle -= ProcessFrame;
//                _camera.Release();
//                _camera.Dispose();
//                _camera = null;
//            }
//        }

//        private void RegisterFaceForm_FormClosing(object sender, FormClosingEventArgs e)
//        {
//            StopCamera();
//            _session?.Dispose();
//        }
//    }
//}





//original bago ilagay ang face overlay 

//using OpenCvSharp;
//using OpenCvSharp.Extensions;
//using Microsoft.ML.OnnxRuntime;
//using Microsoft.ML.OnnxRuntime.Tensors;
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace Siticone_hrms
//{
//    public partial class RegisterFaceForm : Form
//    {
//        private VideoCapture _camera;
//        private Mat _frame;
//        private Bitmap _currentFrameBitmap;
//        private int _captureCount = 0;
//        private const int RequiredCaptures = 20;
//        private List<float[]> _capturedEmbeddings = new List<float[]>();
//        private float[] _averageEmbedding;
//        private bool _isVerified = false;


//        private InferenceSession _session;

//        // Store employee info
//        private readonly string _employeeName;
//        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;Integrated Security=True;Connect Timeout=30";
//        private readonly int _employeeID;

//        public byte[] FaceEmbeddingBytes { get; private set; }

//        public RegisterFaceForm(string employeeName, int employeeID)
//        {
//            InitializeComponent();
//            _employeeName = employeeName;
//            _employeeID = employeeID;
//        }

//        private void RegisterFaceForm_Load(object sender, EventArgs e)
//        {
//            try
//            {
//                // Initialize camera
//                _camera = new VideoCapture(0);
//                _frame = new Mat();
//                Application.Idle += ProcessFrame;

//                // Load ONNX model
//                string modelPath = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release\w600k_mbf.onnx";
//                _session = new InferenceSession(modelPath);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Error initializing camera or model: " + ex.Message);
//            }
//        }
//        private void ProcessFrame(object sender, EventArgs e)
//        {
//            if (_camera == null || !_camera.IsOpened()) return;

//            _camera.Read(_frame);
//            if (_frame.Empty()) return;

//            // Flip horizontally for mirror effect
//            Cv2.Flip(_frame, _frame, FlipMode.Y);

//            _currentFrameBitmap = BitmapConverter.ToBitmap(_frame);
//            PictureBoxPreview.Image = _currentFrameBitmap;
//        }



//        private async void CaptureBtn_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                if (_captureCount >= RequiredCaptures)
//                {
//                    StatusLbl.Text = $"Already captured {RequiredCaptures} images. Click Done.";
//                    return;
//                }

//                if (_currentFrameBitmap == null)
//                {
//                    StatusLbl.Text = "Camera not ready. Please wait.";
//                    return;
//                }

//                // 1. Create employee save directory
//                string saveDir = GetSaveDirectory();
//                string filePath = Path.Combine(saveDir, $"{_employeeName}_{_captureCount + 1}.jpg");

//                // 2. Save the current frame
//                _currentFrameBitmap.Save(filePath);
//                _captureCount++;

//                // 3. Read saved image into a Mat
//                using (Mat faceMat = Cv2.ImRead(filePath))
//                {
//                    float[] embedding = GenerateEmbedding(faceMat);

//                    if (embedding != null)
//                    {
//                        _capturedEmbeddings.Add(embedding);
//                        // ✅ Instead of MessageBox, just update StatusLbl
//                        StatusLbl.Text = $"{_captureCount}/{RequiredCaptures} images captured successfully";
//                    }
//                    else
//                    {
//                        StatusLbl.Text = $"Failed to generate embedding for image {_captureCount}";
//                    }
//                }

//                await Task.Delay(200);
//            }
//            catch (Exception ex)
//            {
//                StatusLbl.Text = "Error during capture: " + ex.Message;
//            }
//        }


//        // ------------------- GENERATE EMBEDDING -------------------
//        private float[] GenerateEmbedding(Mat faceImage)
//        {
//            try
//            {
//                Cv2.Resize(faceImage, faceImage, new OpenCvSharp.Size(112, 112));

//                // Convert to float [0,1]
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

//                var inputs = new List<NamedOnnxValue>
//                {
//                    NamedOnnxValue.CreateFromTensor("input.1", inputTensor)
//                };

//                using (var results = _session.Run(inputs))
//                {
//                    var embedding = results.First().AsEnumerable<float>().ToArray();
//                    return embedding;
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Embedding generation failed: {ex.Message}");
//                return null;
//            }
//        }

//        // ------------------- DONE BUTTON -------------------
//        private void DoneBtn_Click(object sender, EventArgs e)
//        {
//            if (_capturedEmbeddings.Count < RequiredCaptures)
//            {
//                MessageBox.Show("Please capture all 20 images first!");
//                return;
//            }

//            _averageEmbedding = new float[_capturedEmbeddings[0].Length];
//            for (int i = 0; i < _averageEmbedding.Length; i++)
//                _averageEmbedding[i] = _capturedEmbeddings.Average(x => x[i]);

//            FaceEmbeddingBytes = ConvertFloatArrayToBytes(_averageEmbedding);

//            MessageBox.Show("✅ Face embedding captured and calculated (average of 20 images). Ready for verification!");
//        }

//        // ------------------- VERIFY EMBEDDING BUTTON -------------------
//        private void VerifyEmbeddingBtn_Click(object sender, EventArgs e)
//        {
//            if (_averageEmbedding == null)
//            {
//                MessageBox.Show("No embedding to verify. Capture and click Done first.");
//                return;
//            }

//            if (_currentFrameBitmap == null)
//            {
//                MessageBox.Show("Camera not ready.");
//                return;
//            }

//            string tempPath = Path.Combine(Path.GetTempPath(), "live_verify.jpg");
//            _currentFrameBitmap.Save(tempPath);

//            using (Mat liveMat = Cv2.ImRead(tempPath))
//            {
//                float[] liveEmbedding = GenerateEmbedding(liveMat);

//                if (liveEmbedding == null)
//                {
//                    MessageBox.Show("Failed to generate live embedding.");
//                    return;
//                }

//                float similarity = CosineSimilarity(_averageEmbedding, liveEmbedding);
//                float percent = similarity * 100f;

//                SimilarityLbl.Text = $"Similarity: {percent:F2}%";

//                if (similarity > 0.85f)
//                {
//                    _isVerified = true;
//                    ResultLbl.Text = "✅ Face Matched";
//                    ResultLbl.ForeColor = Color.Green;
//                }
//                else
//                {
//                    _isVerified = false;
//                    ResultLbl.Text = "❌ Face Unmatched";
//                    ResultLbl.ForeColor = Color.Red;
//                }
//            }
//        }

//        // ------------------- RETAKE BUTTON -------------------
//        private void RetakeBtn_Click(object sender, EventArgs e)
//        {
//            _capturedEmbeddings.Clear();
//            _averageEmbedding = null;
//            _captureCount = 0;
//            _isVerified = false;
//            FaceEmbeddingBytes = null;

//            ResultLbl.Text = "Awaiting Capture...";
//            SimilarityLbl.Text = "Similarity: 0%";
//            StatusLbl.Text = "0/20 images captured";

//            MessageBox.Show("Retake process started. Please capture again.");
//        }

//        // ------------------- SAVE TO DATABASE BUTTON -------------------
//        private void SaveDBBtn_Click(object sender, EventArgs e)
//        {
//            if (!_isVerified)
//            {
//                MessageBox.Show("Please verify the face first before saving!");
//                return;
//            }

//            if (FaceEmbeddingBytes == null)
//            {
//                MessageBox.Show("No embedding data found!");
//                return;
//            }

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    string query = "UPDATE Employees SET FaceEmbedding = @FaceEmbedding WHERE EmployeeID = @EmployeeID";
//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.Add("@FaceEmbedding", SqlDbType.VarBinary).Value = FaceEmbeddingBytes;
//                        cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = _employeeID;

//                        conn.Open();
//                        cmd.ExecuteNonQuery();
//                    }
//                }

//                MessageBox.Show("✅ Face embedding saved to database successfully!");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Database Error: " + ex.Message);
//            }
//        }

//        // ------------------- HELPER METHODS -------------------
//        private byte[] ConvertFloatArrayToBytes(float[] array)
//        {
//            byte[] bytes = new byte[array.Length * 4];
//            Buffer.BlockCopy(array, 0, bytes, 0, bytes.Length);
//            return bytes;
//        }

//        private float CosineSimilarity(float[] v1, float[] v2)
//        {
//            float dot = 0f, mag1 = 0f, mag2 = 0f;
//            for (int i = 0; i < v1.Length; i++)
//            {
//                dot += v1[i] * v2[i];
//                mag1 += v1[i] * v1[i];
//                mag2 += v2[i] * v2[i];
//            }
//            return dot / ((float)(Math.Sqrt(mag1) * Math.Sqrt(mag2)) + 1e-6f);
//        }

//        private string GetSaveDirectory()
//        {
//            string baseDir = @"C:\Users\AdminPc\OneDrive\Scans\Pictures\FaceImagePath";
//            string employeeDir = Path.Combine(baseDir, _employeeName.Replace(" ", "_"));

//            if (!Directory.Exists(employeeDir))
//                Directory.CreateDirectory(employeeDir);

//            return employeeDir;
//        }

//        private void StopCamera()
//        {
//            if (_camera != null && _camera.IsOpened())
//            {
//                Application.Idle -= ProcessFrame;
//                _camera.Release();
//                _camera.Dispose();
//                _camera = null;
//            }
//        }

//        private void RegisterFaceForm_FormClosing(object sender, FormClosingEventArgs e)
//        {
//            StopCamera();
//            _session?.Dispose();
//        }
//    }
//}





//original before palitan into 5 pictures only

//using OpenCvSharp;
//using OpenCvSharp.Extensions;
//using Microsoft.ML.OnnxRuntime;
//using Microsoft.ML.OnnxRuntime.Tensors;
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace Siticone_hrms
//{
//    public partial class RegisterFaceForm : Form
//    {
//        private VideoCapture _camera;
//        private Mat _frame;
//        private Bitmap _currentFrameBitmap;
//        private int _captureCount = 0;
//        private const int RequiredCaptures = 20;
//        private List<float[]> _capturedEmbeddings = new List<float[]>();
//        private float[] _averageEmbedding;
//        private bool _isVerified = false;

//        private InferenceSession _session;
//        private FaceGuideOverlay _faceGuide;
//        private OpenCvSharp.Dnn.Net _faceNet;

//        private readonly string _employeeName;
//        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;" +
//            @"AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;" +
//            @"Integrated Security=True;" +
//            @"Connect Timeout=30;" +
//            @"MultipleActiveResultSets=True;" +
//            @"Encrypt=False;";
//        private readonly int _employeeID;

//        // CRITICAL FIX: Match kiosk mode dimensions EXACTLY
//        private const int CAMERA_WIDTH = 680;   // Changed from 640 to match kiosk
//        private const int CAMERA_HEIGHT = 480;  // Same as before
//        private const int DISPLAY_WIDTH = 680;  // Standardized display width
//        private const int DISPLAY_HEIGHT = 389; // Standardized display height

//        public byte[] FaceEmbeddingBytes { get; private set; }

//        public RegisterFaceForm(string employeeName, int employeeID)
//        {
//            InitializeComponent();
//            _employeeName = employeeName;
//            _employeeID = employeeID;
//        }

//        private void RegisterFaceForm_Load(object sender, EventArgs e)
//        {
//            try
//            {
//                // CRITICAL FIX: Set form to handle exceptions gracefully
//                Application.ThreadException += Application_ThreadException;

//                // Initialize camera with SAME dimensions as kiosk mode
//                _camera = new VideoCapture(0);

//                if (!_camera.IsOpened())
//                {
//                    MessageBox.Show(
//                        "❌ Could not open camera!\n\nPlease check:\n" +
//                        "• Camera is connected\n" +
//                        "• Camera is not in use by another application\n" +
//                        "• Camera permissions are granted",
//                        "Camera Error",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Error);
//                    this.Close();
//                    return;
//                }

//                _camera.Set(VideoCaptureProperties.FrameWidth, CAMERA_WIDTH);
//                _camera.Set(VideoCaptureProperties.FrameHeight, CAMERA_HEIGHT);
//                _frame = new Mat();

//                // CRITICAL FIX: Initialize FaceGuideOverlay with DISPLAY dimensions (same as kiosk)
//                _faceGuide = new FaceGuideOverlay(DISPLAY_WIDTH, DISPLAY_HEIGHT);

//                // Load face detection model
//                string modelDir = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release";
//                string modelFile = Path.Combine(modelDir, "res10_300x300_ssd_iter_140000_fp16.caffemodel");
//                string configFile = Path.Combine(modelDir, "deploy.prototxt");

//                if (!File.Exists(modelFile) || !File.Exists(configFile))
//                {
//                    MessageBox.Show(
//                        $"❌ Face detection model not found!\n\nExpected:\n{modelFile}\n{configFile}",
//                        "Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    this.Close();
//                    return;
//                }
//                else
//                {
//                    _faceNet = OpenCvSharp.Dnn.CvDnn.ReadNetFromCaffe(configFile, modelFile);
//                }

//                // Load ONNX model for embeddings
//                string onnxPath = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release\w600k_mbf.onnx";

//                if (!File.Exists(onnxPath))
//                {
//                    MessageBox.Show(
//                        $"❌ ONNX model not found!\n\nExpected:\n{onnxPath}",
//                        "Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    this.Close();
//                    return;
//                }

//                _session = new InferenceSession(onnxPath);

//                // Start frame processing AFTER everything is initialized
//                Application.Idle += ProcessFrame;

//                MessageBox.Show(
//                    "📸 FACE REGISTRATION GUIDE\n\n" +
//                    "1. Position your face inside the oval guide\n" +
//                    "2. Wait for GREEN color (Perfect alignment)\n" +
//                    "3. Click Capture 20 times with slight variations:\n" +
//                    "   • Different angles\n" +
//                    "   • Different expressions\n" +
//                    "   • With/without glasses\n\n" +
//                    "This ensures better recognition accuracy!\n\n" +
//                    "NOTE: The form will stay open until you complete all captures.",
//                    "Registration Instructions",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Information);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    $"Error initializing camera:\n\n{ex.Message}\n\n" +
//                    "The form will now close.",
//                    "Initialization Error",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);
//                this.Close();
//            }
//        }

//        private void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
//        {
//            System.Diagnostics.Debug.WriteLine($"Thread exception: {e.Exception.Message}");
//            // Don't crash the app - just log it
//        }

//        private void ProcessFrame(object sender, EventArgs e)
//        {
//            if (_camera == null || !_camera.IsOpened()) return;

//            try
//            {
//                _camera.Read(_frame);
//                if (_frame.Empty()) return;

//                // CRITICAL FIX: Ensure frame is resized to match display dimensions
//                Mat resizedFrame = new Mat();
//                Cv2.Resize(_frame, resizedFrame, new OpenCvSharp.Size(DISPLAY_WIDTH, DISPLAY_HEIGHT));

//                // Flip horizontally for mirror effect
//                Cv2.Flip(resizedFrame, resizedFrame, FlipMode.Y);

//                // Detect faces (wrapped in try-catch to prevent crashes)
//                Rect? detectedFace = null;
//                try
//                {
//                    detectedFace = DetectLargestFace(resizedFrame);
//                }
//                catch
//                {
//                    // If face detection fails, continue without it
//                    detectedFace = null;
//                }

//                // Draw face guide overlay WITH darkening
//                _faceGuide.DrawGuideWithDarkening(resizedFrame, detectedFace, showInstructions: true);

//                // CRITICAL FIX: Dispose old bitmap before creating new one
//                if (_currentFrameBitmap != null)
//                {
//                    var oldBitmap = _currentFrameBitmap;
//                    _currentFrameBitmap = null;
//                    oldBitmap.Dispose();
//                }

//                // Create new bitmap
//                _currentFrameBitmap = BitmapConverter.ToBitmap(resizedFrame);
//                resizedFrame.Dispose();

//                // CRITICAL FIX: Safely update PictureBox on UI thread
//                if (PictureBoxPreview.InvokeRequired)
//                {
//                    PictureBoxPreview.Invoke(new Action(() =>
//                    {
//                        var oldImage = PictureBoxPreview.Image;
//                        PictureBoxPreview.Image = _currentFrameBitmap;
//                        oldImage?.Dispose();
//                    }));
//                }
//                else
//                {
//                    var oldImage = PictureBoxPreview.Image;
//                    PictureBoxPreview.Image = _currentFrameBitmap;
//                    oldImage?.Dispose();
//                }
//            }
//            catch (Exception ex)
//            {
//                // Log error but don't crash the application
//                System.Diagnostics.Debug.WriteLine($"ProcessFrame error: {ex.Message}");
//                // Don't show MessageBox here as it will interrupt the frame processing
//            }
//        }

//        private Rect? DetectLargestFace(Mat frame)
//        {
//            if (_faceNet == null) return null;

//            try
//            {
//                // CRITICAL FIX: Validate frame before processing
//                if (frame == null || frame.Empty() || frame.Width == 0 || frame.Height == 0)
//                    return null;

//                using (Mat blob = OpenCvSharp.Dnn.CvDnn.BlobFromImage(frame, 1.0,
//                    new OpenCvSharp.Size(300, 300),
//                    new Scalar(104, 177, 123), false, false))
//                {
//                    _faceNet.SetInput(blob);
//                    using (Mat detections = _faceNet.Forward())
//                    {
//                        Rect? largestFace = null;
//                        int maxArea = 0;

//                        for (int i = 0; i < detections.Size(2); i++)
//                        {
//                            float confidence = detections.At<float>(0, 0, i, 2);
//                            if (confidence > 0.5f)
//                            {
//                                int x1 = (int)(detections.At<float>(0, 0, i, 3) * frame.Width);
//                                int y1 = (int)(detections.At<float>(0, 0, i, 4) * frame.Height);
//                                int x2 = (int)(detections.At<float>(0, 0, i, 5) * frame.Width);
//                                int y2 = (int)(detections.At<float>(0, 0, i, 6) * frame.Height);

//                                // CRITICAL FIX: Validate coordinates
//                                if (x1 < 0 || y1 < 0 || x2 <= x1 || y2 <= y1 ||
//                                    x2 > frame.Width || y2 > frame.Height)
//                                    continue;

//                                Rect face = new Rect(x1, y1, x2 - x1, y2 - y1);
//                                int area = face.Width * face.Height;

//                                if (area > maxArea)
//                                {
//                                    maxArea = area;
//                                    largestFace = face;
//                                }
//                            }
//                        }

//                        return largestFace;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                System.Diagnostics.Debug.WriteLine($"DetectLargestFace error: {ex.Message}");
//                return null;
//            }
//        }

//        private async void CaptureBtn_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                if (_captureCount >= RequiredCaptures)
//                {
//                    StatusLbl.Text = $"Already captured {RequiredCaptures} images. Click Done.";
//                    StatusLbl.ForeColor = Color.Orange;
//                    return;
//                }

//                if (_currentFrameBitmap == null)
//                {
//                    StatusLbl.Text = "Camera not ready. Please wait.";
//                    StatusLbl.ForeColor = Color.Red;
//                    return;
//                }

//                // CRITICAL FIX: Read frame and resize to DISPLAY dimensions
//                Mat captureFrame = new Mat();
//                _camera.Read(captureFrame);

//                if (captureFrame.Empty())
//                {
//                    StatusLbl.Text = "Failed to capture frame.";
//                    StatusLbl.ForeColor = Color.Red;
//                    captureFrame.Dispose();
//                    return;
//                }

//                // Resize to display dimensions
//                Mat resizedCaptureFrame = new Mat();
//                Cv2.Resize(captureFrame, resizedCaptureFrame, new OpenCvSharp.Size(DISPLAY_WIDTH, DISPLAY_HEIGHT));
//                Cv2.Flip(resizedCaptureFrame, resizedCaptureFrame, FlipMode.Y);

//                // Check if face is properly aligned
//                Rect? detectedFace = DetectLargestFace(resizedCaptureFrame);

//                if (!detectedFace.HasValue)
//                {
//                    StatusLbl.Text = "❌ No face detected. Position yourself in the oval.";
//                    StatusLbl.ForeColor = Color.Red;
//                    MessageBox.Show(
//                        "❌ No face detected!\n\n" +
//                        "Please ensure:\n" +
//                        "• Your face is visible to the camera\n" +
//                        "• You are positioned in the oval guide\n" +
//                        "• There is adequate lighting",
//                        "No Face Detected",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Warning);
//                    captureFrame.Dispose();
//                    resizedCaptureFrame.Dispose();
//                    return;
//                }

//                if (!_faceGuide.IsFaceProperlyAligned(detectedFace.Value))
//                {
//                    var alignment = _faceGuide.CheckFaceAlignment(detectedFace.Value);
//                    string message = string.Empty;
//                    string detailMessage = string.Empty;

//                    switch (alignment)
//                    {
//                        case FaceGuideOverlay.FaceAlignment.TooClose:
//                            message = "⚠️ Move back - too close";
//                            detailMessage = "Your face is too close to the camera.\n\nPlease move back slightly until the oval guide turns GREEN.";
//                            break;
//                        case FaceGuideOverlay.FaceAlignment.TooFar:
//                            message = "⚠️ Move closer - too far";
//                            detailMessage = "Your face is too far from the camera.\n\nPlease move closer until the oval guide turns GREEN.";
//                            break;
//                        case FaceGuideOverlay.FaceAlignment.OffCenter:
//                            message = "⚠️ Center your face in the oval";
//                            detailMessage = "Your face is not centered.\n\nPlease adjust your position so your face is centered in the oval guide.";
//                            break;
//                        default:
//                            message = "⚠️ Align your face properly (wait for green)";
//                            detailMessage = "Please align your face properly.\n\nWait until the oval guide turns GREEN before capturing.";
//                            break;
//                    }

//                    StatusLbl.Text = message;
//                    StatusLbl.ForeColor = Color.Orange;

//                    MessageBox.Show(
//                        detailMessage,
//                        "Face Not Properly Aligned",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Information);

//                    captureFrame.Dispose();
//                    resizedCaptureFrame.Dispose();
//                    return;
//                }

//                // Disable button temporarily
//                CaptureBtn.Enabled = false;

//                // CRITICAL FIX: Generate embedding from the RESIZED frame (same dimensions as kiosk)
//                // Crop the face region from resized frame
//                Mat faceROI = new Mat(resizedCaptureFrame, detectedFace.Value);
//                float[] embedding = GenerateEmbedding(faceROI);

//                if (embedding != null)
//                {
//                    _capturedEmbeddings.Add(embedding);
//                    _captureCount++;

//                    // Save the resized frame (for consistency)
//                    string saveDir = GetSaveDirectory();
//                    string filePath = Path.Combine(saveDir, $"{_employeeName}_{_captureCount}.jpg");
//                    Cv2.ImWrite(filePath, resizedCaptureFrame);

//                    StatusLbl.Text = $"✓ {_captureCount}/{RequiredCaptures} images captured successfully";
//                    StatusLbl.ForeColor = Color.Green;

//                    // Progress feedback
//                    if (_captureCount == 5)
//                    {
//                        MessageBox.Show(
//                            "Great! You've captured 5 images.\n\n" +
//                            "Keep going! Try to vary:\n" +
//                            "• Your facial expression slightly\n" +
//                            "• Your head angle a bit\n" +
//                            "• Your distance (within the green zone)",
//                            "Progress Update",
//                            MessageBoxButtons.OK,
//                            MessageBoxIcon.Information);
//                    }
//                    else if (_captureCount == 10)
//                    {
//                        MessageBox.Show(
//                            "Halfway there! 10 images captured.\n\n" +
//                            "Continue with slight variations in:\n" +
//                            "• Expression\n" +
//                            "• Angle\n" +
//                            "• Position (stay in green zone)",
//                            "Progress Update",
//                            MessageBoxButtons.OK,
//                            MessageBoxIcon.Information);
//                    }
//                    else if (_captureCount == 15)
//                    {
//                        MessageBox.Show(
//                            "Almost done! 15 images captured.\n\n" +
//                            "Just 5 more to go!",
//                            "Progress Update",
//                            MessageBoxButtons.OK,
//                            MessageBoxIcon.Information);
//                    }
//                    else if (_captureCount == RequiredCaptures)
//                    {
//                        MessageBox.Show(
//                            "✅ All 20 images captured successfully!\n\n" +
//                            "Next steps:\n" +
//                            "1. Click 'Done' to calculate average embedding\n" +
//                            "2. Click 'Verify Embedding' to test recognition\n" +
//                            "3. If verification is successful, click 'Save to Database'",
//                            "Capture Complete",
//                            MessageBoxButtons.OK,
//                            MessageBoxIcon.Information);

//                        StatusLbl.Text = $"✅ All {RequiredCaptures} images captured! Click 'Done' to proceed.";
//                        StatusLbl.ForeColor = Color.LimeGreen;
//                    }
//                }
//                else
//                {
//                    StatusLbl.Text = $"❌ Failed to generate embedding for image {_captureCount + 1}";
//                    StatusLbl.ForeColor = Color.Red;

//                    MessageBox.Show(
//                        $"Failed to generate face embedding for capture.\n\n" +
//                        "Please try again.",
//                        "Embedding Generation Failed",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Error);
//                }

//                faceROI.Dispose();
//                captureFrame.Dispose();
//                resizedCaptureFrame.Dispose();

//                await Task.Delay(500);
//                CaptureBtn.Enabled = true;
//            }
//            catch (Exception ex)
//            {
//                StatusLbl.Text = "Error during capture: " + ex.Message;
//                StatusLbl.ForeColor = Color.Red;

//                MessageBox.Show(
//                    $"An error occurred during capture:\n\n{ex.Message}\n\n" +
//                    "Please try again.",
//                    "Capture Error",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);

//                CaptureBtn.Enabled = true;
//            }
//        }

//        private string GetSaveDirectory()
//        {
//            string baseDir = Path.Combine(
//                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
//                "FaceRegistration"
//            );

//            if (!Directory.Exists(baseDir))
//                Directory.CreateDirectory(baseDir);

//            string employeeDir = Path.Combine(baseDir, $"Employee_{_employeeID}_{_employeeName}");

//            if (!Directory.Exists(employeeDir))
//                Directory.CreateDirectory(employeeDir);

//            return employeeDir;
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

//                var inputs = new List<NamedOnnxValue>
//                {
//                    NamedOnnxValue.CreateFromTensor("input.1", inputTensor)
//                };

//                using (var results = _session.Run(inputs))
//                {
//                    var embedding = results.First().AsEnumerable<float>().ToArray();
//                    return embedding;
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Embedding generation failed: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                return null;
//            }
//        }

//        private void DoneBtn_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                if (_captureCount < RequiredCaptures)
//                {
//                    MessageBox.Show(
//                        $"Please capture all {RequiredCaptures} images before proceeding.\n\n" +
//                        $"Current progress: {_captureCount}/{RequiredCaptures}",
//                        "Incomplete Capture",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Warning);
//                    return;
//                }

//                if (_capturedEmbeddings.Count == 0)
//                {
//                    MessageBox.Show(
//                        "No valid embeddings captured. Please try again.",
//                        "No Embeddings",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Error);
//                    return;
//                }

//                _averageEmbedding = CalculateAverageEmbedding(_capturedEmbeddings);

//                StatusLbl.Text = "✅ Average embedding calculated successfully!";
//                StatusLbl.ForeColor = Color.Green;

//                MessageBox.Show(
//                    $"✅ Successfully processed {_capturedEmbeddings.Count} face embeddings!\n\n" +
//                    "Next step: Click 'Verify Embedding' to test recognition accuracy.",
//                    "Processing Complete",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Information);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    $"Error calculating average embedding:\n\n{ex.Message}",
//                    "Error",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);
//            }
//        }

//        private float[] CalculateAverageEmbedding(List<float[]> embeddings)
//        {
//            if (embeddings == null || embeddings.Count == 0)
//                return null;

//            int embeddingSize = embeddings[0].Length;
//            float[] average = new float[embeddingSize];

//            foreach (var embedding in embeddings)
//            {
//                for (int i = 0; i < embeddingSize; i++)
//                {
//                    average[i] += embedding[i];
//                }
//            }

//            for (int i = 0; i < embeddingSize; i++)
//            {
//                average[i] /= embeddings.Count;
//            }

//            // Normalize
//            float magnitude = 0;
//            for (int i = 0; i < embeddingSize; i++)
//            {
//                magnitude += average[i] * average[i];
//            }
//            magnitude = (float)Math.Sqrt(magnitude);

//            if (magnitude > 0)
//            {
//                for (int i = 0; i < embeddingSize; i++)
//                {
//                    average[i] /= magnitude;
//                }
//            }

//            return average;
//        }

//        private void VerifyEmbeddingBtn_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                if (_averageEmbedding == null)
//                {
//                    MessageBox.Show(
//                        "Please click 'Done' first to calculate the average embedding.",
//                        "Not Ready",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Warning);
//                    return;
//                }

//                if (_camera == null || !_camera.IsOpened())
//                {
//                    MessageBox.Show(
//                        "Camera not ready. Please wait.",
//                        "Camera Not Ready",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Warning);
//                    return;
//                }

//                // CRITICAL FIX: Capture and resize frame to DISPLAY dimensions for verification
//                Mat verifyFrame = new Mat();
//                _camera.Read(verifyFrame);

//                if (verifyFrame.Empty())
//                {
//                    MessageBox.Show("Failed to capture verification frame.", "Error",
//                        MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    verifyFrame.Dispose();
//                    return;
//                }

//                Mat resizedVerifyFrame = new Mat();
//                Cv2.Resize(verifyFrame, resizedVerifyFrame, new OpenCvSharp.Size(DISPLAY_WIDTH, DISPLAY_HEIGHT));
//                Cv2.Flip(resizedVerifyFrame, resizedVerifyFrame, FlipMode.Y);

//                Rect? detectedFace = DetectLargestFace(resizedVerifyFrame);

//                if (!detectedFace.HasValue)
//                {
//                    MessageBox.Show(
//                        "No face detected for verification.\n\n" +
//                        "Please position your face in the oval guide.",
//                        "No Face Detected",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Warning);
//                    verifyFrame.Dispose();
//                    resizedVerifyFrame.Dispose();
//                    return;
//                }

//                Mat faceROI = new Mat(resizedVerifyFrame, detectedFace.Value);
//                float[] verifyEmbedding = GenerateEmbedding(faceROI);

//                if (verifyEmbedding == null)
//                {
//                    MessageBox.Show(
//                        "Failed to generate embedding for verification.",
//                        "Verification Failed",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Error);
//                    faceROI.Dispose();
//                    verifyFrame.Dispose();
//                    resizedVerifyFrame.Dispose();
//                    return;
//                }

//                float similarity = CosineSimilarity(_averageEmbedding, verifyEmbedding);

//                SimilarityLbl.Text = $"Similarity Result: {similarity * 100:F2}%";

//                if (similarity >= 0.85f)
//                {
//                    _isVerified = true;
//                    StatusLbl.Text = $"✅ Verification successful! Similarity: {similarity * 100:F2}%";
//                    StatusLbl.ForeColor = Color.Green;
//                    ResultLbl.Text = "Result: ✅ PASSED - Ready to save!";
//                    ResultLbl.ForeColor = Color.Green;

//                    MessageBox.Show(
//                        $"✅ Face verification successful!\n\n" +
//                        $"Similarity score: {similarity * 100:F2}%\n" +
//                        $"Threshold: 85%\n\n" +
//                        "You can now save this face profile to the database.",
//                        "Verification Success",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Information);
//                }
//                else
//                {
//                    _isVerified = false;
//                    StatusLbl.Text = $"❌ Verification failed. Similarity: {similarity * 100:F2}%";
//                    StatusLbl.ForeColor = Color.Red;
//                    ResultLbl.Text = "Result: ❌ FAILED - Please retake";
//                    ResultLbl.ForeColor = Color.Red;

//                    MessageBox.Show(
//                        $"❌ Face verification failed!\n\n" +
//                        $"Similarity score: {similarity * 100:F2}%\n" +
//                        $"Required threshold: 85%\n\n" +
//                        "Please recapture your face images.",
//                        "Verification Failed",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Warning);
//                }

//                faceROI.Dispose();
//                verifyFrame.Dispose();
//                resizedVerifyFrame.Dispose();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    $"Error during verification:\n\n{ex.Message}",
//                    "Verification Error",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);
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

//        private void RetakeBtn_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                DialogResult result = MessageBox.Show(
//                    "Are you sure you want to retake all face captures?\n\n" +
//                    "This will delete all current captures and you'll need to start over.",
//                    "Confirm Retake",
//                    MessageBoxButtons.YesNo,
//                    MessageBoxIcon.Question);

//                if (result == DialogResult.Yes)
//                {
//                    _capturedEmbeddings.Clear();
//                    _averageEmbedding = null;
//                    _isVerified = false;
//                    _captureCount = 0;

//                    StatusLbl.Text = "0/20 images captured";
//                    StatusLbl.ForeColor = Color.Black;
//                    SimilarityLbl.Text = "Similarity Result:";
//                    SimilarityLbl.ForeColor = Color.Black;
//                    ResultLbl.Text = "Result:";
//                    ResultLbl.ForeColor = Color.Black;

//                    string saveDir = GetSaveDirectory();
//                    if (Directory.Exists(saveDir))
//                    {
//                        try
//                        {
//                            Directory.Delete(saveDir, true);
//                            Directory.CreateDirectory(saveDir);
//                        }
//                        catch (Exception ex)
//                        {
//                            MessageBox.Show(
//                                $"Warning: Could not delete some files:\n{ex.Message}",
//                                "File Cleanup Warning",
//                                MessageBoxButtons.OK,
//                                MessageBoxIcon.Warning);
//                        }
//                    }

//                    MessageBox.Show(
//                        "All captures cleared. You can now start capturing again.",
//                        "Retake Ready",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Information);
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    $"Error during retake:\n\n{ex.Message}",
//                    "Retake Error",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);
//            }
//        }

//        private void SaveDBBtn_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                if (!_isVerified)
//                {
//                    MessageBox.Show(
//                        "Please verify your face embedding first before saving to database.",
//                        "Not Verified",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Warning);
//                    return;
//                }

//                if (_averageEmbedding == null)
//                {
//                    MessageBox.Show(
//                        "No embedding available to save.",
//                        "No Data",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Error);
//                    return;
//                }

//                // Convert float array to byte array
//                FaceEmbeddingBytes = new byte[_averageEmbedding.Length * 4];
//                Buffer.BlockCopy(_averageEmbedding, 0, FaceEmbeddingBytes, 0, FaceEmbeddingBytes.Length);

//                // Save to database
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    // Step 1: Update FaceEmbedding
//                    string query1 = "UPDATE Employees SET FaceEmbedding = @embedding WHERE EmployeeID = @id";
//                    using (SqlCommand cmd1 = new SqlCommand(query1, conn))
//                    {
//                        cmd1.Parameters.Add(new SqlParameter("@embedding", SqlDbType.VarBinary, -1)
//                        {
//                            Value = FaceEmbeddingBytes
//                        });
//                        cmd1.Parameters.Add(new SqlParameter("@id", SqlDbType.Int)
//                        {
//                            Value = _employeeID
//                        });

//                        cmd1.ExecuteNonQuery();
//                    }

//                    // Step 2: Update FaceUpdatedAt separately
//                    string query2 = "UPDATE Employees SET FaceUpdatedAt = @updatedAt WHERE EmployeeID = @id";
//                    using (SqlCommand cmd2 = new SqlCommand(query2, conn))
//                    {
//                        cmd2.Parameters.Add(new SqlParameter("@updatedAt", SqlDbType.DateTime2)
//                        {
//                            Value = DateTime.Now
//                        });
//                        cmd2.Parameters.Add(new SqlParameter("@id", SqlDbType.Int)
//                        {
//                            Value = _employeeID
//                        });

//                        cmd2.ExecuteNonQuery();
//                    }
//                }

//                MessageBox.Show(
//                    $"✅ Face profile saved successfully!\n\n" +
//                    $"Employee: {_employeeName}\n" +
//                    $"Employee ID: {_employeeID}\n" +
//                    $"Updated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n\n" +
//                    "You can now use facial recognition for attendance.",
//                    "Success",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Information);

//                this.DialogResult = DialogResult.OK;
//                this.Close();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    $"Error saving to database:\n\n{ex.Message}\n\nStack Trace:\n{ex.StackTrace}",
//                    "Database Error",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);
//            }
//        }

//        private void StopCamera()
//        {
//            try
//            {
//                // CRITICAL FIX: Remove event handler FIRST to prevent new frames
//                Application.Idle -= ProcessFrame;

//                // Wait a moment for any in-progress frame processing to complete
//                System.Threading.Thread.Sleep(100);

//                // Dispose of camera
//                if (_camera != null)
//                {
//                    try
//                    {
//                        if (_camera.IsOpened())
//                            _camera.Release();
//                    }
//                    catch { }

//                    try
//                    {
//                        _camera.Dispose();
//                    }
//                    catch { }

//                    _camera = null;
//                }

//                // Dispose of frame
//                if (_frame != null)
//                {
//                    try
//                    {
//                        _frame.Dispose();
//                    }
//                    catch { }

//                    _frame = null;
//                }

//                // Dispose of current bitmap
//                if (_currentFrameBitmap != null)
//                {
//                    try
//                    {
//                        _currentFrameBitmap.Dispose();
//                    }
//                    catch { }

//                    _currentFrameBitmap = null;
//                }

//                // Clear PictureBox
//                if (PictureBoxPreview != null && PictureBoxPreview.Image != null)
//                {
//                    try
//                    {
//                        var oldImage = PictureBoxPreview.Image;
//                        PictureBoxPreview.Image = null;
//                        oldImage.Dispose();
//                    }
//                    catch { }
//                }
//            }
//            catch (Exception ex)
//            {
//                System.Diagnostics.Debug.WriteLine($"Error stopping camera: {ex.Message}");
//            }
//        }

//        private void RegisterFaceForm_FormClosing(object sender, FormClosingEventArgs e)
//        {
//            // CRITICAL FIX: Only allow closing if user explicitly closed the form
//            // OR if all captures are complete and saved successfully
//            if (e.CloseReason == CloseReason.UserClosing && this.DialogResult != DialogResult.OK)
//            {
//                // Check if user has unsaved work
//                if (_captureCount > 0 && _captureCount < RequiredCaptures)
//                {
//                    DialogResult result = MessageBox.Show(
//                        $"You have {_captureCount} unsaved captures.\n\n" +
//                        "Are you sure you want to close without completing the registration?",
//                        "Confirm Close",
//                        MessageBoxButtons.YesNo,
//                        MessageBoxIcon.Warning);

//                    if (result == DialogResult.No)
//                    {
//                        e.Cancel = true; // Cancel the close event
//                        return;
//                    }
//                }
//            }

//            // Clean up resources
//            StopCamera();
//            _session?.Dispose();
//            _faceNet?.Dispose();
//        }
//    }

//    public static class BitmapExtensions
//    {
//        public static byte[] ToByteArray(this Bitmap bitmap)
//        {
//            using (MemoryStream ms = new MemoryStream())
//            {
//                bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
//                return ms.ToArray();
//            }
//        }
//    }
//}



//working bago ausin ang fps kasi malag

//using OpenCvSharp;
//using OpenCvSharp.Extensions;
//using Microsoft.ML.OnnxRuntime;
//using Microsoft.ML.OnnxRuntime.Tensors;
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace Siticone_hrms
//{
//    public partial class RegisterFaceForm : Form
//    {
//        private VideoCapture _camera;
//        private Mat _frame;
//        private Bitmap _currentFrameBitmap;
//        private int _captureCount = 0;

//        // *** CHANGED FROM 20 TO 5 ***
//        private const int RequiredCaptures = 5;

//        private List<float[]> _capturedEmbeddings = new List<float[]>();
//        private float[] _averageEmbedding;
//        private bool _isVerified = false;

//        private InferenceSession _session;
//        private FaceGuideOverlay _faceGuide;
//        private OpenCvSharp.Dnn.Net _faceNet;

//        private readonly string _employeeName;
//        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;" +
//            @"AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;" +
//            @"Integrated Security=True;" +
//            @"Connect Timeout=30;" +
//            @"MultipleActiveResultSets=True;" +
//            @"Encrypt=False;";
//        private readonly int _employeeID;

//        // CRITICAL FIX: Match kiosk mode dimensions EXACTLY
//        private const int CAMERA_WIDTH = 680;
//        private const int CAMERA_HEIGHT = 480;
//        private const int DISPLAY_WIDTH = 680;
//        private const int DISPLAY_HEIGHT = 389;

//        // *** NEW: Quality validation thresholds ***
//        private const int MinimumCaptureQuality = 100; // Blur threshold
//        private const double MinBrightness = 50;
//        private const double MaxBrightness = 220;
//        private const int MinFaceSize = 100;

//        // *** NEW: Capture instructions for strategic variation ***
//        private readonly string[] CaptureInstructions = new string[]
//        {
//            "📸 Capture 1/5: Look straight ahead (neutral expression)",
//            "📸 Capture 2/5: Turn head slightly LEFT (~15°)",
//            "📸 Capture 3/5: Turn head slightly RIGHT (~15°)",
//            "📸 Capture 4/5: SMILE while looking straight",
//            "📸 Capture 5/5: Tilt head slightly UP or DOWN"
//        };

//        public byte[] FaceEmbeddingBytes { get; private set; }

//        public RegisterFaceForm(string employeeName, int employeeID)
//        {
//            InitializeComponent();
//            _employeeName = employeeName;
//            _employeeID = employeeID;
//        }

//        private void RegisterFaceForm_Load(object sender, EventArgs e)
//        {
//            try
//            {
//                Application.ThreadException += Application_ThreadException;

//                _camera = new VideoCapture(0);

//                if (!_camera.IsOpened())
//                {
//                    MessageBox.Show(
//                        "❌ Could not open camera!\n\nPlease check:\n" +
//                        "• Camera is connected\n" +
//                        "• Camera is not in use by another application\n" +
//                        "• Camera permissions are granted",
//                        "Camera Error",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Error);
//                    this.Close();
//                    return;
//                }

//                _camera.Set(VideoCaptureProperties.FrameWidth, CAMERA_WIDTH);
//                _camera.Set(VideoCaptureProperties.FrameHeight, CAMERA_HEIGHT);
//                _frame = new Mat();

//                _faceGuide = new FaceGuideOverlay(DISPLAY_WIDTH, DISPLAY_HEIGHT);

//                string modelDir = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release";
//                string modelFile = Path.Combine(modelDir, "res10_300x300_ssd_iter_140000_fp16.caffemodel");
//                string configFile = Path.Combine(modelDir, "deploy.prototxt");

//                if (!File.Exists(modelFile) || !File.Exists(configFile))
//                {
//                    MessageBox.Show(
//                        $"❌ Face detection model not found!\n\nExpected:\n{modelFile}\n{configFile}",
//                        "Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    this.Close();
//                    return;
//                }

//                _faceNet = OpenCvSharp.Dnn.CvDnn.ReadNetFromCaffe(configFile, modelFile);

//                string onnxPath = @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release\w600k_mbf.onnx";

//                if (!File.Exists(onnxPath))
//                {
//                    MessageBox.Show(
//                        $"❌ ONNX model not found!\n\nExpected:\n{onnxPath}",
//                        "Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    this.Close();
//                    return;
//                }

//                _session = new InferenceSession(onnxPath);

//                Application.Idle += ProcessFrame;

//                // *** UPDATED INSTRUCTIONS MESSAGE ***
//                MessageBox.Show(
//                    "📸 FACE REGISTRATION GUIDE (5 Images)\n\n" +
//                    "For best results, capture 5 images with variations:\n\n" +
//                    "1️⃣ Front-facing (neutral expression)\n" +
//                    "2️⃣ Slight left turn (~15°)\n" +
//                    "3️⃣ Slight right turn (~15°)\n" +
//                    "4️⃣ Smiling (front-facing)\n" +
//                    "5️⃣ Slight tilt up/down\n\n" +
//                    "✅ Each image must pass quality checks:\n" +
//                    "   • Green alignment (properly positioned)\n" +
//                    "   • Good lighting (not too dark/bright)\n" +
//                    "   • Sharp focus (not blurry)\n\n" +
//                    "This ensures reliable face recognition!",
//                    "Registration Instructions",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Information);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    $"Error initializing camera:\n\n{ex.Message}\n\n" +
//                    "The form will now close.",
//                    "Initialization Error",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);
//                this.Close();
//            }
//        }

//        private void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
//        {
//            System.Diagnostics.Debug.WriteLine($"Thread exception: {e.Exception.Message}");
//        }

//        private void ProcessFrame(object sender, EventArgs e)
//        {
//            if (_camera == null || !_camera.IsOpened()) return;

//            try
//            {
//                _camera.Read(_frame);
//                if (_frame.Empty()) return;

//                Mat resizedFrame = new Mat();
//                Cv2.Resize(_frame, resizedFrame, new OpenCvSharp.Size(DISPLAY_WIDTH, DISPLAY_HEIGHT));
//                Cv2.Flip(resizedFrame, resizedFrame, FlipMode.Y);

//                Rect? detectedFace = null;
//                try
//                {
//                    detectedFace = DetectLargestFace(resizedFrame);
//                }
//                catch
//                {
//                    detectedFace = null;
//                }

//                _faceGuide.DrawGuideWithDarkening(resizedFrame, detectedFace, showInstructions: true);

//                if (_currentFrameBitmap != null)
//                {
//                    var oldBitmap = _currentFrameBitmap;
//                    _currentFrameBitmap = null;
//                    oldBitmap.Dispose();
//                }

//                _currentFrameBitmap = BitmapConverter.ToBitmap(resizedFrame);
//                resizedFrame.Dispose();

//                if (PictureBoxPreview.InvokeRequired)
//                {
//                    PictureBoxPreview.Invoke(new Action(() =>
//                    {
//                        var oldImage = PictureBoxPreview.Image;
//                        PictureBoxPreview.Image = _currentFrameBitmap;
//                        oldImage?.Dispose();
//                    }));
//                }
//                else
//                {
//                    var oldImage = PictureBoxPreview.Image;
//                    PictureBoxPreview.Image = _currentFrameBitmap;
//                    oldImage?.Dispose();
//                }
//            }
//            catch (Exception ex)
//            {
//                System.Diagnostics.Debug.WriteLine($"ProcessFrame error: {ex.Message}");
//            }
//        }

//        private Rect? DetectLargestFace(Mat frame)
//        {
//            if (_faceNet == null) return null;

//            try
//            {
//                if (frame == null || frame.Empty() || frame.Width == 0 || frame.Height == 0)
//                    return null;

//                using (Mat blob = OpenCvSharp.Dnn.CvDnn.BlobFromImage(frame, 1.0,
//                    new OpenCvSharp.Size(300, 300),
//                    new Scalar(104, 177, 123), false, false))
//                {
//                    _faceNet.SetInput(blob);
//                    using (Mat detections = _faceNet.Forward())
//                    {
//                        Rect? largestFace = null;
//                        int maxArea = 0;

//                        for (int i = 0; i < detections.Size(2); i++)
//                        {
//                            float confidence = detections.At<float>(0, 0, i, 2);
//                            if (confidence > 0.5f)
//                            {
//                                int x1 = (int)(detections.At<float>(0, 0, i, 3) * frame.Width);
//                                int y1 = (int)(detections.At<float>(0, 0, i, 4) * frame.Height);
//                                int x2 = (int)(detections.At<float>(0, 0, i, 5) * frame.Width);
//                                int y2 = (int)(detections.At<float>(0, 0, i, 6) * frame.Height);

//                                if (x1 < 0 || y1 < 0 || x2 <= x1 || y2 <= y1 ||
//                                    x2 > frame.Width || y2 > frame.Height)
//                                    continue;

//                                Rect face = new Rect(x1, y1, x2 - x1, y2 - y1);
//                                int area = face.Width * face.Height;

//                                if (area > maxArea)
//                                {
//                                    maxArea = area;
//                                    largestFace = face;
//                                }
//                            }
//                        }

//                        return largestFace;
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                System.Diagnostics.Debug.WriteLine($"DetectLargestFace error: {ex.Message}");
//                return null;
//            }
//        }

//        // *** NEW: Quality validation method ***
//        private (bool isValid, string message) ValidateCaptureQuality(Mat faceImage, Rect faceRect)
//        {
//            try
//            {
//                // 1. Check face size
//                if (faceRect.Width < MinFaceSize || faceRect.Height < MinFaceSize)
//                {
//                    return (false, "⚠️ Face too small - please move closer to camera");
//                }

//                // 2. Check brightness
//                Scalar meanBrightness = Cv2.Mean(faceImage);
//                double avgBrightness = (meanBrightness[0] + meanBrightness[1] + meanBrightness[2]) / 3;

//                if (avgBrightness < MinBrightness)
//                {
//                    return (false, "⚠️ Image too dark - please improve lighting");
//                }
//                if (avgBrightness > MaxBrightness)
//                {
//                    return (false, "⚠️ Image too bright - please reduce direct light");
//                }

//                // 3. Check blur using Laplacian variance
//                using (Mat gray = new Mat())
//                using (Mat laplacian = new Mat())
//                {
//                    Cv2.CvtColor(faceImage, gray, ColorConversionCodes.BGR2GRAY);
//                    Cv2.Laplacian(gray, laplacian, MatType.CV_64F);

//                    Cv2.MeanStdDev(laplacian, out Scalar mean, out Scalar stddev);
//                    double variance = stddev[0] * stddev[0];

//                    if (variance < MinimumCaptureQuality)
//                    {
//                        return (false, "⚠️ Image is blurry - please hold still and refocus");
//                    }
//                }

//                return (true, "✅ Quality check passed");
//            }
//            catch (Exception ex)
//            {
//                return (false, $"❌ Quality check failed: {ex.Message}");
//            }
//        }

//        private async void CaptureBtn_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                if (_captureCount >= RequiredCaptures)
//                {
//                    StatusLbl.Text = $"Already captured {RequiredCaptures} images. Click Done.";
//                    StatusLbl.ForeColor = Color.Orange;
//                    return;
//                }

//                if (_currentFrameBitmap == null)
//                {
//                    StatusLbl.Text = "Camera not ready. Please wait.";
//                    StatusLbl.ForeColor = Color.Red;
//                    return;
//                }

//                Mat captureFrame = new Mat();
//                _camera.Read(captureFrame);

//                if (captureFrame.Empty())
//                {
//                    StatusLbl.Text = "Failed to capture frame.";
//                    StatusLbl.ForeColor = Color.Red;
//                    captureFrame.Dispose();
//                    return;
//                }

//                Mat resizedCaptureFrame = new Mat();
//                Cv2.Resize(captureFrame, resizedCaptureFrame, new OpenCvSharp.Size(DISPLAY_WIDTH, DISPLAY_HEIGHT));
//                Cv2.Flip(resizedCaptureFrame, resizedCaptureFrame, FlipMode.Y);

//                Rect? detectedFace = DetectLargestFace(resizedCaptureFrame);

//                if (!detectedFace.HasValue)
//                {
//                    StatusLbl.Text = "❌ No face detected. Position yourself in the oval.";
//                    StatusLbl.ForeColor = Color.Red;
//                    MessageBox.Show(
//                        "❌ No face detected!\n\n" +
//                        "Please ensure:\n" +
//                        "• Your face is visible to the camera\n" +
//                        "• You are positioned in the oval guide\n" +
//                        "• There is adequate lighting",
//                        "No Face Detected",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Warning);
//                    captureFrame.Dispose();
//                    resizedCaptureFrame.Dispose();
//                    return;
//                }

//                if (!_faceGuide.IsFaceProperlyAligned(detectedFace.Value))
//                {
//                    var alignment = _faceGuide.CheckFaceAlignment(detectedFace.Value);
//                    string message = GetAlignmentMessage(alignment);

//                    StatusLbl.Text = message;
//                    StatusLbl.ForeColor = Color.Orange;

//                    MessageBox.Show(
//                        $"{message}\n\nWait until the oval guide turns GREEN before capturing.",
//                        "Face Not Properly Aligned",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Information);

//                    captureFrame.Dispose();
//                    resizedCaptureFrame.Dispose();
//                    return;
//                }

//                // *** NEW: Quality validation ***
//                Mat faceROI = new Mat(resizedCaptureFrame, detectedFace.Value);
//                var (isValid, qualityMessage) = ValidateCaptureQuality(faceROI, detectedFace.Value);

//                if (!isValid)
//                {
//                    StatusLbl.Text = qualityMessage;
//                    StatusLbl.ForeColor = Color.Orange;

//                    MessageBox.Show(
//                        $"{qualityMessage}\n\nPlease adjust and try again.",
//                        "Quality Check Failed",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Warning);

//                    faceROI.Dispose();
//                    captureFrame.Dispose();
//                    resizedCaptureFrame.Dispose();
//                    return;
//                }

//                CaptureBtn.Enabled = false;

//                float[] embedding = GenerateEmbedding(faceROI);

//                if (embedding != null)
//                {
//                    _capturedEmbeddings.Add(embedding);
//                    _captureCount++;

//                    string saveDir = GetSaveDirectory();
//                    string filePath = Path.Combine(saveDir, $"{_employeeName}_{_captureCount}.jpg");
//                    Cv2.ImWrite(filePath, resizedCaptureFrame);

//                    // *** UPDATED: Show next instruction ***
//                    if (_captureCount < RequiredCaptures)
//                    {
//                        StatusLbl.Text = $"✓ {_captureCount}/{RequiredCaptures} captured | {CaptureInstructions[_captureCount]}";
//                    }
//                    else
//                    {
//                        StatusLbl.Text = $"✅ All {RequiredCaptures} images captured! Click 'Done' to proceed.";
//                    }
//                    StatusLbl.ForeColor = Color.Green;

//                    // *** UPDATED: Strategic guidance messages ***
//                    if (_captureCount < RequiredCaptures)
//                    {
//                        MessageBox.Show(
//                            $"✅ Image {_captureCount} captured successfully!\n\n" +
//                            $"Next: {CaptureInstructions[_captureCount]}\n\n" +
//                            "This variation helps improve recognition accuracy.",
//                            "Capture Success",
//                            MessageBoxButtons.OK,
//                            MessageBoxIcon.Information);
//                    }
//                    else
//                    {
//                        // *** AUTO-CALCULATE AVERAGE EMBEDDING AFTER 5TH CAPTURE ***
//                        _averageEmbedding = CalculateAverageEmbedding(_capturedEmbeddings);

//                        MessageBox.Show(
//                            "✅ All 5 high-quality images captured!\n\n" +
//                            "✓ Average embedding calculated automatically\n\n" +
//                            "Next steps:\n" +
//                            "1. Click 'Verify Embedding' to test recognition\n" +
//                            "2. If verification succeeds, click 'Save to Database'",
//                            "Capture Complete",
//                            MessageBoxButtons.OK,
//                            MessageBoxIcon.Information);
//                    }
//                }
//                else
//                {
//                    StatusLbl.Text = $"❌ Failed to generate embedding";
//                    StatusLbl.ForeColor = Color.Red;

//                    MessageBox.Show(
//                        "Failed to generate face embedding.\n\nPlease try again.",
//                        "Embedding Generation Failed",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Error);
//                }

//                faceROI.Dispose();
//                captureFrame.Dispose();
//                resizedCaptureFrame.Dispose();

//                await Task.Delay(500);
//                CaptureBtn.Enabled = true;
//            }
//            catch (Exception ex)
//            {
//                StatusLbl.Text = "Error during capture: " + ex.Message;
//                StatusLbl.ForeColor = Color.Red;

//                MessageBox.Show(
//                    $"An error occurred during capture:\n\n{ex.Message}\n\n" +
//                    "Please try again.",
//                    "Capture Error",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);

//                CaptureBtn.Enabled = true;
//            }
//        }

//        // *** NEW: Helper method for alignment messages ***
//        private string GetAlignmentMessage(FaceGuideOverlay.FaceAlignment alignment)
//        {
//            switch (alignment)
//            {
//                case FaceGuideOverlay.FaceAlignment.TooClose:
//                    return "⚠️ Move back - you're too close";
//                case FaceGuideOverlay.FaceAlignment.TooFar:
//                    return "⚠️ Move closer - you're too far";
//                case FaceGuideOverlay.FaceAlignment.OffCenter:
//                    return "⚠️ Center your face in the oval";
//                default:
//                    return "⚠️ Align face properly (wait for green)";
//            }
//        }

//        private string GetSaveDirectory()
//        {
//            string baseDir = Path.Combine(
//                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
//                "FaceRegistration"
//            );

//            if (!Directory.Exists(baseDir))
//                Directory.CreateDirectory(baseDir);

//            string employeeDir = Path.Combine(baseDir, $"Employee_{_employeeID}_{_employeeName}");

//            if (!Directory.Exists(employeeDir))
//                Directory.CreateDirectory(employeeDir);

//            return employeeDir;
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
//                        blob[index++] = color[2] / 255.0f;
//                        blob[index++] = color[1] / 255.0f;
//                        blob[index++] = color[0] / 255.0f;
//                    }
//                }

//                var inputTensor = new DenseTensor<float>(blob, new[] { 1, 3, 112, 112 });

//                var inputs = new List<NamedOnnxValue>
//                {
//                    NamedOnnxValue.CreateFromTensor("input.1", inputTensor)
//                };

//                using (var results = _session.Run(inputs))
//                {
//                    var embedding = results.First().AsEnumerable<float>().ToArray();
//                    return embedding;
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Embedding generation failed: {ex.Message}", "Error",
//                    MessageBoxButtons.OK, MessageBoxIcon.Error);
//                return null;
//            }
//        }

//        // *** DONE BUTTON REMOVED - Average embedding now calculated automatically after 5th capture ***

//        private float[] CalculateAverageEmbedding(List<float[]> embeddings)
//        {
//            if (embeddings == null || embeddings.Count == 0)
//                return null;

//            int embeddingSize = embeddings[0].Length;
//            float[] average = new float[embeddingSize];

//            foreach (var embedding in embeddings)
//            {
//                for (int i = 0; i < embeddingSize; i++)
//                {
//                    average[i] += embedding[i];
//                }
//            }

//            for (int i = 0; i < embeddingSize; i++)
//            {
//                average[i] /= embeddings.Count;
//            }

//            // Normalize
//            float magnitude = 0;
//            for (int i = 0; i < embeddingSize; i++)
//            {
//                magnitude += average[i] * average[i];
//            }
//            magnitude = (float)Math.Sqrt(magnitude);

//            if (magnitude > 0)
//            {
//                for (int i = 0; i < embeddingSize; i++)
//                {
//                    average[i] /= magnitude;
//                }
//            }

//            return average;
//        }

//        private void VerifyEmbeddingBtn_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                if (_averageEmbedding == null)
//                {
//                    MessageBox.Show(
//                        "Please capture all 5 images first.\n\n" +
//                        "The average embedding will be calculated automatically after the 5th capture.",
//                        "Not Ready",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Warning);
//                    return;
//                }

//                if (_camera == null || !_camera.IsOpened())
//                {
//                    MessageBox.Show(
//                        "Camera not ready. Please wait.",
//                        "Camera Not Ready",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Warning);
//                    return;
//                }

//                Mat verifyFrame = new Mat();
//                _camera.Read(verifyFrame);

//                if (verifyFrame.Empty())
//                {
//                    MessageBox.Show("Failed to capture verification frame.", "Error",
//                        MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    verifyFrame.Dispose();
//                    return;
//                }

//                Mat resizedVerifyFrame = new Mat();
//                Cv2.Resize(verifyFrame, resizedVerifyFrame, new OpenCvSharp.Size(DISPLAY_WIDTH, DISPLAY_HEIGHT));
//                Cv2.Flip(resizedVerifyFrame, resizedVerifyFrame, FlipMode.Y);

//                Rect? detectedFace = DetectLargestFace(resizedVerifyFrame);

//                if (!detectedFace.HasValue)
//                {
//                    MessageBox.Show(
//                        "No face detected for verification.\n\n" +
//                        "Please position your face in the oval guide.",
//                        "No Face Detected",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Warning);
//                    verifyFrame.Dispose();
//                    resizedVerifyFrame.Dispose();
//                    return;
//                }

//                Mat faceROI = new Mat(resizedVerifyFrame, detectedFace.Value);
//                float[] verifyEmbedding = GenerateEmbedding(faceROI);

//                if (verifyEmbedding == null)
//                {
//                    MessageBox.Show(
//                        "Failed to generate embedding for verification.",
//                        "Verification Failed",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Error);
//                    faceROI.Dispose();
//                    verifyFrame.Dispose();
//                    resizedVerifyFrame.Dispose();
//                    return;
//                }

//                float similarity = CosineSimilarity(_averageEmbedding, verifyEmbedding);

//                SimilarityLbl.Text = $"Similarity Result: {similarity * 100:F2}%";

//                if (similarity >= 0.85f)
//                {
//                    _isVerified = true;
//                    StatusLbl.Text = $"✅ Verification successful! Similarity: {similarity * 100:F2}%";
//                    StatusLbl.ForeColor = Color.Green;
//                    ResultLbl.Text = "Result: ✅ PASSED - Ready to save!";
//                    ResultLbl.ForeColor = Color.Green;

//                    MessageBox.Show(
//                        $"✅ Face verification successful!\n\n" +
//                        $"Similarity score: {similarity * 100:F2}%\n" +
//                        $"Threshold: 85%\n\n" +
//                        "You can now save this face profile to the database.",
//                        "Verification Success",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Information);
//                }
//                else
//                {
//                    _isVerified = false;
//                    StatusLbl.Text = $"❌ Verification failed. Similarity: {similarity * 100:F2}%";
//                    StatusLbl.ForeColor = Color.Red;
//                    ResultLbl.Text = "Result: ❌ FAILED - Please retake";
//                    ResultLbl.ForeColor = Color.Red;

//                    MessageBox.Show(
//                        $"❌ Face verification failed!\n\n" +
//                        $"Similarity score: {similarity * 100:F2}%\n" +
//                        $"Required threshold: 85%\n\n" +
//                        "Please recapture your face images.",
//                        "Verification Failed",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Warning);
//                }

//                faceROI.Dispose();
//                verifyFrame.Dispose();
//                resizedVerifyFrame.Dispose();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    $"Error during verification:\n\n{ex.Message}",
//                    "Verification Error",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);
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

//        private void RetakeBtn_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                DialogResult result = MessageBox.Show(
//                    "Are you sure you want to retake all face captures?\n\n" +
//                    "This will delete all current captures and you'll need to start over.",
//                    "Confirm Retake",
//                    MessageBoxButtons.YesNo,
//                    MessageBoxIcon.Question);

//                if (result == DialogResult.Yes)
//                {
//                    _capturedEmbeddings.Clear();
//                    _averageEmbedding = null;
//                    _isVerified = false;
//                    _captureCount = 0;

//                    StatusLbl.Text = "0/5 images captured";
//                    StatusLbl.ForeColor = Color.Black;
//                    SimilarityLbl.Text = "Similarity Result:";
//                    SimilarityLbl.ForeColor = Color.Black;
//                    ResultLbl.Text = "Result:";
//                    ResultLbl.ForeColor = Color.Black;

//                    string saveDir = GetSaveDirectory();
//                    if (Directory.Exists(saveDir))
//                    {
//                        try
//                        {
//                            Directory.Delete(saveDir, true);
//                            Directory.CreateDirectory(saveDir);
//                        }
//                        catch (Exception ex)
//                        {
//                            MessageBox.Show(
//                                $"Warning: Could not delete some files:\n{ex.Message}",
//                                "File Cleanup Warning",
//                                MessageBoxButtons.OK,
//                                MessageBoxIcon.Warning);
//                        }
//                    }

//                    MessageBox.Show(
//                        "All captures cleared. You can now start capturing again.",
//                        "Retake Ready",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Information);
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    $"Error during retake:\n\n{ex.Message}",
//                    "Retake Error",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);
//            }
//        }

//        private void SaveDBBtn_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                if (!_isVerified)
//                {
//                    MessageBox.Show(
//                        "Please verify your face embedding first before saving to database.",
//                        "Not Verified",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Warning);
//                    return;
//                }

//                if (_averageEmbedding == null)
//                {
//                    MessageBox.Show(
//                        "No embedding available to save.",
//                        "No Data",
//                        MessageBoxButtons.OK,
//                        MessageBoxIcon.Error);
//                    return;
//                }

//                FaceEmbeddingBytes = new byte[_averageEmbedding.Length * 4];
//                Buffer.BlockCopy(_averageEmbedding, 0, FaceEmbeddingBytes, 0, FaceEmbeddingBytes.Length);

//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    string query1 = "UPDATE Employees SET FaceEmbedding = @embedding WHERE EmployeeID = @id";
//                    using (SqlCommand cmd1 = new SqlCommand(query1, conn))
//                    {
//                        cmd1.Parameters.Add(new SqlParameter("@embedding", SqlDbType.VarBinary, -1)
//                        {
//                            Value = FaceEmbeddingBytes
//                        });
//                        cmd1.Parameters.Add(new SqlParameter("@id", SqlDbType.Int)
//                        {
//                            Value = _employeeID
//                        });

//                        cmd1.ExecuteNonQuery();
//                    }

//                    string query2 = "UPDATE Employees SET FaceUpdatedAt = @updatedAt WHERE EmployeeID = @id";
//                    using (SqlCommand cmd2 = new SqlCommand(query2, conn))
//                    {
//                        cmd2.Parameters.Add(new SqlParameter("@updatedAt", SqlDbType.DateTime2)
//                        {
//                            Value = DateTime.Now
//                        });
//                        cmd2.Parameters.Add(new SqlParameter("@id", SqlDbType.Int)
//                        {
//                            Value = _employeeID
//                        });

//                        cmd2.ExecuteNonQuery();
//                    }
//                }

//                MessageBox.Show(
//                    $"✅ Face profile saved successfully!\n\n" +
//                    $"Employee: {_employeeName}\n" +
//                    $"Employee ID: {_employeeID}\n" +
//                    $"Updated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n\n" +
//                    "You can now use facial recognition for attendance.",
//                    "Success",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Information);

//                this.DialogResult = DialogResult.OK;
//                this.Close();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    $"Error saving to database:\n\n{ex.Message}\n\nStack Trace:\n{ex.StackTrace}",
//                    "Database Error",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);
//            }
//        }

//        private void StopCamera()
//        {
//            try
//            {
//                Application.Idle -= ProcessFrame;
//                System.Threading.Thread.Sleep(100);

//                if (_camera != null)
//                {
//                    try
//                    {
//                        if (_camera.IsOpened())
//                            _camera.Release();
//                    }
//                    catch { }

//                    try
//                    {
//                        _camera.Dispose();
//                    }
//                    catch { }

//                    _camera = null;
//                }

//                if (_frame != null)
//                {
//                    try
//                    {
//                        _frame.Dispose();
//                    }
//                    catch { }

//                    _frame = null;
//                }

//                if (_currentFrameBitmap != null)
//                {
//                    try
//                    {
//                        _currentFrameBitmap.Dispose();
//                    }
//                    catch { }

//                    _currentFrameBitmap = null;
//                }

//                if (PictureBoxPreview != null && PictureBoxPreview.Image != null)
//                {
//                    try
//                    {
//                        var oldImage = PictureBoxPreview.Image;
//                        PictureBoxPreview.Image = null;
//                        oldImage.Dispose();
//                    }
//                    catch { }
//                }
//            }
//            catch (Exception ex)
//            {
//                System.Diagnostics.Debug.WriteLine($"Error stopping camera: {ex.Message}");
//            }
//        }

//        private void RegisterFaceForm_FormClosing(object sender, FormClosingEventArgs e)
//        {
//            if (e.CloseReason == CloseReason.UserClosing && this.DialogResult != DialogResult.OK)
//            {
//                if (_captureCount > 0 && _captureCount < RequiredCaptures)
//                {
//                    DialogResult result = MessageBox.Show(
//                        $"You have {_captureCount} unsaved captures.\n\n" +
//                        "Are you sure you want to close without completing the registration?",
//                        "Confirm Close",
//                        MessageBoxButtons.YesNo,
//                        MessageBoxIcon.Warning);

//                    if (result == DialogResult.No)
//                    {
//                        e.Cancel = true;
//                        return;
//                    }
//                }
//            }

//            StopCamera();
//            _session?.Dispose();
//            _faceNet?.Dispose();
//        }
//    }

//    public static class BitmapExtensions
//    {
//        public static byte[] ToByteArray(this Bitmap bitmap)
//        {
//            using (MemoryStream ms = new MemoryStream())
//            {
//                bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
//                return ms.ToArray();
//            }
//        }
//    }
//}

using OpenCvSharp;
using OpenCvSharp.Extensions;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Siticone_hrms
{
    public partial class RegisterFaceForm : Form
    {
        // ======================================================================
        // FIELDS
        // ======================================================================

        // ── Camera (background task, mirrors kiosk architecture) ──────────────
        private VideoCapture _camera;
        private volatile bool _isCameraRunning = false;
        private Task _cameraTask;
        private CancellationTokenSource _cameraCts;
        private readonly object _captureLock = new object();

        // ── Frame-rate control (matches kiosk: 25 FPS target) ─────────────────
        private const int TARGET_FPS = 25;
        private const int TARGET_FRAME_MS = 1000 / TARGET_FPS;   // 40 ms
        private const int FACE_DETECT_EVERY_N = 8;                  // ~3 detections/sec

        // ── Non-blocking face detection (same pattern as kiosk) ───────────────
        private volatile bool _detectionPending = false;
        private Rect? _lastDetectedFace = null;
        private readonly object _detectionLock = new object();

        // ── Camera / display dimensions ───────────────────────────────────────
        private const int CAMERA_WIDTH = 680;
        private const int CAMERA_HEIGHT = 480;
        private const int DISPLAY_WIDTH = 680;
        private const int DISPLAY_HEIGHT = 389;

        // ── Capture state ─────────────────────────────────────────────────────
        private int _captureCount = 0;
        private const int RequiredCaptures = 5;
        private List<float[]> _capturedEmbeddings = new List<float[]>();
        private float[] _averageEmbedding;
        private bool _isVerified = false;

        // ── ML models ─────────────────────────────────────────────────────────
        private InferenceSession _session;
        private FaceGuideOverlay _faceGuide;
        private OpenCvSharp.Dnn.Net _faceNet;

        // ── Misc ──────────────────────────────────────────────────────────────
        private readonly string _employeeName;
        private readonly int _employeeID;

        private string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;" +
            @"AttachDbFilename=C:\Users\AdminPc\OneDrive\Documents\db-HRMS.mdf;" +
            @"Integrated Security=True;Connect Timeout=30;" +
            @"MultipleActiveResultSets=True;Encrypt=False;";

        // ── Quality thresholds ────────────────────────────────────────────────
        private const int MinimumCaptureQuality = 100;
        private const double MinBrightness = 50;
        private const double MaxBrightness = 220;
        private const int MinFaceSize = 100;

        // ── Capture instructions ──────────────────────────────────────────────
        private readonly string[] CaptureInstructions = new[]
        {
            "📸 Capture 1/5: Look straight ahead (neutral expression)",
            "📸 Capture 2/5: Turn head slightly LEFT (~15°)",
            "📸 Capture 3/5: Turn head slightly RIGHT (~15°)",
            "📸 Capture 4/5: SMILE while looking straight",
            "📸 Capture 5/5: Tilt head slightly UP or DOWN"
        };

        public byte[] FaceEmbeddingBytes { get; private set; }

        // ======================================================================
        // CONSTRUCTOR
        // ======================================================================
        public RegisterFaceForm(string employeeName, int employeeID)
        {
            InitializeComponent();
            _employeeName = employeeName;
            _employeeID = employeeID;
        }

        // ======================================================================
        // FORM LOAD
        // ======================================================================
        private void RegisterFaceForm_Load(object sender, EventArgs e)
        {
            try
            {
                string modelDir =
                    @"C:\Users\AdminPc\C# Projects\Siticone_hrms - Main\Siticone_hrms\bin\x64\Release";

                string modelFile = Path.Combine(modelDir, "res10_300x300_ssd_iter_140000_fp16.caffemodel");
                string configFile = Path.Combine(modelDir, "deploy.prototxt");
                string onnxPath = Path.Combine(modelDir, "w600k_mbf.onnx");

                if (!File.Exists(modelFile) || !File.Exists(configFile))
                {
                    MessageBox.Show(
                        $"❌ Face detection model not found!\n\nExpected:\n{modelFile}\n{configFile}",
                        "Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close(); return;
                }
                if (!File.Exists(onnxPath))
                {
                    MessageBox.Show(
                        $"❌ ONNX model not found!\n\nExpected:\n{onnxPath}",
                        "Model Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close(); return;
                }

                _faceNet = OpenCvSharp.Dnn.CvDnn.ReadNetFromCaffe(configFile, modelFile);
                _session = new InferenceSession(onnxPath);
                _faceGuide = new FaceGuideOverlay(DISPLAY_WIDTH, DISPLAY_HEIGHT);

                StartCamera();

                MessageBox.Show(
                    "📸 FACE REGISTRATION GUIDE (5 Images)\n\n" +
                    "For best results, capture 5 images with variations:\n\n" +
                    "1️⃣ Front-facing (neutral expression)\n" +
                    "2️⃣ Slight left turn (~15°)\n" +
                    "3️⃣ Slight right turn (~15°)\n" +
                    "4️⃣ Smiling (front-facing)\n" +
                    "5️⃣ Slight tilt up/down\n\n" +
                    "✅ Each image must pass quality checks:\n" +
                    "   • Green alignment (properly positioned)\n" +
                    "   • Good lighting (not too dark/bright)\n" +
                    "   • Sharp focus (not blurry)\n\n" +
                    "This ensures reliable face recognition!",
                    "Registration Instructions",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error initialising camera:\n\n{ex.Message}\n\nThe form will now close.",
                    "Initialisation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        // ======================================================================
        // CAMERA — START / STOP
        // ======================================================================
        private void StartCamera()
        {
            StopCamera();

            _camera = new VideoCapture(0);
            if (!_camera.IsOpened())
            {
                MessageBox.Show(
                    "❌ Could not open camera!\n\nPlease check:\n" +
                    "• Camera is connected\n" +
                    "• Camera is not in use by another application\n" +
                    "• Camera permissions are granted",
                    "Camera Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close(); return;
            }

            _camera.Set(VideoCaptureProperties.FrameWidth, CAMERA_WIDTH);
            _camera.Set(VideoCaptureProperties.FrameHeight, CAMERA_HEIGHT);
            _camera.Set(VideoCaptureProperties.Fps, 30);

            _isCameraRunning = true;
            _cameraCts = new CancellationTokenSource();
            var token = _cameraCts.Token;
            _cameraTask = Task.Run(() => CameraLoop(token), token);
        }

        private void StopCamera()
        {
            try
            {
                _isCameraRunning = false;
                _cameraCts?.Cancel();

                if (_cameraTask != null && !_cameraTask.IsCompleted)
                    _cameraTask.Wait(1500);

                lock (_captureLock)
                {
                    if (_camera != null)
                    {
                        try { if (_camera.IsOpened()) _camera.Release(); _camera.Dispose(); }
                        catch { }
                        finally { _camera = null; }
                    }
                }

                if (PictureBoxPreview != null && !PictureBoxPreview.IsDisposed)
                {
                    void ClearPreview()
                    {
                        var old = PictureBoxPreview.Image;
                        PictureBoxPreview.Image = null;
                        old?.Dispose();
                    }
                    if (PictureBoxPreview.InvokeRequired)
                        try { PictureBoxPreview.Invoke((Action)ClearPreview); } catch { }
                    else
                        ClearPreview();
                }

                _cameraCts?.Dispose();
                _cameraCts = null;
                _cameraTask = null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"StopCamera: {ex.Message}");
            }
        }

        // ======================================================================
        // CAMERA LOOP  — high-FPS, non-blocking  (mirrors kiosk CameraLoop)
        // ======================================================================
        private void CameraLoop(CancellationToken token)
        {
            // Pre-allocate Mats once — reuse every frame to avoid GC pressure
            var frame = new Mat();
            var resizedFrame = new Mat();
            var displayFrame = new Mat();

            int frameCounter = 0;
            var nextFrameAt = DateTime.UtcNow;

            try
            {
                while (!token.IsCancellationRequested && _isCameraRunning)
                {
                    // ── 1. Read from camera ───────────────────────────────────
                    bool success;
                    lock (_captureLock)
                    {
                        if (_camera == null || !_camera.IsOpened())
                        { Thread.Sleep(50); continue; }
                        success = _camera.Read(frame);
                    }

                    if (!success || frame.Empty()) { Thread.Sleep(5); continue; }

                    // ── 2. Mirror + resize ────────────────────────────────────
                    Cv2.Flip(frame, frame, FlipMode.Y);
                    Cv2.Resize(frame, resizedFrame, new OpenCvSharp.Size(DISPLAY_WIDTH, DISPLAY_HEIGHT));

                    frameCounter++;

                    // ── 3. Kick off async face detection every N frames ───────
                    // Runs on the thread pool — camera loop continues immediately.
                    if (frameCounter % FACE_DETECT_EVERY_N == 0 && !_detectionPending)
                    {
                        _detectionPending = true;
                        var frameForDetect = resizedFrame.Clone();

                        Task.Run(() =>
                        {
                            try
                            {
                                Rect? face = DetectLargestFaceSafe(frameForDetect);
                                lock (_detectionLock)
                                    _lastDetectedFace = face;
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Debug.WriteLine("[Detection] " + ex.Message);
                            }
                            finally
                            {
                                frameForDetect.Dispose();
                                _detectionPending = false;
                            }
                        });
                    }

                    // ── 4. Overlay guide on a copy ────────────────────────────
                    Rect? latestFace;
                    lock (_detectionLock) latestFace = _lastDetectedFace;

                    resizedFrame.CopyTo(displayFrame);

                    try
                    {
                        _faceGuide?.DrawGuideWithDarkening(displayFrame, latestFace, showInstructions: true);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("FaceGuide: " + ex.Message);
                    }

                    // ── 5. Push to UI via BeginInvoke (non-blocking) ──────────
                    DisplayFrameNonBlocking(displayFrame);

                    // ── 6. Precise frame-rate limiter ─────────────────────────
                    nextFrameAt = nextFrameAt.AddMilliseconds(TARGET_FRAME_MS);
                    var sleepFor = nextFrameAt - DateTime.UtcNow;
                    if (sleepFor.TotalMilliseconds > 1)
                        Thread.Sleep((int)sleepFor.TotalMilliseconds);
                    else
                        nextFrameAt = DateTime.UtcNow; // reset if we fell behind
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("CameraLoop error: " + ex.Message);
            }
            finally
            {
                frame?.Dispose();
                resizedFrame?.Dispose();
                displayFrame?.Dispose();
            }
        }

        // ── Non-blocking display — BeginInvoke so the camera thread never stalls
        private void DisplayFrameNonBlocking(Mat frame)
        {
            if (PictureBoxPreview == null || PictureBoxPreview.IsDisposed ||
                frame == null || frame.Empty())
                return;

            try
            {
                // Convert on the camera thread (no UI involvement yet)
                Bitmap newBmp = BitmapConverter.ToBitmap(frame);

                if (PictureBoxPreview.IsHandleCreated && !PictureBoxPreview.IsDisposed)
                {
                    PictureBoxPreview.BeginInvoke((Action)(() =>
                    {
                        if (PictureBoxPreview.IsDisposed) { newBmp.Dispose(); return; }
                        try
                        {
                            var old = PictureBoxPreview.Image;
                            PictureBoxPreview.Image = newBmp;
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
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Display error: " + ex.Message);
            }
        }

        // ======================================================================
        // FACE DETECTION  (thread-safe, mirrors kiosk DetectFacesSafely)
        // ======================================================================
        private Rect? DetectLargestFaceSafe(Mat frame)
        {
            if (_faceNet == null || frame == null || frame.Empty()) return null;

            try
            {
                using (Mat blob = OpenCvSharp.Dnn.CvDnn.BlobFromImage(
                    frame, 1.0, new OpenCvSharp.Size(300, 300),
                    new Scalar(104, 177, 123), false, false))
                {
                    lock (_faceNet)
                    {
                        _faceNet.SetInput(blob);
                        using (Mat detections = _faceNet.Forward())
                        {
                            Rect? largest = null;
                            int maxArea = 0;

                            for (int i = 0; i < detections.Size(2); i++)
                            {
                                float conf = detections.At<float>(0, 0, i, 2);
                                if (conf <= 0.5f) continue;

                                int x1 = (int)(detections.At<float>(0, 0, i, 3) * frame.Width);
                                int y1 = (int)(detections.At<float>(0, 0, i, 4) * frame.Height);
                                int x2 = (int)(detections.At<float>(0, 0, i, 5) * frame.Width);
                                int y2 = (int)(detections.At<float>(0, 0, i, 6) * frame.Height);

                                if (x1 < 0 || y1 < 0 || x2 <= x1 || y2 <= y1 ||
                                    x2 > frame.Width || y2 > frame.Height)
                                    continue;

                                Rect face = new Rect(x1, y1, x2 - x1, y2 - y1);
                                int area = face.Width * face.Height;
                                if (area > maxArea) { maxArea = area; largest = face; }
                            }
                            return largest;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DetectLargestFaceSafe error: {ex.Message}");
                return null;
            }
        }

        // ======================================================================
        // QUALITY VALIDATION
        // ======================================================================
        private (bool isValid, string message) ValidateCaptureQuality(Mat faceImage, Rect faceRect)
        {
            try
            {
                if (faceRect.Width < MinFaceSize || faceRect.Height < MinFaceSize)
                    return (false, "⚠️ Face too small — please move closer to camera");

                Scalar meanBrightness = Cv2.Mean(faceImage);
                double avgBrightness = (meanBrightness[0] + meanBrightness[1] + meanBrightness[2]) / 3;

                if (avgBrightness < MinBrightness)
                    return (false, "⚠️ Image too dark — please improve lighting");
                if (avgBrightness > MaxBrightness)
                    return (false, "⚠️ Image too bright — please reduce direct light");

                using (Mat gray = new Mat())
                using (Mat laplacian = new Mat())
                {
                    Cv2.CvtColor(faceImage, gray, ColorConversionCodes.BGR2GRAY);
                    Cv2.Laplacian(gray, laplacian, MatType.CV_64F);
                    Cv2.MeanStdDev(laplacian, out _, out Scalar stddev);
                    double variance = stddev[0] * stddev[0];
                    if (variance < MinimumCaptureQuality)
                        return (false, "⚠️ Image is blurry — please hold still and refocus");
                }

                return (true, "✅ Quality check passed");
            }
            catch (Exception ex)
            {
                return (false, $"❌ Quality check failed: {ex.Message}");
            }
        }

        // ======================================================================
        // CAPTURE BUTTON
        // ======================================================================
        private async void CaptureBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (_captureCount >= RequiredCaptures)
                {
                    StatusLbl.Text = $"Already captured {RequiredCaptures} images. Click Done.";
                    StatusLbl.ForeColor = Color.Orange;
                    return;
                }

                CaptureBtn.Enabled = false;

                // ── Grab a fresh frame directly from the camera ───────────────
                Mat captureFrame = new Mat();
                Mat resizedCapture = new Mat();

                try
                {
                    bool readOk;
                    lock (_captureLock)
                    {
                        if (_camera == null || !_camera.IsOpened())
                        {
                            StatusLbl.Text = "Camera not ready. Please wait.";
                            StatusLbl.ForeColor = Color.Red;
                            return;
                        }
                        readOk = _camera.Read(captureFrame);
                    }

                    if (!readOk || captureFrame.Empty())
                    {
                        StatusLbl.Text = "Failed to capture frame.";
                        StatusLbl.ForeColor = Color.Red;
                        return;
                    }

                    Cv2.Flip(captureFrame, captureFrame, FlipMode.Y);
                    Cv2.Resize(captureFrame, resizedCapture,
                        new OpenCvSharp.Size(DISPLAY_WIDTH, DISPLAY_HEIGHT));

                    // ── Detect face on this still frame ───────────────────────
                    Rect? detectedFace = DetectLargestFaceSafe(resizedCapture);

                    if (!detectedFace.HasValue)
                    {
                        StatusLbl.Text = "❌ No face detected. Position yourself in the oval.";
                        StatusLbl.ForeColor = Color.Red;
                        MessageBox.Show(
                            "❌ No face detected!\n\nPlease ensure:\n" +
                            "• Your face is visible to the camera\n" +
                            "• You are positioned in the oval guide\n" +
                            "• There is adequate lighting",
                            "No Face Detected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (_faceGuide != null && !_faceGuide.IsFaceProperlyAligned(detectedFace.Value))
                    {
                        var alignment = _faceGuide.CheckFaceAlignment(detectedFace.Value);
                        string msg = GetAlignmentMessage(alignment);
                        StatusLbl.Text = msg;
                        StatusLbl.ForeColor = Color.Orange;
                        MessageBox.Show(
                            $"{msg}\n\nWait until the oval guide turns GREEN before capturing.",
                            "Face Not Properly Aligned", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // ── Quality check ─────────────────────────────────────────
                    using (Mat faceROI = new Mat(resizedCapture, detectedFace.Value))
                    {
                        var (isValid, qualityMsg) = ValidateCaptureQuality(faceROI, detectedFace.Value);
                        if (!isValid)
                        {
                            StatusLbl.Text = qualityMsg;
                            StatusLbl.ForeColor = Color.Orange;
                            MessageBox.Show(
                                $"{qualityMsg}\n\nPlease adjust and try again.",
                                "Quality Check Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // ── Generate embedding ────────────────────────────────
                        float[] embedding = GenerateEmbedding(faceROI);

                        if (embedding != null)
                        {
                            _capturedEmbeddings.Add(embedding);
                            _captureCount++;

                            // Save image to disk
                            string saveDir = GetSaveDirectory();
                            string filePath = Path.Combine(saveDir, $"{_employeeName}_{_captureCount}.jpg");
                            Cv2.ImWrite(filePath, resizedCapture);

                            if (_captureCount < RequiredCaptures)
                            {
                                StatusLbl.Text = $"✓ {_captureCount}/{RequiredCaptures} captured | " +
                                                 CaptureInstructions[_captureCount];
                                StatusLbl.ForeColor = Color.Green;
                                MessageBox.Show(
                                    $"✅ Image {_captureCount} captured successfully!\n\n" +
                                    $"Next: {CaptureInstructions[_captureCount]}\n\n" +
                                    "This variation helps improve recognition accuracy.",
                                    "Capture Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                // Auto-calculate average after the 5th capture
                                _averageEmbedding = CalculateAverageEmbedding(_capturedEmbeddings);

                                StatusLbl.Text = $"✅ All {RequiredCaptures} images captured! Click 'Done' to proceed.";
                                StatusLbl.ForeColor = Color.Green;
                                MessageBox.Show(
                                    "✅ All 5 high-quality images captured!\n\n" +
                                    "✓ Average embedding calculated automatically\n\n" +
                                    "Next steps:\n" +
                                    "1. Click 'Verify Embedding' to test recognition\n" +
                                    "2. If verification succeeds, click 'Save to Database'",
                                    "Capture Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        else
                        {
                            StatusLbl.Text = "❌ Failed to generate embedding";
                            StatusLbl.ForeColor = Color.Red;
                            MessageBox.Show(
                                "Failed to generate face embedding.\n\nPlease try again.",
                                "Embedding Generation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                finally
                {
                    captureFrame?.Dispose();
                    resizedCapture?.Dispose();
                }

                await Task.Delay(500);
            }
            catch (Exception ex)
            {
                StatusLbl.Text = "Error during capture: " + ex.Message;
                StatusLbl.ForeColor = Color.Red;
                MessageBox.Show(
                    $"An error occurred during capture:\n\n{ex.Message}\n\nPlease try again.",
                    "Capture Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                CaptureBtn.Enabled = true;
            }
        }

        // ======================================================================
        // VERIFY EMBEDDING
        // ======================================================================
        private void VerifyEmbeddingBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (_averageEmbedding == null)
                {
                    MessageBox.Show(
                        "Please capture all 5 images first.\n\n" +
                        "The average embedding will be calculated automatically after the 5th capture.",
                        "Not Ready", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Mat verifyFrame = new Mat();
                Mat resizedVerify = new Mat();

                try
                {
                    bool readOk;
                    lock (_captureLock)
                    {
                        if (_camera == null || !_camera.IsOpened())
                        {
                            MessageBox.Show("Camera not ready. Please wait.",
                                "Camera Not Ready", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        readOk = _camera.Read(verifyFrame);
                    }

                    if (!readOk || verifyFrame.Empty())
                    {
                        MessageBox.Show("Failed to capture verification frame.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    Cv2.Flip(verifyFrame, verifyFrame, FlipMode.Y);
                    Cv2.Resize(verifyFrame, resizedVerify,
                        new OpenCvSharp.Size(DISPLAY_WIDTH, DISPLAY_HEIGHT));

                    Rect? detectedFace = DetectLargestFaceSafe(resizedVerify);

                    if (!detectedFace.HasValue)
                    {
                        MessageBox.Show(
                            "No face detected for verification.\n\nPlease position your face in the oval guide.",
                            "No Face Detected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    using (Mat faceROI = new Mat(resizedVerify, detectedFace.Value))
                    {
                        float[] verifyEmbedding = GenerateEmbedding(faceROI);
                        if (verifyEmbedding == null)
                        {
                            MessageBox.Show("Failed to generate embedding for verification.",
                                "Verification Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        float similarity = CosineSimilarity(_averageEmbedding, verifyEmbedding);
                        SimilarityLbl.Text = $"Similarity Result: {similarity * 100:F2}%";

                        if (similarity >= 0.85f)
                        {
                            _isVerified = true;
                            StatusLbl.Text = $"✅ Verification successful! Similarity: {similarity * 100:F2}%";
                            StatusLbl.ForeColor = Color.Green;
                            ResultLbl.Text = "Result: ✅ PASSED - Ready to save!";
                            ResultLbl.ForeColor = Color.Green;
                            MessageBox.Show(
                                $"✅ Face verification successful!\n\n" +
                                $"Similarity score: {similarity * 100:F2}%\n" +
                                $"Threshold: 85%\n\n" +
                                "You can now save this face profile to the database.",
                                "Verification Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            _isVerified = false;
                            StatusLbl.Text = $"❌ Verification failed. Similarity: {similarity * 100:F2}%";
                            StatusLbl.ForeColor = Color.Red;
                            ResultLbl.Text = "Result: ❌ FAILED - Please retake";
                            ResultLbl.ForeColor = Color.Red;
                            MessageBox.Show(
                                $"❌ Face verification failed!\n\n" +
                                $"Similarity score: {similarity * 100:F2}%\n" +
                                $"Required threshold: 85%\n\n" +
                                "Please recapture your face images.",
                                "Verification Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                finally
                {
                    verifyFrame?.Dispose();
                    resizedVerify?.Dispose();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during verification:\n\n{ex.Message}",
                    "Verification Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ======================================================================
        // RETAKE
        // ======================================================================
        private void RetakeBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show(
                        "Are you sure you want to retake all face captures?\n\n" +
                        "This will delete all current captures and you'll need to start over.",
                        "Confirm Retake", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    != DialogResult.Yes)
                    return;

                _capturedEmbeddings.Clear();
                _averageEmbedding = null;
                _isVerified = false;
                _captureCount = 0;

                StatusLbl.Text = "0/5 images captured";
                StatusLbl.ForeColor = Color.Black;
                SimilarityLbl.Text = "Similarity Result:";
                SimilarityLbl.ForeColor = Color.Black;
                ResultLbl.Text = "Result:";
                ResultLbl.ForeColor = Color.Black;

                string saveDir = GetSaveDirectory();
                if (Directory.Exists(saveDir))
                {
                    try { Directory.Delete(saveDir, true); Directory.CreateDirectory(saveDir); }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Warning: Could not delete some files:\n{ex.Message}",
                            "File Cleanup Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                MessageBox.Show("All captures cleared. You can now start capturing again.",
                    "Retake Ready", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during retake:\n\n{ex.Message}",
                    "Retake Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ======================================================================
        // SAVE TO DATABASE
        // ======================================================================
        private void SaveDBBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (!_isVerified)
                {
                    MessageBox.Show("Please verify your face embedding first before saving to database.",
                        "Not Verified", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (_averageEmbedding == null)
                {
                    MessageBox.Show("No embedding available to save.",
                        "No Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                FaceEmbeddingBytes = new byte[_averageEmbedding.Length * 4];
                Buffer.BlockCopy(_averageEmbedding, 0, FaceEmbeddingBytes, 0, FaceEmbeddingBytes.Length);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(
                        "UPDATE Employees SET FaceEmbedding=@emb WHERE EmployeeID=@id", conn))
                    {
                        cmd.Parameters.Add("@emb", SqlDbType.VarBinary, -1).Value = FaceEmbeddingBytes;
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = _employeeID;
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd2 = new SqlCommand(
                        "UPDATE Employees SET FaceUpdatedAt=@ua WHERE EmployeeID=@id", conn))
                    {
                        cmd2.Parameters.Add("@ua", SqlDbType.DateTime2).Value = DateTime.Now;
                        cmd2.Parameters.Add("@id", SqlDbType.Int).Value = _employeeID;
                        cmd2.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    $"✅ Face profile saved successfully!\n\n" +
                    $"Employee: {_employeeName}\n" +
                    $"Employee ID: {_employeeID}\n" +
                    $"Updated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n\n" +
                    "You can now use facial recognition for attendance.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error saving to database:\n\n{ex.Message}\n\nStack Trace:\n{ex.StackTrace}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ======================================================================
        // HELPERS
        // ======================================================================
        private string GetAlignmentMessage(FaceGuideOverlay.FaceAlignment alignment)
        {
            switch (alignment)
            {
                case FaceGuideOverlay.FaceAlignment.TooClose: return "⚠️ Move back — you're too close";
                case FaceGuideOverlay.FaceAlignment.TooFar: return "⚠️ Move closer — you're too far";
                case FaceGuideOverlay.FaceAlignment.OffCenter: return "⚠️ Centre your face in the oval";
                default: return "⚠️ Align face properly (wait for green)";
            }
        }

        private string GetSaveDirectory()
        {
            string baseDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "FaceRegistration");
            if (!Directory.Exists(baseDir)) Directory.CreateDirectory(baseDir);

            string empDir = Path.Combine(baseDir, $"Employee_{_employeeID}_{_employeeName}");
            if (!Directory.Exists(empDir)) Directory.CreateDirectory(empDir);
            return empDir;
        }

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
                var inputs = new List<NamedOnnxValue>
                    { NamedOnnxValue.CreateFromTensor("input.1", inputTensor) };

                using (var results = _session.Run(inputs))
                    return results.First().AsEnumerable<float>().ToArray();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Embedding generation failed: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private float[] CalculateAverageEmbedding(List<float[]> embeddings)
        {
            if (embeddings == null || embeddings.Count == 0) return null;

            int size = embeddings[0].Length;
            float[] avg = new float[size];

            foreach (var emb in embeddings)
                for (int i = 0; i < size; i++)
                    avg[i] += emb[i];

            for (int i = 0; i < size; i++)
                avg[i] /= embeddings.Count;

            // L2 normalise
            float mag = 0;
            for (int i = 0; i < size; i++) mag += avg[i] * avg[i];
            mag = (float)Math.Sqrt(mag);
            if (mag > 0)
                for (int i = 0; i < size; i++) avg[i] /= mag;

            return avg;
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

        // ======================================================================
        // FORM CLOSING
        // ======================================================================
        private void RegisterFaceForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && this.DialogResult != DialogResult.OK)
            {
                if (_captureCount > 0 && _captureCount < RequiredCaptures)
                {
                    if (MessageBox.Show(
                            $"You have {_captureCount} unsaved captures.\n\n" +
                            "Are you sure you want to close without completing the registration?",
                            "Confirm Close", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                        == DialogResult.No)
                    { e.Cancel = true; return; }
                }
            }

            StopCamera();
            _session?.Dispose();
            _faceNet?.Dispose();
        }
    }

    // ==========================================================================
    // BITMAP EXTENSION (unchanged)
    // ==========================================================================
    public static class BitmapExtensions
    {
        public static byte[] ToByteArray(this Bitmap bitmap)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
                return ms.ToArray();
            }
        }
    }
}