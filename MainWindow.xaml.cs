using System;
using System.Data;   
using System.Windows;
using System.Windows.Controls;

namespace IPhoneCalculator
{
    public partial class MainWindow : Window
    {
        private bool newEntry = false;

        public MainWindow()
        {
            InitializeComponent();
        }

        
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string content = (sender as Button).Content.ToString();

            
            if (newEntry)
            {
                txtDisplay.Text = "0";
                newEntry = false;
            }

            
            if (txtDisplay.Text == "0" && content != ".")
            {
                txtDisplay.Text = content;
            }
            else
            {
               
                txtDisplay.Text += content;
            }
        }

       
        private void Equal_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string expr = txtDisplay.Text
                    .Replace("×", "*")
                    .Replace("÷", "/")
                    .Replace("−", "-");

                var result = new DataTable().Compute(expr, "");
                txtDisplay.Text = Convert.ToDouble(result).ToString();
                newEntry = true;
            }
            catch
            {
                txtDisplay.Text = "Error";
                newEntry = true;
            }
        }

        
        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            txtDisplay.Text = "0";
        }

        
        private void Sign_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string txt = txtDisplay.Text;
                double val = Convert.ToDouble(new DataTable().Compute(txt, ""));
                txtDisplay.Text = (-val).ToString();
            }
            catch
            {
                txtDisplay.Text = "Error";
            }
        }

       
        private void Percent_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string txt = txtDisplay.Text;
                double val = Convert.ToDouble(new DataTable().Compute(txt, ""));
                txtDisplay.Text = (val / 100).ToString();
            }
            catch
            {
                txtDisplay.Text = "Error";
            }
        }
    }
}
