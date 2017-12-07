namespace WebCam
{
  partial class WebCamPanel
  {
    /// <summary> 
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    #region Component Designer generated code

    /// <summary> 
    /// Required method for Designer support - do not modify 
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WebCamPanel));
      this.m_webcam = new WebCamCommon.WebCamControl();
      this.m_start_button = new System.Windows.Forms.Button();
      this.m_stop_button = new System.Windows.Forms.Button();
      this.m_combobox = new System.Windows.Forms.ComboBox();
      this.m_save_button = new System.Windows.Forms.Button();
      this.m_picture = new System.Windows.Forms.PictureBox();
      ((System.ComponentModel.ISupportInitialize)(this.m_picture)).BeginInit();
      this.SuspendLayout();
      // 
      // m_webcam
      // 
      this.m_webcam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      this.m_webcam.Location = new System.Drawing.Point(2, 27);
      this.m_webcam.Margin = new System.Windows.Forms.Padding(2);
      this.m_webcam.Name = "m_webcam";
      this.m_webcam.Size = new System.Drawing.Size(281, 158);
      this.m_webcam.TabIndex = 0;
      // 
      // m_start_button
      // 
      this.m_start_button.Image = ((System.Drawing.Image)(resources.GetObject("m_start_button.Image")));
      this.m_start_button.Location = new System.Drawing.Point(202, 2);
      this.m_start_button.Margin = new System.Windows.Forms.Padding(2);
      this.m_start_button.Name = "m_start_button";
      this.m_start_button.Size = new System.Drawing.Size(24, 24);
      this.m_start_button.TabIndex = 1;
      this.m_start_button.UseVisualStyleBackColor = true;
      this.m_start_button.Click += new System.EventHandler(this.OnStartButtonClick);
      // 
      // m_stop_button
      // 
      this.m_stop_button.Image = ((System.Drawing.Image)(resources.GetObject("m_stop_button.Image")));
      this.m_stop_button.Location = new System.Drawing.Point(230, 2);
      this.m_stop_button.Margin = new System.Windows.Forms.Padding(2);
      this.m_stop_button.Name = "m_stop_button";
      this.m_stop_button.Size = new System.Drawing.Size(24, 24);
      this.m_stop_button.TabIndex = 2;
      this.m_stop_button.UseVisualStyleBackColor = true;
      this.m_stop_button.Click += new System.EventHandler(this.OnStopButtonClick);
      // 
      // m_combobox
      // 
      this.m_combobox.FormattingEnabled = true;
      this.m_combobox.Location = new System.Drawing.Point(2, 3);
      this.m_combobox.Margin = new System.Windows.Forms.Padding(2);
      this.m_combobox.Name = "m_combobox";
      this.m_combobox.Size = new System.Drawing.Size(196, 21);
      this.m_combobox.TabIndex = 3;
      // 
      // m_save_button
      // 
      this.m_save_button.Image = ((System.Drawing.Image)(resources.GetObject("m_save_button.Image")));
      this.m_save_button.Location = new System.Drawing.Point(259, 2);
      this.m_save_button.Name = "m_save_button";
      this.m_save_button.Size = new System.Drawing.Size(24, 24);
      this.m_save_button.TabIndex = 4;
      this.m_save_button.UseVisualStyleBackColor = true;
      this.m_save_button.Click += new System.EventHandler(this.OnSaveButtonClick);
      // 
      // m_picture
      // 
      this.m_picture.Anchor = System.Windows.Forms.AnchorStyles.None;
      this.m_picture.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      this.m_picture.Image = global::WebCam.Properties.Resources.Background;
      this.m_picture.InitialImage = global::WebCam.Properties.Resources.Background;
      this.m_picture.Location = new System.Drawing.Point(290, 161);
      this.m_picture.Name = "m_picture";
      this.m_picture.Size = new System.Drawing.Size(41, 50);
      this.m_picture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
      this.m_picture.TabIndex = 5;
      this.m_picture.TabStop = false;
      // 
      // WebCamPanel
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.Controls.Add(this.m_picture);
      this.Controls.Add(this.m_save_button);
      this.Controls.Add(this.m_combobox);
      this.Controls.Add(this.m_stop_button);
      this.Controls.Add(this.m_start_button);
      this.Controls.Add(this.m_webcam);
      this.Margin = new System.Windows.Forms.Padding(2);
      this.Name = "WebCamPanel";
      this.Size = new System.Drawing.Size(331, 214);
      this.Load += new System.EventHandler(this.WebCamPanel_Load);
      this.SizeChanged += new System.EventHandler(this.OnSizeChanged);
      this.Paint += new System.Windows.Forms.PaintEventHandler(this.WebCamPanel_Paint);
      ((System.ComponentModel.ISupportInitialize)(this.m_picture)).EndInit();
      this.ResumeLayout(false);

    }

    #endregion

    private WebCamCommon.WebCamControl m_webcam;
    private System.Windows.Forms.Button m_start_button;
    private System.Windows.Forms.Button m_stop_button;
    private System.Windows.Forms.ComboBox m_combobox;
    private System.Windows.Forms.Button m_save_button;
    private System.Windows.Forms.PictureBox m_picture;
  }
}
