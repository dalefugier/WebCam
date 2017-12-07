using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WebCam
{
  public partial class WebCamOptionsUserControl : UserControl
  {
    private int m_filter_index = 6;
    private bool m_modified = false;

    public WebCamOptionsUserControl()
    {
      InitializeComponent();
    }

    private void OnLoad(object sender, EventArgs e)
    {
      m_filename.Text = WebCamPlugIn.Instance.BackgroundImage;
    }

    private void OnButtonClick(object sender, EventArgs e)
    {
      var dialog = new OpenFileDialog
      {
        Filter = @"Bitmap|*.bmp|JPEG|*.jpg|GIF|*.gif|PNG|*.png|TIFF|*.tif|All Picture Files|*.bmp;*.jpg;*.gif;*.png;*.tif",
        FilterIndex = m_filter_index,
        Title = @"Open"
      };

      if (dialog.ShowDialog() != DialogResult.OK)
        return;

      m_filter_index = dialog.FilterIndex;

      var filename = dialog.FileName.Trim();
      if (string.IsNullOrEmpty(filename))
        filename = null;

      m_filename.Text = filename;
      m_modified = true;
      WebCamPlugIn.Instance.BackgroundImage = filename;
    }

    public bool OnApply()
    {
      
    }

    public void OnCancel()
    {
      
    }
  }
}
