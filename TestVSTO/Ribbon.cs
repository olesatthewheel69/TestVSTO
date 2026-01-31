using Microsoft.Office.Tools.Ribbon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TestVSTO
{
    public partial class Ribbon
    {
        private void Ribbon_Load(object sender, RibbonUIEventArgs e)
        {

        }

        private void btnTogglePanel_Click(object sender, RibbonControlEventArgs e)
        {
            var taskPane = Globals.ThisAddIn.TaskPane;
            taskPane.Visible = !taskPane.Visible;
        }
    }
}
