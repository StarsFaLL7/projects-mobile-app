using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlphaProjectManagerMobileApp.Controls.TeamProLoginPopup.Models;

namespace AlphaProjectManagerMobileApp.Controls.TeamProLoginPopup;

public partial class TeamProjectLoginPopup : ContentView
{
    public event EventHandler<TeamProjectLoginResult>? OnCompleted;

    private TeamProjectLoginModel _model;
    
    public TeamProjectLoginPopup(TeamProjectLoginModel model)
    {
        InitializeComponent();
        _model = model;
        BindingContext = _model;
    }
    
    private void OnLoginClicked(object sender, EventArgs e)
    {
        OnCompleted?.Invoke(this, new TeamProjectLoginResult
        {
            IsConfirmed = true,
            Login = _model.Login,
            Password = _model.Password
        });
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        OnCompleted?.Invoke(this, new TeamProjectLoginResult
        {
            IsConfirmed = false
        });
    }
}