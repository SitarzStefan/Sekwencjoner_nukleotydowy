using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Sekwencjoner_nukleotydowy
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public void ButtonClicked(object sender, RoutedEventArgs args)
        {
            string dna = InputDNA.Text?.ToUpper() ?? "";

            Dictionary<string, int> counts = new Dictionary<string, int>();

            for (int i = 0; i <= dna.Length - 4; i++)
            {
                string fragment = dna.Substring(i, 4);

                
                if (!Regex.IsMatch(fragment, "^[ACGT]+$"))
                    continue;

                if (counts.ContainsKey(fragment))
                    counts[fragment]++;
                else
                    counts[fragment] = 1;
            }

            string result = "";

            foreach (var kv in counts)
            {
                result += $"{kv.Key}: {kv.Value}\n";
            }

            Output.Text = result;
        }
    }
}