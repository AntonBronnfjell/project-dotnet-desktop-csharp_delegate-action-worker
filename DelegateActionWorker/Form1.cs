using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DelegateActionWorker
{
    public partial class Form1 : Form
    {
        classWorker[] WorkerArray;
        classWorker classWorker = new classWorker();
        public Form1()
        {
            InitializeComponent();
            this.button1.Click += Button1_Click;
            WorkerArray = new classWorker[] 
            {
                new classWorker(123, "Josue Chino", new DateTime(1998,2,3)), 
                new classWorker(242, "Jorge Chino", new DateTime(1998, 2, 3)),
                new classWorker(054, "Alonso Chino", new DateTime(1998,2,3)),
                new classWorker(324, "Edgar Chino", new DateTime(1998,2,3)),
                new classWorker(142, "Pancho Chino", new DateTime(1998,2,3))
            };

            for (int i = 0; i < WorkerArray.Length; i++)
            {
                richTextBox1.Text += WorkerArray[i].ToString();
            }
        }

        private void Print()
        {
            for (int i = 0; i < WorkerArray.Length; i++)
            {
                richTextBox1.Text += WorkerArray[i].ToString();
            }
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            classWorker._WorkerDelegate = classWorker.CompareID;
            classWorker.Sorted(WorkerArray);
            Print();
        }
    }
}
