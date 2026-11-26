using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Xml.Serialization;

namespace Notatki_wpf
{
    public partial class MainWindow : Window
    {
        List<string> notatki = new List<string>();
        string sciezkaPliku = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "notatki.xml");

        public MainWindow()
        {
            InitializeComponent();
            WczytajPlik();
        }

        void WczytajPlik()
        {
            if (File.Exists(sciezkaPliku))
            {
                try
                {
                    XmlSerializer ser = new XmlSerializer(typeof(List<string>));
                    using (StreamReader sr = new StreamReader(sciezkaPliku))
                    {
                        notatki = (List<string>)ser.Deserialize(sr);
                    }
                    OdswiezListe();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Blad wczytywania: " + ex.Message);
                }
            }
        }

        void OdswiezListe()
        {
            lstNotatki.Items.Clear();
            foreach (string n in notatki)
            {
                lstNotatki.Items.Add(n);
            }
        }

        private void BtnDodaj_Click(object sender, RoutedEventArgs e)
        {
            DodajWindow okno = new DodajWindow();
            okno.Owner = this;
            if (okno.ShowDialog() == true)
            {
                if (!string.IsNullOrWhiteSpace(okno.NowaNotatka))
                {
                    notatki.Add(okno.NowaNotatka);
                    OdswiezListe();
                }
            }
        }

        private void BtnZapisz_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "Plik XML (*.xml)|*.xml";
            dlg.FileName = "notatki.xml";

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    XmlSerializer ser = new XmlSerializer(typeof(List<string>));
                    using (StreamWriter sw = new StreamWriter(dlg.FileName))
                    {
                        ser.Serialize(sw, notatki);
                    }
                    MessageBox.Show("Zapisano");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Blad zapisu: " + ex.Message);
                }
            }
        }
    }
}