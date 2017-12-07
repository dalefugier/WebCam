using Rhino;
using Rhino.Commands;
using Rhino.Input.Custom;
using Rhino.UI;

namespace WebCam
{
  [System.Runtime.InteropServices.Guid("491cf2f7-a33b-4884-9e90-2b9db47f57fe")]
  public class WebCamCommand : Command
  {
    public override string EnglishName
    {
      get { return "WebCam"; }
    }

    protected override Result RunCommand(RhinoDoc doc, RunMode mode)
    {
      var panel_id = WebCamPanel.PanelId;
      var visible = Panels.IsPanelVisible(panel_id);

      var prompt = (visible)
        ? "WebCam panel is visible. New value"
        : "WebCam panel is hidden. New value";

      var go = new GetOption();
      go.SetCommandPrompt(prompt);
      var hide_index = go.AddOption("Hide");
      var show_index = go.AddOption("Show");
      var toggle_index = go.AddOption("Toggle");

      go.Get();
      if (go.CommandResult() != Result.Success)
        return go.CommandResult();

      var option = go.Option();
      if (null == option)
        return Result.Failure;

      var index = option.Index;

      if (index == hide_index)
      {
        if (visible)
          Panels.ClosePanel(panel_id);
      }
      else if (index == show_index)
      {
        if (!visible)
          Panels.OpenPanel(panel_id);
      }
      else if (index == toggle_index)
      {
        if (visible)
          Panels.ClosePanel(panel_id);
        else
          Panels.OpenPanel(panel_id);
      }

      return Result.Success;
    }
  }
}
