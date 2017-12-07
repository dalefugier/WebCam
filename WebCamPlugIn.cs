using System.Collections.Generic;
using System.IO;
using Rhino.PlugIns;
using Rhino.UI;

namespace WebCam
{
  /// <summary>
  /// WebCam PlugIn
  /// </summary>
  public class WebCamPlugIn : PlugIn
  {
    public static string Title = @"WebCam";

    private const string BACKROUND_IMAGE = @"BackgroundImage";
    private string m_backround_image;

    public WebCamPlugIn()
    {
      Instance = this;
    }

    /// <summary>
    /// Gets the only instance of the WebCamPlugIn plug-in.
    /// </summary>
    public static WebCamPlugIn Instance
    {
      get; 
      private set;
    }

    /// <summary>
    /// Gets or sets the background image file
    /// </summary>
    public string BackgroundImage
    {
      get
      {
        if (string.IsNullOrEmpty(m_backround_image))
          m_backround_image = Settings.GetString(BACKROUND_IMAGE, null);
        return m_backround_image;
      }
      set
      {
        m_backround_image = value.Trim();

        Settings.SetString(BACKROUND_IMAGE, m_backround_image);

        if (null != OnBackgroundImageChange)
          OnBackgroundImageChange.Invoke(m_backround_image);
      }
    }

    public delegate void OnBackgroundImageChangeEvent(string filename);
    public event OnBackgroundImageChangeEvent OnBackgroundImageChange;

    /// <summary>
    /// Called when the plug-in is being loaded.
    /// </summary>
    protected override LoadReturnCode OnLoad(ref string errorMessage)
    {
      var panel_type = typeof(WebCamPanel);
      Panels.RegisterPanel(this, panel_type, Title, Properties.Resources.WebCam);
      return LoadReturnCode.Success;
    }

    /// <summary>
    /// Called when Rhino is display its Options dialog.
    /// </summary>
    protected override void OptionsDialogPages(List<OptionsDialogPage> pages)
    {
      var options_page = new WebCamOptionsPageDialog();
      pages.Add(options_page);
    }
  }
}