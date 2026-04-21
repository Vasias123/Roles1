using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Roles.ModelFolder;

namespace Roles
{
    public partial class FormDirector : Form
    {
        public FormDirector()
        {
            InitializeComponent();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FormDirector_Load(object sender, EventArgs e)
        {
            ModelEF model = new ModelEF();
            labelNames.Text = FormAuthorization.Enter_user.First_Name + " " + FormAuthorization.Enter_user.Second_Name;
            labelRole.Text = model.Roles.First(x => x.ID == FormAuthorization.Enter_user.RoleID).Name;
            pictureBox1.Image = Image.FromFile(@"Photo\" + FormAuthorization.Enter_user.Pictures);
        }
    }
}
