
//priginal before ilagay si faceguideoverlay
//namespace Siticone_hrms
//{
//    partial class RegisterFaceForm
//    {
//        private System.ComponentModel.IContainer components = null;

//        private System.Windows.Forms.PictureBox PictureBoxPreview;
//        public System.Windows.Forms.Label StatusLbl;
//        private System.Windows.Forms.Button CaptureBtn;

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//                components.Dispose();
//            base.Dispose(disposing);
//        }

//        private void InitializeComponent()
//        {
//            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterFaceForm));
//            this.PictureBoxPreview = new System.Windows.Forms.PictureBox();
//            this.StatusLbl = new System.Windows.Forms.Label();
//            this.CaptureBtn = new System.Windows.Forms.Button();
//            this.DoneBtn = new SiticoneNetFrameworkUI.SiticoneMaterialTileButton();
//            this.VerifyEmbeddingBtn = new SiticoneNetFrameworkUI.SiticoneMaterialTileButton();
//            this.RetakeBtn = new SiticoneNetFrameworkUI.SiticoneMaterialTileButton();
//            this.SimilarityLbl = new SiticoneNetFrameworkUI.SiticoneLabel();
//            this.ResultLbl = new SiticoneNetFrameworkUI.SiticoneLabel();
//            this.SaveDBBtn = new SiticoneNetFrameworkUI.SiticoneLinkedLabel();
//            ((System.ComponentModel.ISupportInitialize)(this.PictureBoxPreview)).BeginInit();
//            this.SuspendLayout();
//            // 
//            // PictureBoxPreview
//            // 
//            this.PictureBoxPreview.BackColor = System.Drawing.Color.Black;
//            this.PictureBoxPreview.Location = new System.Drawing.Point(27, 10);
//            this.PictureBoxPreview.Name = "PictureBoxPreview";
//            this.PictureBoxPreview.Size = new System.Drawing.Size(461, 312);
//            this.PictureBoxPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
//            this.PictureBoxPreview.TabIndex = 0;
//            this.PictureBoxPreview.TabStop = false;
//            // 
//            // StatusLbl
//            // 
//            this.StatusLbl.AutoSize = true;
//            this.StatusLbl.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
//            this.StatusLbl.Location = new System.Drawing.Point(23, 336);
//            this.StatusLbl.Name = "StatusLbl";
//            this.StatusLbl.Size = new System.Drawing.Size(155, 19);
//            this.StatusLbl.TabIndex = 1;
//            this.StatusLbl.Text = "0/20 images captured";
//            // 
//            // CaptureBtn
//            // 
//            this.CaptureBtn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
//            this.CaptureBtn.Location = new System.Drawing.Point(27, 367);
//            this.CaptureBtn.Name = "CaptureBtn";
//            this.CaptureBtn.Size = new System.Drawing.Size(103, 30);
//            this.CaptureBtn.TabIndex = 2;
//            this.CaptureBtn.Text = "Capture";
//            this.CaptureBtn.UseVisualStyleBackColor = true;
//            this.CaptureBtn.Click += new System.EventHandler(this.CaptureBtn_Click);
//            // 
//            // DoneBtn
//            // 
//            this.DoneBtn.BackColor = System.Drawing.Color.Transparent;
//            this.DoneBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
//            this.DoneBtn.ForeColor = System.Drawing.Color.White;
//            this.DoneBtn.Location = new System.Drawing.Point(143, 366);
//            this.DoneBtn.Name = "DoneBtn";
//            this.DoneBtn.Size = new System.Drawing.Size(103, 31);
//            this.DoneBtn.TabIndex = 3;
//            this.DoneBtn.Text = "Done";
//            this.DoneBtn.TileBackColor = System.Drawing.Color.RoyalBlue;
//            this.DoneBtn.Click += new System.EventHandler(this.DoneBtn_Click);
//            // 
//            // VerifyEmbeddingBtn
//            // 
//            this.VerifyEmbeddingBtn.BackColor = System.Drawing.Color.Transparent;
//            this.VerifyEmbeddingBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.VerifyEmbeddingBtn.ForeColor = System.Drawing.Color.White;
//            this.VerifyEmbeddingBtn.Location = new System.Drawing.Point(258, 367);
//            this.VerifyEmbeddingBtn.Name = "VerifyEmbeddingBtn";
//            this.VerifyEmbeddingBtn.Size = new System.Drawing.Size(114, 30);
//            this.VerifyEmbeddingBtn.TabIndex = 4;
//            this.VerifyEmbeddingBtn.Text = "Verify";
//            this.VerifyEmbeddingBtn.TileBackColor = System.Drawing.Color.Green;
//            this.VerifyEmbeddingBtn.Click += new System.EventHandler(this.VerifyEmbeddingBtn_Click);
//            // 
//            // RetakeBtn
//            // 
//            this.RetakeBtn.BackColor = System.Drawing.Color.Transparent;
//            this.RetakeBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
//            this.RetakeBtn.ForeColor = System.Drawing.Color.White;
//            this.RetakeBtn.Location = new System.Drawing.Point(385, 367);
//            this.RetakeBtn.Name = "RetakeBtn";
//            this.RetakeBtn.Size = new System.Drawing.Size(103, 31);
//            this.RetakeBtn.TabIndex = 5;
//            this.RetakeBtn.Text = "Retake";
//            this.RetakeBtn.TileBackColor = System.Drawing.Color.Red;
//            this.RetakeBtn.Click += new System.EventHandler(this.RetakeBtn_Click);
//            // 
//            // SimilarityLbl
//            // 
//            this.SimilarityLbl.BackColor = System.Drawing.Color.Transparent;
//            this.SimilarityLbl.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.SimilarityLbl.Location = new System.Drawing.Point(27, 401);
//            this.SimilarityLbl.Name = "SimilarityLbl";
//            this.SimilarityLbl.Size = new System.Drawing.Size(357, 23);
//            this.SimilarityLbl.TabIndex = 6;
//            this.SimilarityLbl.Text = "Similarity Result :";
//            this.SimilarityLbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
//            // 
//            // ResultLbl
//            // 
//            this.ResultLbl.BackColor = System.Drawing.Color.Transparent;
//            this.ResultLbl.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.ResultLbl.Location = new System.Drawing.Point(27, 425);
//            this.ResultLbl.Name = "ResultLbl";
//            this.ResultLbl.Size = new System.Drawing.Size(357, 23);
//            this.ResultLbl.TabIndex = 7;
//            this.ResultLbl.Text = "Result :";
//            this.ResultLbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
//            // 
//            // SaveDBBtn
//            // 
//            this.SaveDBBtn.BackColor = System.Drawing.Color.Transparent;
//            this.SaveDBBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.SaveDBBtn.Image = ((System.Drawing.Image)(resources.GetObject("SaveDBBtn.Image")));
//            this.SaveDBBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
//            this.SaveDBBtn.Location = new System.Drawing.Point(165, 453);
//            this.SaveDBBtn.Name = "SaveDBBtn";
//            this.SaveDBBtn.Size = new System.Drawing.Size(166, 30);
//            this.SaveDBBtn.TabIndex = 8;
//            this.SaveDBBtn.TabStop = true;
//            this.SaveDBBtn.Text = "Save To Database";
//            this.SaveDBBtn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
//            this.SaveDBBtn.Click += new System.EventHandler(this.SaveDBBtn_Click);
//            // 
//            // RegisterFaceForm
//            // 
//            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
//            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
//            this.ClientSize = new System.Drawing.Size(517, 501);
//            this.Controls.Add(this.SaveDBBtn);
//            this.Controls.Add(this.ResultLbl);
//            this.Controls.Add(this.SimilarityLbl);
//            this.Controls.Add(this.RetakeBtn);
//            this.Controls.Add(this.VerifyEmbeddingBtn);
//            this.Controls.Add(this.DoneBtn);
//            this.Controls.Add(this.CaptureBtn);
//            this.Controls.Add(this.StatusLbl);
//            this.Controls.Add(this.PictureBoxPreview);
//            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
//            this.MaximizeBox = false;
//            this.MinimizeBox = false;
//            this.Name = "RegisterFaceForm";
//            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
//            this.Text = "Capture Face Embeddings";
//            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.RegisterFaceForm_FormClosing);
//            this.Load += new System.EventHandler(this.RegisterFaceForm_Load);
//            ((System.ComponentModel.ISupportInitialize)(this.PictureBoxPreview)).EndInit();
//            this.ResumeLayout(false);
//            this.PerformLayout();

