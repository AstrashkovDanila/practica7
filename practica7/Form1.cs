using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;
using practica7.ModelEF;

namespace practica7
{
    public partial class Form1 : Form
    {
        private Model1 model;
        public Form1()
        {
            InitializeComponent();
            model = new Model1();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            StartLoadData();
        }

        private void usersBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            SaveData();
        }

        private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        {
            SaveData();
        }
        private void StartLoadData()
        {
            model.Users.Load();
            usersBindingSource.DataSource = model.Users.Local.ToBindingList();
        }
        private void SaveData()
        {
            try
            {
                usersBindingSource.EndEdit();
                usersBindingSource.ResetBindings(true);
                model.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                StartLoadData();
            }
        }
    }
}
