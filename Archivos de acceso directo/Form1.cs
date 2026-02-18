using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Archivos_de_acceso_directo
{
    public partial class Form1 : Form
    {
        // Fixed-record layout
        // ID (4 bytes) + Name (30 chars * 2 bytes UTF-16) + Age (4 bytes) = 68 bytes
        const int NAME_CHARS = 30;
        const int NAME_BYTES = NAME_CHARS * 2;
        const int RECORD_SIZE = 4 + NAME_BYTES + 4; // 68
        string fileName = "direct_database.dat";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            // Load list of records on startup
            LoadRecords();
        }

        // Simple container used by the ListBox
        private class RecordItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int Age { get; set; }
            public long Position { get; set; }
            public override string ToString() => $"{Id}: {Name} ({Age})";
        }

        private void LoadRecords()
        {
            listBoxRecords?.Items.Clear();
            if (!File.Exists(fileName)) return;

            using (FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Read))
            using (BinaryReader reader = new BinaryReader(fs, Encoding.Unicode))
            {
                long count = fs.Length / RECORD_SIZE;
                for (int i = 0; i < count; i++)
                {
                    long pos = i * RECORD_SIZE;
                    fs.Seek(pos, SeekOrigin.Begin);
                    int id = reader.ReadInt32();
                    byte[] nameBytes = reader.ReadBytes(NAME_BYTES);
                    string name = Encoding.Unicode.GetString(nameBytes).TrimEnd('\0').Trim();
                    int age = reader.ReadInt32();
                    if (id != 0)
                        listBoxRecords.Items.Add(new RecordItem { Id = id, Name = name, Age = age, Position = pos });
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int? maybeId = PromptForId("Eliminar registro - ingrese ID");
                if (!maybeId.HasValue) return;
                int id = maybeId.Value;

                long position = (id - 1) * RECORD_SIZE;
                if (!File.Exists(fileName))
                {
                    MessageBox.Show("Archivo no existe.");
                    return;
                }

                using (FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Write))
                {
                    if (position >= fs.Length)
                    {
                        MessageBox.Show("Registro fuera de rango.");
                        return;
                    }

                    fs.Seek(position, SeekOrigin.Begin);
                    using (BinaryWriter writer = new BinaryWriter(fs))
                    {
                        // Overwrite with zeros/defaults: id=0, name padded, age=0
                        writer.Write(0);
                        // write fixed-size name buffer
                        var emptyName = new string('\0', NAME_CHARS);
                        var nameBytes = Encoding.Unicode.GetBytes(emptyName);
                        writer.Write(nameBytes);
                        writer.Write(0);
                    }
                }

                MessageBox.Show("Registro eliminado.");
                ClearInputs();
                LoadRecords();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // OPERATION: SAVE (Calculate position and write)
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtID.Text, out int id) || id <= 0)
                {
                    MessageBox.Show("ID inválido.");
                    return;
                }

                // MATH: The position is calculated directly based on the ID
                long position = (id - 1) * RECORD_SIZE;

                using (FileStream fs = new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.Write))
                {
                    fs.Seek(position, SeekOrigin.Begin); // JUMP directly to the byte

                    using (BinaryWriter writer = new BinaryWriter(fs))
                    {
                        writer.Write(id);
                        // write fixed-size name buffer (NAME_CHARS)
                        var name = txtName.Text ?? string.Empty;
                        if (name.Length > NAME_CHARS) name = name.Substring(0, NAME_CHARS);
                        var padded = name.PadRight(NAME_CHARS, '\0');
                        var nameBytes = Encoding.Unicode.GetBytes(padded);
                        if (nameBytes.Length != NAME_BYTES)
                        {
                            // ensure exact length
                            Array.Resize(ref nameBytes, NAME_BYTES);
                        }
                        writer.Write(nameBytes);

                        if (!int.TryParse(txtAge.Text, out int age)) age = 0;
                        writer.Write(age);
                    }
                }
                MessageBox.Show($"Saved at byte: {position}");
                LoadRecords();
                ClearInputs();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        // OPERATION: SEARCH (Instant access, no loops!)
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                int? maybeId = PromptForId("Buscar registro - ingrese ID");
                if (!maybeId.HasValue) return;
                int idToFind = maybeId.Value;
                long position = (idToFind - 1) * RECORD_SIZE;

                if (!File.Exists(fileName)) return;

                using (FileStream fs = new FileStream(fileName, FileMode.Open))
                {
                    // Check if the record could exist within the file length
                    if (position >= fs.Length)
                    {
                        MessageBox.Show("Record position is out of bounds.");
                        return;
                    }

                    fs.Seek(position, SeekOrigin.Begin);
                    using (BinaryReader reader = new BinaryReader(fs, Encoding.Unicode))
                    {
                        int id = reader.ReadInt32();

                        if (id == 0)
                        { // Assuming 0 means empty space
                            MessageBox.Show("Empty record.");
                            return;
                        }

                        byte[] nameBytes = reader.ReadBytes(NAME_BYTES);
                        string name = Encoding.Unicode.GetString(nameBytes).Trim('\0').Trim();
                        int age = reader.ReadInt32();

                        txtName.Text = name;
                        txtAge.Text = age.ToString();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Not found: " + ex.Message); }
        }

        // Helper to force strings to be fixed-length
        private string FixString(string text, int length)
        {
            if (text.Length > length) return text.Substring(0, length);
            return text.PadRight(length);
        }

        private void ClearInputs()
        {
            txtID.Clear(); txtName.Clear(); txtAge.Clear();
        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtAge_TextChanged(object sender, EventArgs e)
        {

        }

        private void listBoxRecords_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxRecords.SelectedItem is RecordItem item)
            {
                txtID.Text = item.Id.ToString();
                txtName.Text = item.Name;
                txtAge.Text = item.Age.ToString();
            }
        }

        private int? PromptForId(string title)
        {
            using (Form prompt = new Form())
            {
                prompt.Width = 300;
                prompt.Height = 150;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.Text = title;
                prompt.StartPosition = FormStartPosition.CenterParent;

                Label textLabel = new Label() { Left = 10, Top = 10, Text = "ID:" };
                TextBox inputBox = new TextBox() { Left = 50, Top = 10, Width = 200 };
                Button confirmation = new Button() { Text = "OK", Left = 50, Width = 80, Top = 40, DialogResult = DialogResult.OK };
                Button cancel = new Button() { Text = "Cancelar", Left = 140, Width = 80, Top = 40, DialogResult = DialogResult.Cancel };
                confirmation.Click += (s, e) => { prompt.Close(); };
                prompt.Controls.Add(confirmation);
                prompt.Controls.Add(cancel);
                prompt.Controls.Add(textLabel);
                prompt.Controls.Add(inputBox);
                prompt.AcceptButton = confirmation;
                prompt.CancelButton = cancel;

                var dr = prompt.ShowDialog(this);
                if (dr == DialogResult.OK)
                {
                    if (int.TryParse(inputBox.Text, out int id) && id > 0) return id;
                    MessageBox.Show("ID inválido.");
                }
                return null;
            }
        }
    }
}