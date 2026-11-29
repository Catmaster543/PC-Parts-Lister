using Pc_parts_lister.bin;
using Pc_parts_lister.Resources;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.Remoting.Messaging;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace Pc_parts_lister
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Component> Components { get; set; }

        public ObservableCollection<PossibleParameter> PossibleParameters { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            Components = new ObservableCollection<Component>();
            Components = DataStorage.LoadComponents();

            PossibleParameters = new ObservableCollection<PossibleParameter>();
            PossibleParameters = DataStorage.LoadParameters();

            Update_Panel.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ffff0070"));

            Updater updater = new Updater();
            updater.CheckUpdate(Update_Panel, Version_Run, UpdateLink_Hyperlink);

            DataContext = this;
        }

        private void Pridat(object sender, RoutedEventArgs e)
        {
            var window = new Add_part(PossibleParameters);

            if (window.ShowDialog() == true)
            {
                Components.Add(window.Komponenta);
            }
        }

        private void Hledat(object sender, RoutedEventArgs e)
        {
            Lookup_window window = new Lookup_window(Components, PossibleParameters);
            window.Show();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            DataStorage.SaveComponents(Components);
            DataStorage.SaveParameters(PossibleParameters);
        }

        private void ParameterButton_Click(object sender, RoutedEventArgs e)
        {
            Edit_Parameters_window parameter_edit_window = new Edit_Parameters_window(PossibleParameters);
            parameter_edit_window.Show();
        }

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            Settings_window settings_window = new Settings_window();
            settings_window.Show();
        }

        private void UpdateLink_ReqNav(object sender, RequestNavigateEventArgs e)
        {
            ProcessStartInfo processStartInfo = new ProcessStartInfo(e.Uri.ToString());
            processStartInfo.UseShellExecute = true;
            Console.WriteLine("Opening the latest release..");
            Process.Start(processStartInfo);
        }
    }

    public class Component
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Favorited { get; set; }

        private string imagePath;
        public string ImagePath
        {
            get => imagePath;
            set
            {
                imagePath = value;
                OnPropertyChanged(); 
                OnPropertyChanged(nameof(FullImagePath));
            }
        }

        public string FullImagePath
        {
            get
            {
                if (string.IsNullOrEmpty(ImagePath))
                    return null;

                return Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    ImagePath);
            }
        }
        public string favoriteIcon
        {
            get
            {
                if (Favorited)
                {
                    return "pack://application:,,,/favorite_button_on.png";
                }
                else
                {
                    return "pack://application:,,,/favorite_button.png";
                }
            }
        }
        public List<string> imagePaths { get; set; } = new List<string>(1);

        public List<Parameter> parameters { get; set; } = new List<Parameter>(); 
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class Parameter
    {
        public string Name { get; set; }
        public string ID { get; set; }
        public string Value { get; set; }
        public Type type { get; set; }
        public enum Type
        {
            Number,
            String,
            Boolean
        }
    }

    public class PossibleParameter : Parameter
    {
        // Nastavení pravidel
        public bool list { get; set; }
        public bool customWriting { get; set; }
        public string intSufix { get; set; }
        public List<string> values { get; set; }
        public string requiredType { get; set; }
        public List<ParameterRule> parameterRules { get; set; }

        public void WriteDefaults(ref ObservableCollection<PossibleParameter> parameters)
        {
            PossibleParameter typeParameter = new PossibleParameter();
            typeParameter.Name = Strings.Type;
            typeParameter.ID = "Type";
            typeParameter.values = new List<string>();
            typeParameter.values.Add(Strings.CPU);
            typeParameter.values.Add(Strings.GPU);
            typeParameter.values.Add(Strings.RAM);
            typeParameter.values.Add(Strings.Mb);
            typeParameter.values.Add(Strings.Disc);
            typeParameter.values.Add(Strings.PSU);
            typeParameter.values.Add(Strings.Case);
            typeParameter.values.Add(Strings.Other);
            typeParameter.type = Parameter.Type.String;
            typeParameter.customWriting = false;
            typeParameter.list = true;
            parameters.Add(typeParameter);

            PossibleParameter countParameter = new PossibleParameter();
            countParameter.Name = Strings.Count;
            countParameter.ID = "Count";
            countParameter.type = PossibleParameter.Type.Number;
            parameters.Add(countParameter);

            PossibleParameter statusParameter = new PossibleParameter();
            statusParameter.Name = Strings.Status;
            statusParameter.ID = "Status";
            statusParameter.values = new List<string>();
            statusParameter.values.Add(Strings.Working);
            statusParameter.values.Add(Strings.Ok);
            statusParameter.values.Add(Strings.Critical);
            statusParameter.values.Add(Strings.Broken);
            statusParameter.values.Add(Strings.Fixed);
            statusParameter.type = PossibleParameter.Type.String;
            statusParameter.customWriting = false;
            statusParameter.list = true;
            parameters.Add(statusParameter);

            PossibleParameter manuParameter = new PossibleParameter();
            manuParameter.Name = Strings.Manufacturer;
            manuParameter.ID = "Manufacturer";
            manuParameter.values = new List<string>();
            manuParameter.values.Add("MSI");
            manuParameter.values.Add("Gigabyte");
            manuParameter.type = Parameter.Type.String;
            manuParameter.list = true;
            manuParameter.customWriting = true;
            parameters.Add(manuParameter);

            PossibleParameter serParameter = new PossibleParameter();
            serParameter.Name = Strings.Series;
            serParameter.ID = "Series";
            serParameter.values = new List<string>();
            serParameter.values.Add("Core");
            serParameter.values.Add("Atom");
            serParameter.type = Parameter.Type.String;
            parameters.Add(serParameter);

            PossibleParameter subSerParameter = new PossibleParameter();
            subSerParameter.Name = Strings.SubSeries;
            subSerParameter.ID = "Subseries";
            subSerParameter.type = Parameter.Type.String;
            parameters.Add(subSerParameter);

            PossibleParameter modelParameter = new PossibleParameter();
            modelParameter.Name = Strings.Model;
            modelParameter.ID = "Model";
            modelParameter.type = Parameter.Type.String;
            parameters.Add(modelParameter);

            PossibleParameter capParameter = new PossibleParameter();
            capParameter.Name = Strings.Capacity;
            capParameter.ID = "Capacity";
            capParameter.type = Parameter.Type.Number;
            parameters.Add(capParameter);

            PossibleParameter subTypeParameter = new PossibleParameter();
            subTypeParameter.Name = Strings.SubType;
            subTypeParameter.ID = "Subtype";
            subTypeParameter.type = Parameter.Type.String;
            parameters.Add(subTypeParameter);

            PossibleParameter powerParameter = new PossibleParameter();
            powerParameter.Name = Strings.Power;
            powerParameter.ID = "Power";
            powerParameter.type = Parameter.Type.Number;
            parameters.Add(powerParameter);
        }
    }

    public class ParameterRule
    {
        public Parameter dependentParameter { get; set; }
        public string value { get; set; }
    }

    public class RulesJudge
    {
        ObservableCollection<ParameterRule> rules;
        public ObservableCollection<PossibleParameter> EvaluateRules(ObservableCollection<PossibleParameter> possibleParameters, List<PossibleParameter> selectedParameters)
        {
            ObservableCollection<PossibleParameter> returnParameters = new ObservableCollection<PossibleParameter>();
            foreach (PossibleParameter possibleParameter in possibleParameters)
            {
                bool foundDependent = false;
                //Check if the parameter EVEN has rules
                if (possibleParameter.parameterRules != null && possibleParameter.parameterRules.Count > 0)
                {
                    int foundRules = 0;
                    //Foreach parameter rule within the currently checked parameter
                    foreach (ParameterRule parameterRule in possibleParameter.parameterRules)
                    {
                        if (parameterRule.value != null && parameterRule.value.Length != 0)
                        {
                            foreach (PossibleParameter selectedParameter in selectedParameters)
                            {
                                //Checking if the parameter value matches the one of selected ones
                                if (selectedParameter.ID == parameterRule.dependentParameter.ID)
                                {
                                    if (selectedParameter.Value == parameterRule.value && !returnParameters.Contains(selectedParameter))
                                    {
                                        foundDependent = true;
                                        foundRules++;
                                    }
                                }
                            } 
                        }
                        else
                        {
                            foundDependent = true;
                            foundRules++;
                        }
                    }
                    if (foundRules == possibleParameter.parameterRules.Count)
                    {
                        returnParameters.Add(possibleParameter);
                    }
                }
                else
                {
                    foundDependent = true;
                    returnParameters.Add(possibleParameter);
                }
                if (!foundDependent)
                {
                    break;
                }
            }
            return returnParameters;
        } 
    }

    public class Updater
    {
        HttpClient httpClient = new HttpClient();

        public async Task CheckUpdate(StackPanel updatePanel, Run updateRun, Hyperlink updateHyperlink)
        {
            httpClient.DefaultRequestHeaders.Add("User-Agent", "User-Agent");
            var result = await httpClient.GetAsync("https://api.github.com/repos/Catmaster543/PC-Parts-Lister/releases/latest");
            HttpResponseMessage response = result;
            Console.WriteLine(response.IsSuccessStatusCode);
            string output = await response.Content.ReadAsStringAsync();
            JsonDocument jsonDoc = JsonDocument.Parse(output);
            Console.WriteLine(jsonDoc.RootElement.GetProperty("tag_name"));
            string newVersionS = jsonDoc.RootElement.GetProperty("tag_name").ToString();
            newVersionS = newVersionS.Substring(1);
            Version newVersion = new Version(newVersionS);
            Version currentVersion = new Version(1, 1, 0);

            updatePanel.Visibility = Visibility.Visible;
            updateRun.Text = newVersion.ToString();
            updateHyperlink.NavigateUri = new Uri(jsonDoc.RootElement.GetProperty("html_url").ToString());

            if (currentVersion.CompareTo(newVersion) < 0)
            {
                //Current version is older than published release - aka. update time
                updatePanel.Visibility = Visibility.Visible;
                updateRun.Text = newVersion.ToString();
                updateHyperlink.NavigateUri = new Uri(jsonDoc.RootElement.GetProperty("html_url").ToString());
            }
            else if (currentVersion.CompareTo(newVersion) == 0)
            {
                //Current version is the same as the published release
            }
            else if (currentVersion.CompareTo(newVersion) > 0)
            {
                //Current version is newer than the published release
            }
        }
    }

    public static class DataStorage
    {
        private static string FolderPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Pc_Parts_Lister");

        private static string ComponentFilePath = System.IO.Path.Combine(FolderPath, "components.json");
        private static string ParametersFilePath = System.IO.Path.Combine(FolderPath, "parameters.json");
        
        public static void SaveComponents(IEnumerable<Component> components)
        {
            Directory.CreateDirectory(FolderPath);

            var json = JsonSerializer.Serialize(components, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(ComponentFilePath, json);
        }

        public static void SaveParameters(IEnumerable<PossibleParameter> parameters)
        {
            Directory.CreateDirectory(FolderPath);

            var json = JsonSerializer.Serialize(parameters, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(ParametersFilePath, json);
        }

        public static ObservableCollection<Component> LoadComponents()
        {
            if (!File.Exists(ComponentFilePath))
            return new ObservableCollection<Component>();

            var json = File.ReadAllText(ComponentFilePath);
            return JsonSerializer.Deserialize<ObservableCollection<Component>>(json) ?? new ObservableCollection<Component>();
        }

        public static ObservableCollection<PossibleParameter> LoadParameters()
        {
            if (!File.Exists(ParametersFilePath))
            {
                PossibleParameter parameter = new PossibleParameter();
                ObservableCollection<PossibleParameter> parameters = new ObservableCollection<PossibleParameter>();
                parameter.WriteDefaults(ref parameters);
                return parameters;
            }
            
            var json = File.ReadAllText(ParametersFilePath);
            return JsonSerializer.Deserialize<ObservableCollection<PossibleParameter>>(json) ?? new ObservableCollection<PossibleParameter>();
        }
    }
}
