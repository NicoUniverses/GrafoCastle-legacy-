using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;





namespace Database
{
    public partial class ListMuestrasForm : Form
    {
        public ListMuestrasForm()
        {
            InitializeComponent();
        }

        private void ListMuestrasForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'databaseGrafoCastleDataSet2.Muestra' table. You can move, or remove it, as needed.
            this.muestraTableAdapter1.Fill(this.databaseGrafoCastleDataSet2.Muestra);
           
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 7)
            {
                string filePath = this.dataGridView1.Rows[e.RowIndex].Cells[6].FormattedValue.ToString();
                Form form = new ViewMuestraForm();
                
            }
        }

       
    }
}
