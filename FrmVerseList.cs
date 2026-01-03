using System;
using System.IO;
using System.Windows.Forms;

namespace YourNamespace
{
    public partial class FrmVerseList : Form
    {
        private string fileFilter = "Text Files (*.txt)|*.txt|JSON Files (*.json)|*.json|CSV Files (*.csv)|*.csv";
        private VerseLogic _verseLogic;

        public FrmVerseList()
        {
            //InitializeComponent();
            _verseLogic = new VerseLogic();
        }

        /// <summary>
        /// Handles the Save menu item click event.
        /// Opens SaveFileDialog, saves data, and shows result.
        /// </summary>
        private void TsmSaveClickEH(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Title = "Save Verses";
                saveFileDialog.Filter = fileFilter;

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filename = saveFileDialog.FileName;
                    string result = _verseLogic.WriteVersesToFile(filename);
                    MessageBox.Show(result);
                }
            }
        }

        /// <summary>
        /// Handles the Load menu item click event.
        /// Opens OpenFileDialog, loads data, and shows result.
        /// </summary>
        private void TsmLoadClickEH(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Load Verses";
                openFileDialog.Filter = fileFilter;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filename = openFileDialog.FileName;
                    string result = _verseLogic.ReadVersesFromFile(filename);
                    MessageBox.Show(result);

                    // Refresh your UI (DataGrid, etc.) here if needed
                }
            }
        }
    }
}