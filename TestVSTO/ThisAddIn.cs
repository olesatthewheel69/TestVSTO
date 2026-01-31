using Microsoft.Office.Interop.Word;
using Microsoft.Office.Tools.Word;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Microsoft.Office.Tools;
using Office = Microsoft.Office.Core;
using Word = Microsoft.Office.Interop.Word;

namespace TestVSTO
{
    public partial class ThisAddIn
    {
        public CustomTaskPane TaskPane;
        private void ThisAddIn_Startup(object sender, System.EventArgs e)
        {
            var control = new TaskPaneControl();
            TaskPane = CustomTaskPanes.Add(control, "Coursework");
            TaskPane.Width = 250;
            TaskPane.Visible = true;
        }

        private void ThisAddIn_Shutdown(object sender, System.EventArgs e)
        {
        }

        private void InternalStartup()
        {
            Startup += new System.EventHandler(ThisAddIn_Startup);
            Shutdown += new System.EventHandler(ThisAddIn_Shutdown);
        }
    }
}
