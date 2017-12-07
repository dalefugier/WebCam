namespace WebCam
{
  partial class WebCamOptionsUserControl
  {
    /// <summary> 
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary> 
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
      if (disposing && (components != null))
      {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Component Designer generated code

    /// <summary> 
    /// Required method for Designer support - do not modify 
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      this.m_label = new System.Windows.Forms.Label();
      this.m_separator = new System.Windows.Forms.Label();
      this.m_filename = new System.Windows.Forms.TextBox();
      this.m_button = new System.Windows.Forms.Button();
      this.SuspendLayout();
      // 
      // m_label
      // 
      this.m_label.AutoSize = true;
      this.m_label.Location = new System.Drawing.Point(4, 4);
      this.m_label.Name = "m_label";
      this.m_label.Size = new System.Drawing.Size(96, 13);
      this.m_label.TabIndex = 0;
      this.m_label.Text = "Background image";
      // 
      // m_separator
      // 
      this.m_separator.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.m_separator.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
      this.m_separator.Location = new System.Drawing.Point(106, 11);
      this.m_separator.Name = "m_separator";
      this.m_separator.Size = new System.Drawing.Size(197, 2);
      this.m_separator.TabIndex = 1;
      // 
      // m_filename
      // 
      this.m_filename.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.m_filename.Location = new System.Drawing.Point(18, 23);
      this.m_filename.Name = "m_filename";
      this.m_filename.Size = new System.Drawing.Size(249, 20);
      this.m_filename.TabIndex = 2;
      // 
      // m_button
      // 
      this.m_button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
      this.m_button.Location = new System.Drawing.Point(273, 23);
      this.m_button.Name = "m_button";
      this.m_button.Size = new System.Drawing.Size(30, 20);
      this.m_button.TabIndex = 3;
      this.m_button.Text = "...";
      this.m_button.UseVisualStyleBackColor = true;
      this.m_button.Click += new System.EventHandler(this.OnButtonClick);
      // 
      // WebCamOptionsUserControl
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.Controls.Add(this.m_button);
      this.Controls.Add(this.m_filename);
      this.Controls.Add(this.m_separator);
      this.Controls.Add(this.m_label);
      this.Name = "WebCamOptionsUserControl";
      this.Size = new System.Drawing.Size(307, 363);
      this.Load += new System.EventHandler(this.OnLoad);
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label m_label;
    private System.Windows.Forms.Label m_separator;
    private System.Windows.Forms.TextBox m_filename;
    private System.Windows.Forms.Button m_button;
  }
}