//        }

//        private SiticoneNetFrameworkUI.SiticoneMaterialTileButton DoneBtn;
//        private SiticoneNetFrameworkUI.SiticoneMaterialTileButton VerifyEmbeddingBtn;
//        private SiticoneNetFrameworkUI.SiticoneMaterialTileButton RetakeBtn;
//        private SiticoneNetFrameworkUI.SiticoneLabel SimilarityLbl;
//        private SiticoneNetFrameworkUI.SiticoneLabel ResultLbl;
//        private SiticoneNetFrameworkUI.SiticoneLinkedLabel SaveDBBtn;
//    }
//}


namespace Siticone_hrms
{
    partial class RegisterFaceForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.PictureBox PictureBoxPreview;
        public System.Windows.Forms.Label StatusLbl;
        private System.Windows.Forms.Button CaptureBtn;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterFaceForm));
            this.PictureBoxPreview = new System.Windows.Forms.PictureBox();
            this.StatusLbl = new System.Windows.Forms.Label();
            this.CaptureBtn = new System.Windows.Forms.Button();
            this.VerifyEmbeddingBtn = new SiticoneNetFrameworkUI.SiticoneMaterialTileButton();
            this.RetakeBtn = new SiticoneNetFrameworkUI.SiticoneMaterialTileButton();
            this.SimilarityLbl = new SiticoneNetFrameworkUI.SiticoneLabel();
            this.ResultLbl = new SiticoneNetFrameworkUI.SiticoneLabel();
            this.SaveDBBtn = new SiticoneNetFrameworkUI.SiticoneLinkedLabel();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBoxPreview)).BeginInit();
            this.SuspendLayout();
            // 
            // PictureBoxPreview
            // 
            this.PictureBoxPreview.BackColor = System.Drawing.Color.Black;
            this.PictureBoxPreview.Location = new System.Drawing.Point(11, 10);
            this.PictureBoxPreview.Name = "PictureBoxPreview";
            this.PictureBoxPreview.Size = new System.Drawing.Size(680, 389);
            this.PictureBoxPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PictureBoxPreview.TabIndex = 0;
            this.PictureBoxPreview.TabStop = false;
            // 
            // StatusLbl
            // 
            this.StatusLbl.AutoSize = true;
            this.StatusLbl.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.StatusLbl.Location = new System.Drawing.Point(266, 409);
            this.StatusLbl.Name = "StatusLbl";
            this.StatusLbl.Size = new System.Drawing.Size(147, 19);
            this.StatusLbl.TabIndex = 1;
            this.StatusLbl.Text = "0/5 images captured";
            // 
            // CaptureBtn
            // 
            this.CaptureBtn.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.CaptureBtn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.CaptureBtn.Location = new System.Drawing.Point(132, 444);
            this.CaptureBtn.Name = "CaptureBtn";
            this.CaptureBtn.Size = new System.Drawing.Size(120, 35);
            this.CaptureBtn.TabIndex = 2;
            this.CaptureBtn.Text = "Capture";
            this.CaptureBtn.UseVisualStyleBackColor = false;
            this.CaptureBtn.Click += new System.EventHandler(this.CaptureBtn_Click);
            // 
            // VerifyEmbeddingBtn
            // 
            this.VerifyEmbeddingBtn.BackColor = System.Drawing.Color.Transparent;
            this.VerifyEmbeddingBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.VerifyEmbeddingBtn.ForeColor = System.Drawing.Color.White;
            this.VerifyEmbeddingBtn.Location = new System.Drawing.Point(280, 444);
            this.VerifyEmbeddingBtn.Name = "VerifyEmbeddingBtn";
            this.VerifyEmbeddingBtn.Size = new System.Drawing.Size(120, 35);
            this.VerifyEmbeddingBtn.TabIndex = 4;
            this.VerifyEmbeddingBtn.Text = "Verify";
            this.VerifyEmbeddingBtn.TileBackColor = System.Drawing.Color.Green;
            this.VerifyEmbeddingBtn.Click += new System.EventHandler(this.VerifyEmbeddingBtn_Click);
            // 
            // RetakeBtn
            // 
            this.RetakeBtn.BackColor = System.Drawing.Color.Transparent;
            this.RetakeBtn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.RetakeBtn.ForeColor = System.Drawing.Color.White;
            this.RetakeBtn.Location = new System.Drawing.Point(426, 444);
            this.RetakeBtn.Name = "RetakeBtn";
            this.RetakeBtn.Size = new System.Drawing.Size(120, 35);
            this.RetakeBtn.TabIndex = 5;
            this.RetakeBtn.Text = "Retake";
            this.RetakeBtn.TileBackColor = System.Drawing.Color.Red;
            this.RetakeBtn.Click += new System.EventHandler(this.RetakeBtn_Click);
            // 
            // SimilarityLbl
            // 
            this.SimilarityLbl.BackColor = System.Drawing.Color.Transparent;
            this.SimilarityLbl.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SimilarityLbl.Location = new System.Drawing.Point(84, 489);
            this.SimilarityLbl.Name = "SimilarityLbl";
            this.SimilarityLbl.Size = new System.Drawing.Size(510, 23);
            this.SimilarityLbl.TabIndex = 6;
            this.SimilarityLbl.Text = "Similarity Result :";
            this.SimilarityLbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ResultLbl
            // 
            this.ResultLbl.BackColor = System.Drawing.Color.Transparent;
            this.ResultLbl.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ResultLbl.Location = new System.Drawing.Point(84, 514);
            this.ResultLbl.Name = "ResultLbl";
            this.ResultLbl.Size = new System.Drawing.Size(510, 23);
            this.ResultLbl.TabIndex = 7;
            this.ResultLbl.Text = "Result :";
            this.ResultLbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // SaveDBBtn
            // 
            this.SaveDBBtn.BackColor = System.Drawing.Color.Transparent;
            this.SaveDBBtn.Font = new System.Drawing.Font("Segoe UI Black", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SaveDBBtn.Image = ((System.Drawing.Image)(resources.GetObject("SaveDBBtn.Image")));
            this.SaveDBBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.SaveDBBtn.Location = new System.Drawing.Point(227, 548);
            this.SaveDBBtn.Name = "SaveDBBtn";
            this.SaveDBBtn.Size = new System.Drawing.Size(222, 24);
            this.SaveDBBtn.TabIndex = 8;
            this.SaveDBBtn.TabStop = true;
            this.SaveDBBtn.Text = "Save";
            this.SaveDBBtn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.SaveDBBtn.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.SaveDBBtn.Click += new System.EventHandler(this.SaveDBBtn_Click);
            // 
            // RegisterFaceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(703, 581);
            this.Controls.Add(this.SaveDBBtn);
            this.Controls.Add(this.ResultLbl);
            this.Controls.Add(this.SimilarityLbl);
            this.Controls.Add(this.RetakeBtn);
            this.Controls.Add(this.VerifyEmbeddingBtn);
            this.Controls.Add(this.CaptureBtn);
            this.Controls.Add(this.StatusLbl);
            this.Controls.Add(this.PictureBoxPreview);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RegisterFaceForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Capture Face Embeddings";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.RegisterFaceForm_FormClosing);
            this.Load += new System.EventHandler(this.RegisterFaceForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PictureBoxPreview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        private SiticoneNetFrameworkUI.SiticoneMaterialTileButton VerifyEmbeddingBtn;
        private SiticoneNetFrameworkUI.SiticoneMaterialTileButton RetakeBtn;
        private SiticoneNetFrameworkUI.SiticoneLabel SimilarityLbl;
        private SiticoneNetFrameworkUI.SiticoneLabel ResultLbl;
        private SiticoneNetFrameworkUI.SiticoneLinkedLabel SaveDBBtn;
    }
}