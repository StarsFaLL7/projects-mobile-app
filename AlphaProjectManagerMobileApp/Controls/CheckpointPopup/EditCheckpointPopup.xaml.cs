using AlphaProjectManagerMobileApp.Controls.CheckpointPopup.Models;

namespace AlphaProjectManagerMobileApp.Controls.CheckpointPopup;

public partial class EditCheckpointPopup : ContentView
{
    public event EventHandler<CheckpointEditResult>? OnCompleted;

    private CheckpointEditModel _model;

    public EditCheckpointPopup(CheckpointEditModel model)
    {
        InitializeComponent();
        _model = model;
        BindingContext = _model;
    }

    private void OnSaveClicked(object sender, EventArgs e)
    {
        OnCompleted?.Invoke(this, new CheckpointEditResult
        {
            IsSaved = true,
            Title = _model.Title,
            Date = _model.Date
        });
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        OnCompleted?.Invoke(this, new CheckpointEditResult { IsSaved = false });
    }
}