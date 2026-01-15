using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using GymBUL.Implementations;

namespace GymAPP.Forms
{
    public partial class RevenueForm : Form
    {
        
        public RevenueForm()
        {
            InitializeComponent();

            dtFrom.Value = DateTime.Today.AddYears(-1);
            dtTo.Value = DateTime.Today.AddYears(1);

            
        }


        
        

        private void btnView_Click(object sender, EventArgs e)
        {
            
        }

        private void RevenueForm_Load(object sender, EventArgs e)
        {

        }
    }
}
