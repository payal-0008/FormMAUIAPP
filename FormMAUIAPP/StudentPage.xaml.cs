using System;
using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;

namespace FormMAUIAPP;

public partial class StudentPage : ContentPage
{
    private ObservableCollection<StudyEntry> _studyEntries;

    public StudentPage()
    {
        InitializeComponent();
        _studyEntries = new ObservableCollection<StudyEntry>();
        ProgressCollectionView.ItemsSource = _studyEntries;
    }

    private void OnLogClicked(object sender, EventArgs e)
    {
        var subject = SubjectEntry.Text; 
        var timeStudied = TimeEntry.Text;

        if (!string.IsNullOrWhiteSpace(subject) && !string.IsNullOrWhiteSpace(timeStudied))
        {
            _studyEntries.Add(new StudyEntry { Subject = subject, TimeStudied = timeStudied });
            SubjectEntry.Text = string.Empty;
            TimeEntry.Text = string.Empty;
        }
        else
        {
            DisplayAlert("Error", "Please fill in both fields.", "OK");
        }
    }

    public class StudyEntry
    {
        public string? Subject { get; set; }
        public string? TimeStudied { get; set; }
    }
}