using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlphaProjectManagerMobileApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        
        Routing.RegisterRoute("main", typeof(Views.Pages.HomePage));
        Routing.RegisterRoute("projects", typeof(Views.Pages.ProjectsPage));
        Routing.RegisterRoute("applications", typeof(Views.Pages.ApplicationsPage));
        Routing.RegisterRoute("cases", typeof(Views.Pages.CasesPage));
        Routing.RegisterRoute("students", typeof(Views.Pages.StudentsPage));
        Routing.RegisterRoute("search", typeof(Views.Pages.SearchPage));
        Routing.RegisterRoute("settings", typeof(Views.Pages.SettingsPage));
        
        
        // Детальные страницы
        Routing.RegisterRoute("projects/details", typeof(Views.Pages.Projects.ProjectDetailsPage));
        Routing.RegisterRoute("editMeeting", typeof(Views.Pages.Projects.EditMeetingPage));
        Routing.RegisterRoute("editCheckpoint", typeof(Views.Pages.Projects.EditCheckpointPage));
        // Routing.RegisterRoute("applications/details", typeof(Views.ApplicationDetailsPage));
    }
}