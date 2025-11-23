using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace proyecto_12
{
    public class NotepadApp : Form
    {
        private TextBox textBox;
        private MenuStrip menuStrip;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
        private string currentFile = "";

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new NotepadApp());
        }

        public NotepadApp()
        {
            BuildNotepad();
        }

        private void BuildNotepad()
        {
            this.Text = "Bloc de Notas - Proyecto 12";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Menu Strip
            menuStrip = new MenuStrip();

            // Archivo
            ToolStripMenuItem fileMenu = new ToolStripMenuItem("Archivo");
            ToolStripMenuItem newItem = new ToolStripMenuItem("Nuevo", null, (s, e) => NewFile());
            ToolStripMenuItem openItem = new ToolStripMenuItem("Abrir", null, (s, e) => OpenFile());
            ToolStripMenuItem saveItem = new ToolStripMenuItem("Guardar", null, (s, e) => SaveFile());
            ToolStripMenuItem saveAsItem = new ToolStripMenuItem("Guardar Como", null, (s, e) => SaveAsFile());
            ToolStripMenuItem exitItem = new ToolStripMenuItem("Salir", null, (s, e) => Application.Exit());

            fileMenu.DropDownItems.AddRange(new ToolStripItem[] { newItem, openItem, saveItem, saveAsItem, new ToolStripSeparator(), exitItem });

            // Editar
            ToolStripMenuItem editMenu = new ToolStripMenuItem("Editar");
            ToolStripMenuItem cutItem = new ToolStripMenuItem("Cortar", null, (s, e) => textBox.Cut());
            ToolStripMenuItem copyItem = new ToolStripMenuItem("Copiar", null, (s, e) => textBox.Copy());
            ToolStripMenuItem pasteItem = new ToolStripMenuItem("Pegar", null, (s, e) => textBox.Paste());

            editMenu.DropDownItems.AddRange(new ToolStripItem[] { cutItem, copyItem, pasteItem });

            menuStrip.Items.AddRange(new ToolStripItem[] { fileMenu, editMenu });

            // Área de texto
            textBox = new TextBox();
            textBox.Multiline = true;
            textBox.Location = new Point(0, 25);
            textBox.Size = new Size(784, 530);
            textBox.ScrollBars = ScrollBars.Both;
            textBox.Font = new Font("Consolas", 11);
            textBox.TextChanged += (s, e) => UpdateStatus();

            // Status Strip
            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            statusLabel.Text = "Listo";
            statusStrip.Items.Add(statusLabel);

            this.Controls.AddRange(new Control[] { menuStrip, textBox, statusStrip });
            this.MainMenuStrip = menuStrip;

            UpdateStatus();
        }

        private void NewFile()
        {
            if (!string.IsNullOrEmpty(textBox.Text))
            {
                DialogResult result = MessageBox.Show("¿Guardar cambios?", "Bloc de Notas",
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                    SaveFile();
                else if (result == DialogResult.Cancel)
                    return;
            }

            textBox.Clear();
            currentFile = "";
            this.Text = "Bloc de Notas - Proyecto 12";
            UpdateStatus();
        }

        private void OpenFile()
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Archivos de texto|*.txt|Todos los archivos|*.*";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    textBox.Text = File.ReadAllText(dialog.FileName);
                    currentFile = dialog.FileName;
                    this.Text = "Bloc de Notas - " + Path.GetFileName(currentFile);
                    UpdateStatus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al abrir archivo: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SaveFile()
        {
            if (string.IsNullOrEmpty(currentFile))
                SaveAsFile();
            else
            {
                try
                {
                    File.WriteAllText(currentFile, textBox.Text);
                    UpdateStatus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SaveAsFile()
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Archivos de texto|*.txt|Todos los archivos|*.*";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                currentFile = dialog.FileName;
                SaveFile();
                this.Text = "Bloc de Notas - " + Path.GetFileName(currentFile);
            }
        }

        private void UpdateStatus()
        {
            int chars = textBox.Text.Length;
            int lines = textBox.Lines.Length;
            statusLabel.Text = $"Caracteres: {chars} | Líneas: {lines}";
        }
    }
}