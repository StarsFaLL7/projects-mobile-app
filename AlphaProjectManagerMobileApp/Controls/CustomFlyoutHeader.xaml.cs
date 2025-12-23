using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlphaProjectManagerMobileApp.Utility;

namespace AlphaProjectManagerMobileApp.Controls;

public partial class CustomFlyoutHeader : ContentView
{
    public string UserFullName { get; set; }
    
    public CustomFlyoutHeader()
    {
        InitializeComponent();
        UserFullName = Preferences.Get(PreferencesKeys.UserFullname, "Пользователь");
    }
}