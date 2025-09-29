# 🏥 Clinic Management System - WPF Version

A modern, professional WPF (Windows Presentation Foundation) application for managing clinic schedules, clinicians, and appointments.

## ✨ Features

- **📋 Schedule Management**: View, add, edit, and delete clinic schedules
- **👨‍⚕️ Clinician Management**: Add clinicians to schedules with specialties
- **📅 Appointment Management**: Add appointments with different types (In-Person, Phone, Video)
- **🔐 User Authentication**: Secure login system with ASP.NET Core Identity
- **🎨 Modern UI**: Clean, responsive WPF interface with professional styling
- **🔍 Search & Filter**: Real-time search functionality across schedules
- **📊 Statistics**: Appointment type statistics and counts

## 🏗️ Architecture

### MVVM Pattern
The application follows the Model-View-ViewModel (MVVM) pattern:
- **Models**: Reuse the existing Clinic entities (Schedule, Clinician, Appointment)
- **Views**: WPF XAML user controls for different screens
- **ViewModels**: Handle business logic and data binding

### Key Components

1. **MainWindow**: Main application window with modern header navigation
2. **ScheduleListView**: Displays all schedules in a professional data grid with search functionality
3. **ScheduleDetailsView**: Detailed view of a schedule with tabs for clinicians and appointments
4. **AddScheduleView**: Clean form for creating new schedules
5. **LoginView**: Professional authentication screen

### Data Access
- Uses the same Entity Framework Core context as the original MVC app
- SQL Server LocalDB for data storage
- ASP.NET Core Identity for user authentication

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK
- SQL Server LocalDB (included with Visual Studio)

### Running the Application

1. **Build the solution**:
   ```bash
   dotnet build
   ```

2. **Run the WPF application**:
   ```bash
   dotnet run --project ClinicWPF
   ```

3. **Default Login Credentials**:
   - **Email**: `admin@clinic.com`
   - **Password**: `Admin123!`

### Database Setup
The application will automatically:
- Create the database if it doesn't exist
- Run Entity Framework migrations
- Create an admin user on first run

## 🎯 How to Use

### Navigation
- **Header Buttons**: Access different sections of the application
- **Schedule List**: View all schedules with search and refresh options
- **Double-click**: On any schedule row to view details
- **Add New**: Create new schedules from the header or list view
- **Details View**: Manage clinicians and appointments for a specific schedule

### Features
- **Search**: Real-time search through schedule names
- **Refresh**: Update the schedule list
- **Add Schedule**: Create new clinic schedules
- **Manage Clinicians**: Add clinicians with specialties
- **Manage Appointments**: Add appointments with different types
- **Statistics**: View appointment type counts

## 🎨 UI Improvements

### Professional Design
- **Modern Color Scheme**: Material Design-inspired colors
- **Consistent Styling**: Professional buttons, forms, and data grids
- **Responsive Layout**: Clean, organized interface
- **Visual Feedback**: Hover effects and selection highlighting
- **Icons**: Emoji icons for better visual appeal

### Enhanced User Experience
- **Better Typography**: Clear, readable fonts
- **Improved Spacing**: Better visual hierarchy
- **Status Messages**: Professional error and success notifications
- **Loading States**: Smooth transitions between views

## 🔧 Technology Stack

- **.NET 8.0**: Latest .NET framework
- **WPF**: Windows Presentation Foundation for UI
- **Entity Framework Core**: Data access and ORM
- **ASP.NET Core Identity**: User authentication
- **Dependency Injection**: Microsoft.Extensions.DependencyInjection
- **MVVM Pattern**: Clean architecture with separation of concerns

## 📁 Project Structure

```
ClinicWPF/
├── ViewModels/          # MVVM ViewModels
│   ├── BaseViewModel.cs
│   ├── MainWindowViewModel.cs
│   ├── ScheduleListViewModel.cs
│   ├── ScheduleDetailsViewModel.cs
│   ├── AddScheduleViewModel.cs
│   └── LoginViewModel.cs
├── Views/               # WPF XAML Views
│   ├── MainWindow.xaml
│   ├── ScheduleListView.xaml
│   ├── ScheduleDetailsView.xaml
│   ├── AddScheduleView.xaml
│   └── LoginView.xaml
├── Converters/          # Value Converters
│   └── VisibilityConverter.cs
├── App.xaml            # Application entry point
├── appsettings.json    # Configuration
└── ClinicWPF.csproj   # Project file
```

## 🆚 Key Differences from MVC Version

1. **Single-page Application**: All functionality in one window with dynamic content switching
2. **Real-time Updates**: Changes are immediately reflected in the UI
3. **Desktop Experience**: Native Windows application with better performance
4. **Data Binding**: Automatic UI updates when data changes
5. **Command Pattern**: All user actions use WPF commands for better separation of concerns
6. **Professional UI**: Modern, clean interface with consistent styling

## 🎯 Benefits of WPF Conversion

1. **Better Performance**: Native Windows application with faster UI updates
2. **Rich UI Controls**: Advanced data grids, tab controls, and form elements
3. **Data Binding**: Automatic synchronization between UI and data
4. **Desktop Integration**: Better integration with Windows features
5. **Offline Capability**: Works without web server requirements
6. **Modern UI**: Clean, professional appearance with consistent styling
7. **Professional Look**: Material Design-inspired interface

## 🔮 Future Enhancements

- Export functionality (PDF, Excel)
- Advanced reporting and analytics
- Calendar view for appointments
- Email notifications
- Multi-language support
- Advanced search and filtering
- Backup and restore functionality
- Dark/Light theme toggle
- User preferences and settings
- Audit logging
- Role-based access control

## 🐛 Troubleshooting

### Login Issues
- Ensure the database is created properly
- Check that the admin user exists: `admin@clinic.com` / `Admin123!`
- Verify SQL Server LocalDB is installed

### Build Issues
- Make sure .NET 8.0 SDK is installed
- Clean and rebuild the solution
- Check all NuGet packages are restored

### Runtime Issues
- Check the application logs for detailed error messages
- Ensure all required dependencies are available 