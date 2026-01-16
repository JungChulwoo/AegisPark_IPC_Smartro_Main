using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SMTWpfApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 

    public partial class MainWindow : Window
    {
        public static int MaxLines = 100;
        public bool nowLogWrite = false;

        public MainWindow()
        {
            InitializeComponent();

            CurMessage.MaxLines = MaxLines;
            
            SMTTask task = new SMTTask();
            task.MainInstanse = this;
        }

        public async void SetCurMessage(string message)
        {
            while (nowLogWrite)
            {
                await Task.Delay(100);
            }

            nowLogWrite = true;

            string logMessage = await LogWrite(message);

            await Task.Run(() => {
                try
                {
                    if (this.CurMessage.LineCount == MaxLines)
                    {
                        this.CurMessage.Text = this.CurMessage.Text.Remove(0, 1);
                    }

                    this.CurMessage.AppendText(logMessage);
                }
                catch (Exception ex)
                {
                    string msg = ex.Message;
                }
            });

            nowLogWrite = false;
        }

        public async Task<string> LogWrite(string sLogString, string sFileName = "Log_SMT_")
        {
            DateTime now = DateTime.Now;

            string DirPath = Environment.CurrentDirectory + @"\Log";
            string FilePath = DirPath + @"\" + sFileName + "_" + now.ToString("yyyyMMdd") + ".log";
            string temp = string.Format("[{0}] {1}", now, sLogString);


            DirectoryInfo di = new DirectoryInfo(DirPath);
            FileInfo fi = new FileInfo(FilePath);

            try
            {
                if (!di.Exists) Directory.CreateDirectory(DirPath);
                if (!fi.Exists)
                {
                    using (StreamWriter sw = new StreamWriter(FilePath))
                    {
                        
                        sw.WriteLine(temp);
                        // sw.WriteLine("---------------------------------------------------------------------" + Environment.NewLine);
                        sw.Close();

                        if (this.CurMessage.LineCount == MaxLines)
                        {
                            this.CurMessage.Text = this.CurMessage.Text.Remove(0, 1);
                        }

                        this.CurMessage.AppendText(temp);
                    }
                }
                else
                {
                    using (StreamWriter sw = System.IO.File.AppendText(FilePath))
                    {
                        sw.WriteLine(temp);
                        // sw.WriteLine("---------------------------------------------------------------------" + Environment.NewLine);
                        sw.Close();

                        if (this.CurMessage.LineCount == MaxLines)
                        {
                            this.CurMessage.Text = this.CurMessage.Text.Remove(0, 1);
                        }

                        this.CurMessage.AppendText(temp);
                    }
                }
            }
            catch (Exception ex)
            {
                
            }
                       

            return temp;
        }
    }

}