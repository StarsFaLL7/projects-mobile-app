using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AlphaProjectManagerMobileApp.ViewModels.Students;

public partial class StudentsViewModel : ObservableObject
{
    private const int PageSize = 10;
    private List<StudentItem> _allStudents = new();

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _isLoadingMore;

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private ObservableCollection<StudentItem> _students = new();

    [ObservableProperty]
    private int _currentPage = 1;

    [ObservableProperty]
    private int _totalPages = 1;

    [ObservableProperty]
    private bool _canGoPrevious;

    [ObservableProperty]
    private bool _canGoNext;

    [ObservableProperty]
    private string _emptyMessage = "Студентов не найдено";

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        if (IsLoading) return;

        IsLoading = true;

        try
        {
            await Task.Delay(300);

            // Загрузка всех студентов (в реальном приложении - из API)
            _allStudents = GenerateMockStudents();
            
            CurrentPage = 1;
            UpdatePagination();
            LoadCurrentPage();
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        await Task.Delay(300); // Debounce
        
        CurrentPage = 1;
        UpdatePagination();
        LoadCurrentPage();
    }

    [RelayCommand]
    private void PreviousPage()
    {
        if (CurrentPage > 1)
        {
            CurrentPage--;
            UpdatePagination();
            LoadCurrentPage();
        }
    }

    [RelayCommand]
    private void NextPage()
    {
        if (CurrentPage < TotalPages)
        {
            CurrentPage++;
            UpdatePagination();
            LoadCurrentPage();
        }
    }

    [RelayCommand]
    private async Task LoadMoreAsync()
    {
        if (IsLoadingMore || CurrentPage >= TotalPages) return;

        IsLoadingMore = true;

        try
        {
            await Task.Delay(500);
            
            CurrentPage++;
            var filteredStudents = GetFilteredStudents();
            var pageStudents = filteredStudents
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize);

            foreach (var student in pageStudents)
            {
                Students.Add(student);
            }

            UpdatePagination();
        }
        finally
        {
            IsLoadingMore = false;
        }
    }

    [RelayCommand]
    private async Task EditStudentAsync(StudentItem student)
    {
        if (student == null) return;

        await Shell.Current.GoToAsync($"students/edit", new Dictionary<string, object>
        {
            { "Student", student }
        });
    }

    private void LoadCurrentPage()
    {
        var filteredStudents = GetFilteredStudents();
        var pageStudents = filteredStudents
            .Skip((CurrentPage - 1) * PageSize)
            .Take(PageSize)
            .ToList();

        Students = new ObservableCollection<StudentItem>(pageStudents);
        
        EmptyMessage = string.IsNullOrWhiteSpace(SearchQuery) 
            ? "Студентов не найдено" 
            : $"По запросу \"{SearchQuery}\" ничего не найдено";
    }

    private List<StudentItem> GetFilteredStudents()
    {
        if (string.IsNullOrWhiteSpace(SearchQuery))
            return _allStudents;

        var query = SearchQuery.ToLower();
        return _allStudents
            .Where(s => s.FullName.ToLower().Contains((string)query) ||
                        s.Group.ToLower().Contains((string)query))
            .ToList();
    }

    private void UpdatePagination()
    {
        var filteredStudents = GetFilteredStudents();
        TotalPages = Math.Max(1, (int)Math.Ceiling((double)filteredStudents.Count / PageSize));
        
        if (CurrentPage > TotalPages)
            CurrentPage = TotalPages;

        CanGoPrevious = CurrentPage > 1;
        CanGoNext = CurrentPage < TotalPages;
    }

    private List<StudentItem> GenerateMockStudents()
    {
        var students = new List<StudentItem>();
        var groups = new[] { "ИС-21", "ИС-22", "ПИ-21", "ПИ-22", "КН-21" };
        var firstNames = new[] { "Александр", "Дмитрий", "Максим", "Артём", "Иван", "Михаил", "Даниил", "Кирилл", "Андрей", "Егор" };
        var lastNames = new[] { "Иванов", "Петров", "Сидоров", "Козлов", "Новиков", "Морозов", "Волков", "Соколов", "Лебедев", "Смирнов" };
        var patronymics = new[] { "Александрович", "Дмитриевич", "Максимович", "Артёмович", "Иванович", "Михайлович" };

        var random = new Random(42);

        for (var i = 1; i <= 57; i++)
        {
            var firstName = firstNames[random.Next(firstNames.Length)];
            var lastName = lastNames[random.Next(lastNames.Length)];
            var patronymic = patronymics[random.Next(patronymics.Length)];
            var group = groups[random.Next(groups.Length)];

            students.Add(new StudentItem
            {
                Id = i,
                FirstName = firstName,
                LastName = lastName,
                Patronymic = patronymic,
                Group = group
            });
        }

        return students;
    }
}