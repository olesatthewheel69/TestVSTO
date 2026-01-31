using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TestVSTO
{
    public partial class TaskPaneControl : UserControl
    {
        public TaskPaneControl()
        {
            InitializeComponent();

            var app = Globals.ThisAddIn.Application;

            // When user opens existing document
            app.DocumentOpen += (Microsoft.Office.Interop.Word.Document doc) => SetDocumentDefaults();

            // When user creates new document
            ((Microsoft.Office.Interop.Word.ApplicationEvents4_Event)app).NewDocument +=
                (Microsoft.Office.Interop.Word.Document doc) => SetDocumentDefaults();

            // If document already open (user opened file directly)
            if (app.Documents.Count > 0)
            {
                SetDocumentDefaults();
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            var app = Globals.ThisAddIn.Application;
            var doc = app.ActiveDocument;

            if (doc == null || string.IsNullOrEmpty(txtContent.Text))
                return;

            // Insert new paragraph with text
            var para = doc.Content.Paragraphs.Add();
            para.Range.Text = txtContent.Text;
            para.Range.InsertParagraphAfter();

            // Clear textbox
            txtContent.Clear();
        }

        private void SetDocumentDefaults()
        {
            var app = Globals.ThisAddIn.Application;
            var doc = app.ActiveDocument;

            if (doc == null) return;

            // Modify the "Normal" style - affects whole document
            var normalStyle = doc.Styles[Microsoft.Office.Interop.Word.WdBuiltinStyle.wdStyleNormal];

            normalStyle.Font.Name = "Times New Roman";
            normalStyle.Font.Size = 14;
            normalStyle.ParagraphFormat.FirstLineIndent = app.CentimetersToPoints(1.25f);
            normalStyle.ParagraphFormat.Alignment = Microsoft.Office.Interop.Word.WdParagraphAlignment.wdAlignParagraphJustify;
            normalStyle.ParagraphFormat.SpaceAfter = 0;
            normalStyle.ParagraphFormat.SpaceBefore = 0;
            normalStyle.ParagraphFormat.LineSpacingRule = Microsoft.Office.Interop.Word.WdLineSpacing.wdLineSpaceSingle;
        }
    }
}
