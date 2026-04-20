using System;
using System.Windows;
using NAudio.Wave;

namespace radioApp
{
    public partial class MainWindow : Window
    {
        private IWavePlayer? outputDevice;
        private MediaFoundationReader? audioFile;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                outputDevice = new WaveOutEvent();
                audioFile = new MediaFoundationReader(urlBox.Text);

                outputDevice.Init(audioFile);
                outputDevice.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Stop_Click(object sender, RoutedEventArgs e)
        {
            outputDevice?.Stop();
            audioFile?.Dispose();
            outputDevice?.Dispose();
        }
    }
}
