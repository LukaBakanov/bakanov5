using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using bakanov5.FolderName;

namespace bakanov5
{
    public partial class Form1AddUsers : Form
    {
        public Form1AddUsers()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2Authorization form2 = new Form2Authorization();
            form2.ShowDialog();
        }

        ModelEF model = new ModelEF();

        void StartLoad()
        {
            dataGridView1.DataSource = model.UsersHash.ToList();
        }

        private void Form1AddUsers_Load(object sender, EventArgs e)
        {
            StartLoad();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (LoginTextBox.Text == "" || passwordTextBox.Text == "" || firstNameTextBox.Text == "")
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            UsersHash usersHash = new UsersHash();
            usersHash.Login = LoginTextBox.Text;
            usersHash.Password = SHA256Builder.ConvertToHash(passwordTextBox.Text);
            usersHash.FirstName = firstNameTextBox.Text;
            try
            {
                model.UsersHash.Add(usersHash);
                model.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            finally
            {
                StartLoad();
            }

            LoginTextBox.Text = "";
            passwordTextBox.Text = "";
            firstNameTextBox.Text = "";
            MessageBox.Show("Данные добавлены");
        }
    }
}
