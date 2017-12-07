using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Rhino.UI;

namespace WebCam
{
  internal class WebCamOptionsPageDialog : OptionsDialogPage
  {
    private WebCamOptionsUserControl m_control;

    public WebCamOptionsPageDialog()
      : base(WebCamPlugIn.Title)
    {
    }

    public override Control PageControl
    {
      get { return m_control ?? (m_control = new WebCamOptionsUserControl()); }
    }

    public override bool OnApply()
    {
      if (null != m_control)
        return m_control.OnApply();
      return true;
    }

    public override void OnCancel()
    {
      if (null != m_control)
        m_control.OnCancel();
    }
  }
}
