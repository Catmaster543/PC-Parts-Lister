using Microsoft.Win32;
using Pc_parts_lister.Resources;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Pc_parts_lister
{
    public partial class Edit_window : Window
    {
        public Component Komponenta { get; set; }
        public List<Saveable> boolChecks = new List<Saveable>();
        public List<PossibleParameter> selectedParameters = new List<PossibleParameter>();
        public ObservableCollection<PossibleParameter> possibleParameters = new ObservableCollection<PossibleParameter>();

        public bool isSaving = false;
        public Edit_window(Component komponenta, ObservableCollection<PossibleParameter> impossibleParameters)
        {
            InitializeComponent();
            Komponenta = komponenta;
            DataContext = Komponenta;

            possibleParameters = impossibleParameters;

            BuildPanels(possibleParameters, true);

            MainPicButton.Click += OpenImage_Click;

            if (komponenta.FullImagePath != null && komponenta.FullImagePath != "")
            {
                SelectMainPic_Button.Visibility = Visibility.Collapsed;
                MainPicButton.Height = 250;
            }

            ReloadAllImages();

            if (komponenta.FullImagePath  != null)
            {
                EditMainPic_Button.Visibility = Visibility.Visible;
            }

            /*
            Type_Box.ItemsSource = new[]
            {
                "CPU",
                "GPU",
                "RAM",
                "Mb",
                "Disk",
                "PSU",
                "Case",
                "Jiné"
            };

            StatusBox.ItemsSource = new[]
            {
                "Funkční",
                "Ok",
                "Kritický",
                "Nefunkční",
                "Opravený"
            };
            */

            /*
            if (Komponenta.Type == "CPU")
            {
                SubType_Panel.Visibility = Visibility.Collapsed;
                Grid.SetColumn(Series_Panel, 0);
                Series_Panel.Margin = new Thickness(0);
                SubSeries_Panel.Visibility = Visibility.Visible;
            }
            else if (Komponenta.Type == "Disk")
            {
                Etc_Grid.Visibility = Visibility.Visible;
                Capacity_Panel.Visibility = Visibility.Visible;
                SerText.Visibility = Visibility.Collapsed;
                SerBox.Visibility = Visibility.Collapsed;
                SubSerText.Visibility = Visibility.Collapsed;
                SubSerBox.Visibility = Visibility.Collapsed;
                TypeText2.Text = "Typ disku:";
            }
            else if (Komponenta.Type == "GPU")
            {
                SubSerText.Visibility = Visibility.Collapsed;
                SubSerBox.Visibility = Visibility.Collapsed;
                TypeText2.Text = "Výrobce čipu:";
            }
            else if (komponenta.Type == "RAM")
            {
                Etc_Grid.Visibility = Visibility.Visible;
                Capacity_Panel.Visibility = Visibility.Visible;
                SubSerText.Visibility = Visibility.Collapsed;
                SubSerBox.Visibility = Visibility.Collapsed;
            }
            else if (komponenta.Type == "Mb")
            {
                SerText.Visibility = Visibility.Collapsed;
                SerBox.Visibility = Visibility.Collapsed;
                SubSerText.Visibility = Visibility.Collapsed;
                SubSerBox.Visibility = Visibility.Collapsed;
                TypeText2.Text = "Pro jaké procesory?";
            }
            else if (komponenta.Type == "PSU")
            {
                TypeText2.Visibility = Visibility.Collapsed;
                TypeBox2.Visibility = Visibility.Collapsed;
                SerText.Visibility = Visibility.Collapsed;
                SerBox.Visibility = Visibility.Collapsed;
                SubSerText.Visibility = Visibility.Collapsed;
                SubSerBox.Visibility = Visibility.Collapsed;
                Etc_Grid.Visibility= Visibility.Visible;
                Power_Panel.Visibility = Visibility.Visible;
            }
            else if (komponenta.Type == "Case")
            {
                SerText.Visibility = Visibility.Collapsed;
                SerBox.Visibility = Visibility.Collapsed;
                SubSerText.Visibility = Visibility.Collapsed;
                SubSerBox.Visibility = Visibility.Collapsed;
            }
*/
        }

        public void BuildPanels(ObservableCollection<PossibleParameter> possibleParameters, bool firstRun = false)
        {
            RulesJudge rulesJudge = new RulesJudge();
            if (!firstRun)
            {
                possibleParameters = rulesJudge.EvaluateRules(this.possibleParameters, selectedParameters);
            }
            
            foreach (PossibleParameter parameter in possibleParameters)
            {
                bool found = false;
                foreach (StackPanel panel in Parameters_Panel.Children)
                {
                    if (panel.Tag == parameter)
                    {
                        found = true;
                    }
                }
                if (!found)
                {
                    Parameters_Panel.Children.Add(CreatePanel(parameter));
                }
            }
            
            List<StackPanel> panelsToRemove = new List<StackPanel>();
            foreach (StackPanel panel in Parameters_Panel.Children)
            {
                bool found = false;
                foreach (PossibleParameter possibleParameter in possibleParameters)
                {
                    if (panel.Tag == possibleParameter)
                    {
                        found = true;
                    }
                }
                if (!found)
                {
                    panelsToRemove.Add(panel);
                }
            }

            foreach (StackPanel panel in panelsToRemove)
            {
                Parameters_Panel.Children.Remove(panel);
            }

            if (firstRun)
            {
                foreach (StackPanel panel in Parameters_Panel.Children)
                {
                    PossibleParameter senderParameter = panel.Tag as PossibleParameter;
                    PossibleParameter parameter = new PossibleParameter();
                    parameter.Name = senderParameter.Name;
                    parameter.ID = senderParameter.ID;
                    parameter.type = senderParameter.type;
                    parameter.parameterRules = senderParameter.parameterRules;
                    parameter.list = senderParameter.list;
                    parameter.customWriting = senderParameter.customWriting;
                    parameter.values = senderParameter.values;
                    if (panel.Children[1] is ComboBox)
                    {
                        ComboBox box = (ComboBox)panel.Children[1];
                        if (!senderParameter.customWriting)
                        {
                            if (box.SelectedItem != null)
                            {
                                parameter.Value = box.SelectedItem.ToString();
                                selectedParameters.Add(parameter);
                            }
                        }
                        else
                        {
                            if (box.Text != null && box.Text.Length > 0)
                            {
                                parameter.Value = box.Text;
                                selectedParameters.Add(parameter);
                            }
                        }
                    }
                    else if (panel.Children[1] is TextBox)
                    {
                        TextBox box = (TextBox)panel.Children[1];
                        if (box.Text != null && box.Text.Length > 0)
                        {
                            parameter.Value = box.Text;
                            selectedParameters.Add(parameter);
                        }
                    }
                }
                possibleParameters = rulesJudge.EvaluateRules(this.possibleParameters, selectedParameters);
                BuildPanels(possibleParameters);
            }
        }

        public StackPanel CreatePanel(PossibleParameter parameter)
        {
            StackPanel panel = new StackPanel();
            TextBlock textBlock = new TextBlock();
            panel.Orientation = Orientation.Horizontal;
            panel.Tag = parameter;
            panel.Margin = new Thickness(10, 0, 0, 0);
            textBlock.Text = parameter.Name;
            textBlock.FontWeight = FontWeights.Bold;
            textBlock.FontSize = 20;
            panel.Children.Add(textBlock);
            if (parameter.type == Parameter.Type.String)
            {
                if (parameter.list)
                {
                    ComboBox comboBox = new ComboBox();
                    comboBox.ItemsSource = parameter.values;
                    comboBox.Margin = new Thickness(10, 0, 0, 0);
                    comboBox.BorderThickness = new Thickness(0);
                    comboBox.FontSize = 20;
                    comboBox.Tag = parameter;
                    
                    bool found = false;
                    foreach (Parameter kparameter in Komponenta.parameters)
                    {
                        if (kparameter.ID == parameter.ID)
                        {
                            found = true;
                            if (!parameter.customWriting)
                            {
                                comboBox.SelectedItem = kparameter.Value;
                            }
                            else
                            {
                                comboBox.Text = kparameter.Value;
                            }
                        }
                    }
                    if (parameter.customWriting)
                    {
                        comboBox.IsEditable = true;
                        comboBox.BorderThickness = new Thickness(0, 0, 0, 2);
                        comboBox.MinWidth = 15;
                    }

                    comboBox.SelectionChanged += Panel_Updated;

                    panel.Children.Add(comboBox);
                }
                else
                {
                    TextBox textBox = new TextBox();
                    textBox.BorderThickness = new Thickness(0, 0, 0, 2);
                    textBox.Margin = new Thickness(10, 0, 0, 0);
                    textBox.MinWidth = 15;
                    textBox.FontSize = 20;
                    textBox.Tag = parameter;
                    textBox.TextChanged += Panel_Updated;

                    panel.Children.Add(textBox);
                }

                return panel;
            }
            else if (parameter.type == Parameter.Type.Boolean)
            {
                Button button = new Button();

                panel.Children.Add(button);

                return panel;
            }
            else if (parameter.type == Parameter.Type.Number)
            {
                TextBox box = new TextBox();
                box.BorderThickness = new Thickness(0, 0, 0, 2);
                box.Margin = new Thickness(10, 0, 0, 0);
                box.MinWidth = 15;
                box.FontSize = 20;
                box.Tag = parameter;
                box.SelectionChanged += Check_Int_Validation;

                bool found = false;
                foreach (Parameter kparameter in Komponenta.parameters)
                {
                    if (kparameter.ID == parameter.ID)
                    {
                        found = true;
                        box.Text = kparameter.Value;
                    }
                }

                box.SelectionChanged += Panel_Updated;

                panel.Children.Add(box);

                if (parameter.intSufix != null)
                {
                    TextBlock sufixBox = new TextBlock();
                    sufixBox.Text = parameter.intSufix;
                    sufixBox.FontSize = 20;
                    sufixBox.Margin = new Thickness(5, 0, 0, 0);

                    panel.Children.Add(sufixBox);
                }

                return panel;
            }
            else return null;
        }

        private void Panel_Updated(object sender, EventArgs e)
        {
            FrameworkElement element = sender as FrameworkElement;
            PossibleParameter senderParameter = element.Tag as PossibleParameter;
            PossibleParameter parameter = new PossibleParameter();
            parameter.Name = senderParameter.Name;
            parameter.ID = senderParameter.ID;
            parameter.type = senderParameter.type;
            parameter.parameterRules = senderParameter.parameterRules;
            parameter.list = senderParameter.list;
            parameter.customWriting = senderParameter.customWriting;
            parameter.values = senderParameter.values;
            if (sender is ComboBox)
            {
                ComboBox comboBox = sender as ComboBox;
                if (comboBox.SelectedItem != null && comboBox.SelectedItem.ToString().Length > 0)
                {
                    parameter.Value = comboBox.SelectedItem.ToString();
                }
                else
                {
                    return;
                }
            }
            else if (sender is TextBox)
            {
                TextBox textBox = sender as TextBox;
                parameter.Value = textBox.Text;
            }
            bool found = false;
            PossibleParameter pParaToRemove = new PossibleParameter();
            foreach (PossibleParameter pParameter in selectedParameters)
            {
                if (pParameter.ID == parameter.ID)
                {
                    pParaToRemove = pParameter;
                    found = true;
                }
            }
            if (found)
            {
                selectedParameters.Remove(pParaToRemove);
                selectedParameters.Add(parameter);
            }
            else
            {
                selectedParameters.Add(parameter);
            }
            BuildPanels(possibleParameters);
        }

        private void Check_Int_Validation(Object sender, RoutedEventArgs e)
        {
            bool result;
            Saveable saveable = new Saveable();
            TextBox box = (TextBox)sender;
            Parameter iparameter = (Parameter)box.Tag;

            foreach (Saveable fsaveable in boolChecks)
            {
                if (fsaveable.ID == iparameter.ID)
                {
                    saveable = fsaveable;
                }
            }

            boolChecks.Remove(saveable);

            if (int.TryParse(box.Text, out int i))
            {
                result = true;
                box.Foreground = new SolidColorBrush(Colors.Black);
                box.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFB3ABAB"));
                Save_Button.IsEnabled = true;
            }
            else if (box.Text == null || box.Text == "")
            {
                result = true;
                box.Foreground = new SolidColorBrush(Colors.Black);
                box.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFB3ABAB"));
                Save_Button.IsEnabled = true;
            }
            else
            {
                result = false;
                box.Foreground = new SolidColorBrush(Colors.Red);
                box.BorderBrush = new SolidColorBrush(Colors.Red);
                Save_Button.IsEnabled = false;
            }
            Parameter parameter = (Parameter)box.Tag;
            saveable.ID = parameter.ID;
            saveable.canSave = result;
            boolChecks.Add(saveable);
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            Komponenta.parameters.Clear();
            foreach (StackPanel panel in Parameters_Panel.Children)
            {
                PossibleParameter currentParameter = (PossibleParameter)panel.Tag;
                if (currentParameter.type == Parameter.Type.String)
                {
                    if (currentParameter.list)
                    {
                        ComboBox comboBox = (ComboBox)panel.Children[1];
                        if (comboBox.SelectedItem != null || currentParameter.customWriting && comboBox.Text != null)
                        {
                            //Clearing the placeholder parameter in favor of the new one
                            Komponenta.parameters.Remove(currentParameter);

                            Parameter parameter = new Parameter();
                            parameter.type = currentParameter.type;
                            parameter.ID = currentParameter.ID;
                            parameter.Name = currentParameter.Name;

                            if (!currentParameter.customWriting)
                            {
                                parameter.Value = comboBox.SelectedItem.ToString();
                            }
                            else if (comboBox.Text != null)
                            {
                                parameter.Value = comboBox.Text;
                            }

                            Komponenta.parameters.Add(parameter);
                        }
                        else
                        {
                            Komponenta.parameters.Remove(currentParameter);
                        }
                    }
                    else
                    {
                        TextBox textBox = (TextBox)panel.Children[1];
                        if (textBox.Text != null && textBox.Text.Length > 0)
                        {
                            Parameter parameter = new Parameter();
                            parameter.type = currentParameter.type;
                            parameter.ID = currentParameter.ID;
                            parameter.Name = currentParameter.Name;
                            parameter.Value = textBox.Text;
                            Komponenta.parameters.Add(parameter);
                        }
                    }
                }
                else if (currentParameter.type == Parameter.Type.Number)
                {
                    TextBox textBox = (TextBox)panel.Children[1];
                    if (textBox.Text != null && textBox.Text.Length > 0)
                    {
                        currentParameter.Value = textBox.Text;

                        Komponenta.parameters.Remove(currentParameter);
                        Komponenta.parameters.Add(currentParameter);
                    }
                }
                else
                {
                    Komponenta.parameters.Remove(currentParameter);
                    Komponenta.parameters.Add(currentParameter);
                }
            }
            Komponenta.Description = Description_TextBox.Text;
            isSaving = true;
            Close();
        }

        int currentErrorId = 0;
        /*
                #region Cpu parameters
                private void SubSerBox_SelectionChanged(Object sender, SelectionChangedEventArgs e)
                {
                    ModelText.Visibility = Visibility.Visible;
                    ModelBox.Visibility = Visibility.Visible;
                }
                #endregion

                #region Power section

                bool powerIsValid = true;
                int powerErrorInt = -1;
                private void Power_TextChanged(object sender, RoutedEventArgs e)
                {
                    if (int.TryParse(PowerBox.Text, out int pwCislo))
                    {
                        if (powerErrorInt != -1)
                        {
                            ClearAnError(ref powerErrorInt);
                        }
                        powerIsValid = true;
                        PowerText.Foreground = new SolidColorBrush(Colors.Black);
                        PowerBox.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFB3ABAB"));
                    }
                    else if (PowerBox.Text == null || PowerBox.Text == "")
                    {
                        powerIsValid = true;
                        if (powerErrorInt != -1)
                        {
                            ClearAnError(ref powerErrorInt);
                        }
                        PowerText.Foreground = new SolidColorBrush(Colors.Black);
                        PowerBox.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFB3ABAB"));
                    }
                    else
                    {
                        powerIsValid = false;
                        if (powerErrorInt == -1)
                        {
                            powerErrorInt = WriteAnError($"{PowerBox.Text} není platná hodnota počtu, použijte kladné číslo.", Colors.Red);
                        }
                        else if (powerErrorInt != -1)
                        {
                            AlterAnError(powerErrorInt, $"{PowerBox.Text} není platná hodnota počtu, použijte kladné číslo.");
                        }
                        PowerText.Foreground = new SolidColorBrush(Colors.Red);
                        PowerBox.BorderBrush = new SolidColorBrush(Colors.Red);
                    }
                }
                #endregion

                #region Count region
                bool countIsValid = true;
                int countErrorInt = -1;
                private void Count_TextChanged(object sender, RoutedEventArgs e)
                {
                    if (int.TryParse(CountBox.Text, out int ctCislo))
                    {
                        if (countErrorInt != -1)
                        {
                            ClearAnError(ref countErrorInt);
                        }
                        countIsValid = true;
                        CountText.Foreground = new SolidColorBrush(Colors.Black);
                        CountBox.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFB3ABAB"));
                    }
                    else if (CountBox.Text == null || CountBox.Text == "")
                    {
                        if (countErrorInt != -1)
                        {
                            ClearAnError(ref countErrorInt);
                        }
                        countIsValid = true;
                        CountText.Foreground = new SolidColorBrush(Colors.Black);
                        CountBox.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFB3ABAB"));
                    }
                    else
                    {
                        countIsValid = false;
                        if (countErrorInt == -1)
                        {
                            countErrorInt = WriteAnError($"{CountBox.Text} není platná hodnota počtu, použijte kladné číslo.", Colors.Red);
                        }
                        else if (countErrorInt != -1)
                        {
                            AlterAnError(countErrorInt, $"{CountBox.Text} není platná hodnota počtu, použijte kladné číslo.");
                        }
                        CountText.Foreground = new SolidColorBrush(Colors.Red);
                        CountBox.BorderBrush = new SolidColorBrush(Colors.Red);
                    }
                }
                #endregion

                #region Capacity section

        
                bool capacityIsValid = true;
                int capacityErrorInt = -1;
                private void Capacity_TextChanged(object sender, RoutedEventArgs e)
                {
                    if (int.TryParse(CapacityBox.Text, out int cpCislo))
                    {
                        if (capacityErrorInt != -1)
                        {
                            ClearAnError(ref capacityErrorInt);
                        }
                        capacityIsValid = true;
                        CapacityText.Foreground = new SolidColorBrush(Colors.Black);
                        CapacityBox.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFB3ABAB"));
                    }
                    else if (CapacityBox.Text == null || CapacityBox.Text == "")
                    {
                        capacityIsValid = true;
                        if (capacityErrorInt != -1)
                        {
                            ClearAnError(ref capacityErrorInt);
                        }
                        CapacityText.Foreground = new SolidColorBrush(Colors.Black);
                        CapacityBox.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFB3ABAB"));
                    }
                    else
                    {
                        capacityIsValid = false;
                        if (capacityErrorInt == -1)
                        {
                            capacityErrorInt = WriteAnError($"{CapacityBox.Text} není platná hodnota místa v GB, použijte kladné číslo.", Colors.Red);
                        }
                        else if (capacityErrorInt != -1)
                        {
                            AlterAnError(capacityErrorInt, $"{CapacityBox.Text} není platná hodnota místa v GB, použijte kladné číslo.");
                        }
                        CapacityText.Foreground = new SolidColorBrush(Colors.Red);
                        CapacityBox.BorderBrush = new SolidColorBrush(Colors.Red);
                    }
                }
        
                #endregion
        */
        #region Picture Methods
        private void SelectImage_Click(object sender, RoutedEventArgs e)
        {
            EditMainPic();
        }

        private void EditMainPic_Click(object sender, RoutedEventArgs e)
        {
            EditMainPic();
        }

        void EditMainPic()
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = $"{Strings.Pictures} (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";

            if (Komponenta.FullImagePath != null)
            {
                File.Delete(Komponenta.FullImagePath);
            }
            
            if (dialog.ShowDialog() == true)
            {
                string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

                Directory.CreateDirectory(imagesFolder);

                string fileName = Path.GetFileName(dialog.FileName);

                // Aby se nepřepisovaly soubory se stejným názvem
                string uniqueName = Guid.NewGuid().ToString() + Path.GetExtension(fileName);

                string newPath = Path.Combine(imagesFolder, uniqueName);

                File.Copy(dialog.FileName, newPath, true);

                // Uložíme RELATIVNÍ cestu
                Komponenta.ImagePath = Path.Combine("Images", uniqueName);
            }

            if (File.Exists(Komponenta.FullImagePath))
            {
                SelectMainPic_Button.Visibility = Visibility.Collapsed;
                MainPicButton.Height = 250;
                MainPicButton.Tag = Komponenta.FullImagePath;
                Main_Pic.Source = LoadImage(Komponenta.FullImagePath);
            }
            else
            {
                return;
            }
        }
        
        int WriteAnError(string message, Color color)
        {
            int tempErrorId = currentErrorId;
            TextBlock errorTextBlock = new TextBlock();
            ErrorPanel.Children.Add(errorTextBlock);
            errorTextBlock.Name = $"ErrorText{tempErrorId}";
            errorTextBlock.HorizontalAlignment = HorizontalAlignment.Center;
            errorTextBlock.FontWeight = FontWeights.Bold;
            errorTextBlock.TextWrapping = TextWrapping.Wrap;
            errorTextBlock.Text = message;
            errorTextBlock.Foreground = new SolidColorBrush(color);
            CalculateIndex();
            Save_Button.IsEnabled = false;
            return tempErrorId;
        }

        bool AlterAnError(int errorId, string messageAlt = null)
        {
            TextBlock Error = (TextBlock)ErrorPanel.Children[errorId];
            if (messageAlt != null)
            {
                Error.Text = messageAlt;
                return true;
            }
            return false;
        }

        /*
        bool ClearAnError(ref int errorId)
        {
            if (errorId < powerErrorInt)
            {
                powerErrorInt--;
            }
            if (errorId < countErrorInt)
            {
                countErrorInt--;
            }
            if (errorId < capacityErrorInt)
            {
                capacityErrorInt--;
            }
            ErrorPanel.Children.RemoveAt(errorId);
            errorId = -1;
            CalculateIndex();
            if (ErrorPanel.Children.Count == 0)
            {
                Save_Button.IsEnabled = true;
            }
            return true;
        }
        */

        void CalculateIndex()
        {
            for (int i = 0; i < ErrorPanel.Children.Count + 1; i++)
            {
                if (i == ErrorPanel.Children.Count)
                {
                    currentErrorId = i;
                }
                else if (ErrorPanel.Children[i] == null)
                {
                    currentErrorId = i;
                }
            }
        }

        void AddImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = $"{Strings.Pictures} (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";

            if (dialog.ShowDialog() == true)
            {
                string imagesFolder = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Images");

                Directory.CreateDirectory(imagesFolder);

                string fileName = Path.GetFileName(dialog.FileName);

                // Aby se nepřepisovaly soubory se stejným názvem
                string uniqueName = Guid.NewGuid().ToString() + Path.GetExtension(fileName);

                string newPath = Path.Combine(imagesFolder, uniqueName);

                File.Copy(dialog.FileName, newPath, true);

                // Uložíme RELATIVNÍ cestu
                Komponenta.imagePaths.Add(Path.Combine("Images", uniqueName));
            }
            ReloadAllImages();
        }

        void ReloadAllImages()
        {
            for (int i = 0; i < ImagesPanel.Children.Count; i++)
            {
                var imagesToRemove = ImagesPanel.Children.OfType<Grid>().ToList();
                foreach (Grid grid in imagesToRemove)
                {
                    ImagesPanel.Children.Remove(grid);
                }
            }
            if (Komponenta.imagePaths != null)
            {
                for (int i = 0; i < Komponenta.imagePaths.Count; i++)
                {
                    if (Komponenta.imagePaths[i] != null && File.Exists(Komponenta.imagePaths[i]))
                    {
                        ConstructAnImageFrame(Komponenta.imagePaths[i]);
                    }
                    else if (!File.Exists(Komponenta.imagePaths[i]))
                    {
                        Komponenta.imagePaths.Remove(Komponenta.imagePaths[i]);
                    }
                }
            }
        }

        void ConstructAnImageFrame(string imagePath)
        {
            Grid grid = new Grid();
            Button deleteButton = new Button();
            Button imageButton = new Button();

            ImagesPanel.Children.Insert(ImagesPanel.Children.Count -1, grid);
            grid.Margin = new Thickness(7);
            grid.Width = 60;
            grid.Height = 60;

            if (File.Exists(imagePath))
            {
                ImageBrush imageBrush = new ImageBrush(LoadImage(imagePath));
                imageBrush.Stretch = Stretch.Uniform;
                imageButton.Background = imageBrush;
            }
            else if (!File.Exists(imagePath))
            {
                return;
            }
            imageButton.Width = 60;
            imageButton.Height = 60;
            imageButton.BorderThickness = new Thickness(0);
            imageButton.Tag = imagePath;
            imageButton.Click += OpenImage_Click;
            grid.Children.Add(imageButton);

            deleteButton.Margin = new Thickness(1);
            deleteButton.BorderThickness = new Thickness(0);
            deleteButton.Width = 10;
            deleteButton.Height = 10;
            deleteButton.HorizontalAlignment = HorizontalAlignment.Left;
            deleteButton.VerticalAlignment = VerticalAlignment.Top;
            deleteButton.Background = new ImageBrush(new BitmapImage(new Uri("pack://application:,,,/cancel_button.png")));
            deleteButton.Click += DeleteImage_Click;
            grid.Children.Add(deleteButton);
        }

        private void DeleteImage_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            Grid grid = button.Parent as Grid;
            Button imageButton = (Button)grid.Children[0];
            foreach (string path in Komponenta.imagePaths)
            {
                if (path == imageButton.Tag.ToString())
                {
                    if (File.Exists(path))
                    {
                        File.Delete(path);
                    }
                    Komponenta.imagePaths.Remove(path);
                    break;
                }
            }
            ImagesPanel.Children.Remove(grid);
        }

        private void OpenImage_Click(Object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            
            Photo_View Photo_Page = new Photo_View(button.Tag.ToString(), Komponenta);
            Photo_Page.ShowDialog();
        }

        BitmapImage LoadImage(string path)
        {
            BitmapImage bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.UriSource = new Uri(path, UriKind.Relative);
            bitmap.EndInit();
            bitmap.Freeze();

            return bitmap;
        }
        #endregion

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!isSaving)
            {
                MessageBoxResult result = MessageBox.Show(Strings.WindowClosingWarning, Strings.Warning, MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Cancel)
                {
                    e.Cancel = true;
                    return;
                }
            }
        }

        #region MarkDown Editor
        DispatcherTimer timer = new DispatcherTimer();
        private void DescriptionBox_TextChanged(object sender, RoutedEventArgs e)
        {
            timer.Stop();

            timer.Interval = TimeSpan.FromMilliseconds(300);                         
            timer.Start();

            timer.Tick += RenderDescription;
        }

        private void RenderDescription(object sender, EventArgs E)
        {
            timer.Stop();
            MarkDownRenderer mark = new MarkDownRenderer();
            Preview_FlowDoc.Document = mark.Render(Description_TextBox.Text);
        }
        #endregion

        #region MarkDown Buttons
        private void Bold_ButtonClick(object sender, RoutedEventArgs e)
        {
            string newString;
            if (Description_TextBox.Text != null && Description_TextBox.Text != "" && Description_TextBox.SelectedText != null && Description_TextBox.SelectedText != "")
            {
                if (Description_TextBox.SelectedText[0] == '*' && Description_TextBox.SelectedText[1] == '*')
                {
                    newString = Description_TextBox.SelectedText.Remove(0, 2);
                    newString = newString.Remove(newString.Length - 2, 2);
                    Description_TextBox.SelectedText = newString;
                }
                else
                {
                    Description_TextBox.SelectedText = "**" + Description_TextBox.SelectedText + "**";
                }
            }
        }

        private void Italic_ButtonClick(object sender, RoutedEventArgs e)
        {
            string newString;
            if (Description_TextBox.Text != null && Description_TextBox.Text != "" && Description_TextBox.SelectedText != null && Description_TextBox.SelectedText != "")
            {
                if (Description_TextBox.SelectedText[0] == '*')
                {
                    newString = Description_TextBox.SelectedText.Remove(0, 1);
                    newString = newString.Remove(newString.Length - 1, 1);
                    Description_TextBox.SelectedText = newString;
                }
                else
                {
                    Description_TextBox.SelectedText = "*" + Description_TextBox.SelectedText + "*";
                }
            }
        }

        private void BoldnItalic_ButtonClick(object sender, RoutedEventArgs e)
        {
            string newString;
            if (Description_TextBox.Text != null && Description_TextBox.Text != "" && Description_TextBox.SelectedText != null && Description_TextBox.SelectedText != "")
            {
                if (Description_TextBox.SelectedText[0] == '*' && Description_TextBox.SelectedText[1] == '*' && Description_TextBox.SelectedText[2] == '*')
                {
                    newString = Description_TextBox.SelectedText.Remove(0, 3);
                    newString = newString.Remove(newString.Length - 3, 3);
                    Description_TextBox.SelectedText = newString;
                }
                else
                {
                    Description_TextBox.SelectedText = "***" + Description_TextBox.SelectedText + "***";
                }
            }
        }

        private void Heading_ButtonClick(object sender, RoutedEventArgs e)
        {
            string newString;
            if (Description_TextBox.Text != null && Description_TextBox.Text != "" && Description_TextBox.SelectedText != null && Description_TextBox.SelectedText != "")
            {
                if (Description_TextBox.SelectedText[0] == '#' && Description_TextBox.SelectedText[1] != '#')
                {
                    newString = Description_TextBox.SelectedText.Remove(0, 1);
                    Description_TextBox.SelectedText = newString;
                }
                else
                {
                    Description_TextBox.SelectedText = "#" + Description_TextBox.SelectedText;
                }
            }
        }

        private void Heading2_ButtonClick(object sender, RoutedEventArgs e)
        {
            string newString;
            if (Description_TextBox.Text != null && Description_TextBox.Text != "" && Description_TextBox.SelectedText != null && Description_TextBox.SelectedText != "")
            {
                if (Description_TextBox.SelectedText[0] == '#' && Description_TextBox.SelectedText[1] == '#')
                {
                    newString = Description_TextBox.SelectedText.Remove(0, 2);
                    Description_TextBox.SelectedText = newString;
                }
                else
                {
                    Description_TextBox.SelectedText = "#" + "#" + Description_TextBox.SelectedText;
                }
            }
        }
        #endregion
    }
}
