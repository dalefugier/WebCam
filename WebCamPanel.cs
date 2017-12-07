using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using WebCamCommon;

namespace WebCam
{
  [System.Runtime.InteropServices.Guid("3AC6AA4B-4DDE-46EF-A7E4-9B6CE5156704")]
  public partial class WebCamPanel : UserControl
  {
    private int m_filter_index = 4;
    private ToolTip m_start_tooltip;
    private ToolTip m_stop_tooltip;
    private ToolTip m_save_tooltip;

    /// <summary>
    /// Constructor
    /// </summary>
    public WebCamPanel()
    {
      InitializeComponent();
      UpdateButtons();
    }

    private void OnBackgroundImageChange(string filename)
    {
      //throw new NotImplementedException();
    }

    /// <summary>
    /// Returns the ID of this panel.
    /// </summary>
    public static System.Guid PanelId
    {
      get
      {
        return typeof(WebCamPanel).GUID;
      }
    }


    /// <summary>
    /// The helper class for a combo box item.
    /// </summary>
    private class ComboBoxItem
    {
      public ComboBoxItem(WebCamId id)
      {
        m_id = id;
      }

      private readonly WebCamId m_id;
      public WebCamId Id
      {
        get { return m_id; }
      }

      public override string ToString()
      {
        // Generates the text shown in the combo box.
        return m_id.Name;
      }
    }

    private void WebCamPanel_Load(object sender, EventArgs e)
    {
      WebCamPlugIn.Instance.OnBackgroundImageChange += OnBackgroundImageChange;

      foreach (var camera in m_webcam.GetVideoCaptureDevices())
        m_combobox.Items.Add(new ComboBoxItem(camera));

      if (m_combobox.Items.Count > 0)
        m_combobox.SelectedItem = m_combobox.Items[0];
      else
        m_combobox.Enabled = false;

      m_start_tooltip = new ToolTip
      {
        AutoPopDelay = 5000,
        InitialDelay = 1000,
        ReshowDelay = 500
      };
      m_start_tooltip.SetToolTip(m_start_button, @"Start");

      m_stop_tooltip = new ToolTip
      {
        AutoPopDelay = 5000,
        InitialDelay = 1000,
        ReshowDelay = 500
      };
      m_stop_tooltip.SetToolTip(m_stop_button, @"Stop");

      m_save_tooltip = new ToolTip
      {
        AutoPopDelay = 5000,
        InitialDelay = 1000,
        ReshowDelay = 500
      };
      m_save_tooltip.SetToolTip(m_save_button, @"Save Image");

      UpdateButtons();
    }

    /// <summary>
    /// OnStartButtonClick
    /// </summary>
    private void OnStartButtonClick(object sender, EventArgs e)
    {
      var webcam_id = (ComboBoxItem)m_combobox.SelectedItem;
      try
      {
        m_webcam.StartCapture(webcam_id.Id);
        ResizeWebCam();
      }
      finally
      {
        UpdateButtons();
      }
    }

    /// <summary>
    /// OnStopButtonClick
    /// </summary>
    private void OnStopButtonClick(object sender, EventArgs e)
    {
      m_webcam.StopCapture();
      UpdateButtons();
    }

    /// <summary>
    /// OnSaveButtonClick
    /// </summary>
    private void OnSaveButtonClick(object sender, EventArgs e)
    {
      var dialog = new SaveFileDialog
      {
        Filter = @"Bitmap|*.bmp|JPEG|*.jpg|GIF|*.gif|PNG|*.png|TIFF|*.tif",
        FilterIndex = m_filter_index,
        Title = @"Save"
      };

      if (dialog.ShowDialog() != DialogResult.OK)
        return;

      m_filter_index = dialog.FilterIndex;

      ImageFormat format;
      switch (m_filter_index)
      {
        case 1:
          format = ImageFormat.Bmp;
          break;
        case 2:
          format = ImageFormat.Jpeg;
          break;
        case 3:
          format = ImageFormat.Gif;
          break;
        case 5:
          format = ImageFormat.Tiff;
          break;
        default:
          format = ImageFormat.Png;
          break;
      }

      m_webcam.GetCurrentImage().Save(dialog.FileName, format);
    }

    /// <summary>
    /// UpdateButtons
    /// </summary>
    private void UpdateButtons()
    {
      m_start_button.Enabled = !m_webcam.IsCapturing;
      m_stop_button.Enabled = m_webcam.IsCapturing;
      m_save_button.Enabled = m_webcam.IsCapturing;
      if (m_webcam.IsCapturing)
      {
        m_picture.Hide();
        m_webcam.Show();
        m_webcam.BringToFront();
      }
      else
      {
        m_webcam.Hide();
        m_picture.Show();
        m_picture.BringToFront();
      }
    }

    private void ResizeWebCam()
    {
      var video_size = (m_webcam.IsCapturing) ? m_webcam.VideoSize : new Size(16, 9);
      var rect = RectangleF.FromLTRB(m_webcam.Left, m_webcam.Top, ClientRectangle.Right - m_webcam.Left, ClientRectangle.Bottom - m_webcam.Left);
      var aspect0 = rect.Width / video_size.Width;
      var aspect1 = rect.Height / video_size.Height;
      var scale = aspect0 < aspect1 ? aspect0 : aspect1;
      m_webcam.Size = new Size((int)(video_size.Width * scale), (int)(video_size.Height * scale));

      m_picture.Left = m_webcam.Left;
      m_picture.Top = m_webcam.Top;
      m_picture.Size = m_webcam.Size;
    }

    /// <summary>
    /// OnSizeChanged
    /// </summary>
    private void OnSizeChanged(object sender, EventArgs e)
    {
      ResizeWebCam();
    }

    /// <summary> 
    /// Clean up any resources being used.
    /// </summary>
    protected override void Dispose(bool disposing)
    {
      if (!m_webcam.IsDisposed)
        m_webcam.Dispose();

      if (disposing && (components != null))
      {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    public Bitmap ResizeImage(Image image, Size size)
    {
      var rect = new Rectangle(0, 0, size.Width, size.Height);
      var bitmap = new Bitmap(size.Width, size.Height);
      bitmap.SetResolution(image.HorizontalResolution, image.VerticalResolution);
      using (var graphics = Graphics.FromImage(bitmap))
      {
        graphics.CompositingMode = CompositingMode.SourceCopy;
        graphics.CompositingQuality = CompositingQuality.HighQuality;
        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        graphics.SmoothingMode = SmoothingMode.HighQuality;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        using (var wrap_mode = new ImageAttributes())
        {
          wrap_mode.SetWrapMode(WrapMode.TileFlipXY);
          graphics.DrawImage(image, rect, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, wrap_mode);
        }
      }
      return bitmap;
    }

    private void WebCamPanel_Paint(object sender, PaintEventArgs e)
    {
      //if (!m_webcam.IsCapturing)
      //{
      //  var size = m_webcam.Size;
      //  var bitmap = ResizeImage(WebCam.Properties.Resources.Background, size);
      //  using (var graphics = Graphics.FromImage(bitmap))
      //  {
      //    var src_rect = m_webcam.DisplayRectangle;
      //    var rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
      //    e.Graphics.DrawImage(bitmap, m_webcam.Left, m_webcam.Top, rect, GraphicsUnit.Pixel);
      //  }
      //}
    }
  }
}
