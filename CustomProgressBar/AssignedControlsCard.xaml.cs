using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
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

namespace CustomProgressBar
{

    // A simple converter to transform a percentage (double) into a GridLength for the progress bar.
    public class PercentageToGridLengthConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double percentage)
            {
                // Converts the percentage (e.g., 22.0) into a star-sized GridLength.
                // We use GridUnitType.Star so the column width is proportional to the percentage value.
                return new GridLength(percentage, GridUnitType.Star);
            }
            return new GridLength(0, GridUnitType.Star);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Interaction logic for AssignedControlsCard.xaml
    /// </summary>
    public partial class AssignedControlsCard : UserControl
    {

        // ------------------------------------------------------------------
        // DEPENDENCY PROPERTIES
        // ------------------------------------------------------------------

        public static readonly DependencyProperty TotalControlsProperty =
            DependencyProperty.Register("TotalControls", typeof(int), typeof(AssignedControlsCard), new PropertyMetadata(100, OnControlsChanged));

        public static readonly DependencyProperty AssignedControlsProperty =
            DependencyProperty.Register("AssignedControls", typeof(int), typeof(AssignedControlsCard), new PropertyMetadata(0, OnControlsChanged));

        // ------------------------------------------------------------------
        // READ-ONLY DEPENDENCY PROPERTIES (Calculated values)
        // ------------------------------------------------------------------

        private static readonly DependencyPropertyKey ProgressPercentageKey =
            DependencyProperty.RegisterReadOnly("ProgressPercentage", typeof(int), typeof(AssignedControlsCard), new PropertyMetadata(0));

        public static readonly DependencyProperty ProgressPercentageProperty = ProgressPercentageKey.DependencyProperty;

        private static readonly DependencyPropertyKey AssignedPercentageKey =
            DependencyProperty.RegisterReadOnly("AssignedPercentage", typeof(double), typeof(AssignedControlsCard), new PropertyMetadata(0.0));

        public static readonly DependencyProperty AssignedPercentageProperty = AssignedPercentageKey.DependencyProperty;

        private static readonly DependencyPropertyKey UnassignedControlsKey =
            DependencyProperty.RegisterReadOnly("UnassignedControls", typeof(int), typeof(AssignedControlsCard), new PropertyMetadata(0));

        public static readonly DependencyProperty UnassignedControlsProperty = UnassignedControlsKey.DependencyProperty;

        // NEW: Read-only property for the calculated remaining percentage
        private static readonly DependencyPropertyKey UnassignedPercentageKey =
            DependencyProperty.RegisterReadOnly("UnassignedPercentage", typeof(double), typeof(AssignedControlsCard), new PropertyMetadata(100.0));

        public static readonly DependencyProperty UnassignedPercentageProperty = UnassignedPercentageKey.DependencyProperty;

        // ------------------------------------------------------------------
        // PUBLIC ACCESSORS
        // ------------------------------------------------------------------

        public int TotalControls
        {
            get => (int)GetValue(TotalControlsProperty);
            set => SetValue(TotalControlsProperty, value);
        }

        public int AssignedControls
        {
            get => (int)GetValue(AssignedControlsProperty);
            set => SetValue(AssignedControlsProperty, value);
        }

        public int ProgressPercentage => (int)GetValue(ProgressPercentageProperty);

        public double AssignedPercentage => (double)GetValue(AssignedPercentageProperty);

        public int UnassignedControls => (int)GetValue(UnassignedControlsProperty);

        public double UnassignedPercentage => (double)GetValue(UnassignedPercentageProperty);


        public AssignedControlsCard()
        {
            InitializeComponent();
        }

        // ------------------------------------------------------------------
        // LOGIC HANDLERS
        // ------------------------------------------------------------------

        private static void OnControlsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is AssignedControlsCard control)
            {
                control.UpdateCalculatedProperties();
            }
        }
        private void UpdateCalculatedProperties()
        {
            int total = TotalControls;
            int assigned = AssignedControls;

            if (total > 0)
            {
                // Calculate percentage
                double rawPercentage = (double)assigned / total * 100.0;

                // Set read-only properties
                SetValue(ProgressPercentageKey, (int)Math.Round(rawPercentage));
                SetValue(AssignedPercentageKey, rawPercentage);

                // Calculate the remaining percentage for the second grid column
                SetValue(UnassignedPercentageKey, Math.Max(0.0, 100.0 - rawPercentage));

                // Calculate unassigned count
                SetValue(UnassignedControlsKey, Math.Max(0, total - assigned));
            }
            else
            {
                // Handle total being zero
                SetValue(ProgressPercentageKey, 0);
                SetValue(AssignedPercentageKey, 0.0);
                SetValue(UnassignedPercentageKey, 100.0);
                SetValue(UnassignedControlsKey, 0);
            }
        }
    }
}
