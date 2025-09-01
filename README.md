# Bulletin Board App

A full-stack Single Page Application (SPA) for managing classified ads with complete CRUD operations. Built with ASP.NET Core Web API backend and Angular frontend.

## 🚀 Features

- **Full CRUD Operations**: Create, Read, Update, Delete ads
- **Advanced Search**: Search by title, description, location, and filter by category
- **Responsive Design**: Modern UI with Bootstrap 5 and custom styling
- **Real-time Data**: JSON file-based storage with instant updates
- **Clean Architecture**: Layered backend with separation of concerns
- **Type-Safe Frontend**: Angular with TypeScript for robust development

## 🛠 Technology Stack

### Backend
- **ASP.NET Core 6.0** - Web API framework
- **C#** - Programming language
- **JSON File Storage** - Local data persistence
- **Swagger/OpenAPI** - API documentation
- **CORS** - Cross-origin resource sharing

### Frontend
- **Angular 16** - SPA framework
- **TypeScript** - Type-safe JavaScript
- **Bootstrap 5** - UI framework
- **RxJS** - Reactive programming
- **Angular Reactive Forms** - Form handling

## 📁 Project Structure

```
BulletinBoardApp/
├── Backend/
│   └── BulletinBoardAPI/
│       ├── Controllers/         # API controllers
│       ├── Services/           # Business logic layer
│       ├── Repositories/       # Data access layer
│       ├── Models/            # Data models
│       ├── Data/              # JSON data storage
│       └── Program.cs         # Application entry point
├── Frontend/
│   └── bulletin-board-app/
│       ├── src/
│       │   ├── app/
│       │   │   ├── components/    # Angular components
│       │   │   ├── services/      # HTTP services
│       │   │   ├── models/        # TypeScript interfaces
│       │   │   └── app.module.ts  # App module
│       │   ├── assets/           # Static assets
│       │   └── styles.css        # Global styles
│       ├── angular.json          # Angular configuration
│       └── package.json          # Dependencies
└── README.md                     # This file
```

## 🔧 Prerequisites

Before running the application, ensure you have the following installed:

- **.NET 6.0 SDK** or later
- **Node.js** (v18.15.0 or later)
- **npm** (comes with Node.js)
- **Git** (for cloning the repository)

## 📦 Installation & Setup

### 1. Clone the Repository

```bash
git clone <your-repository-url>
cd BulletinBoardApp
```

### 2. Backend Setup

Navigate to the backend directory and restore dependencies:

```bash
cd Backend/BulletinBoardAPI
dotnet restore
```

### 3. Frontend Setup

Navigate to the frontend directory and install dependencies:

```bash
cd ../../Frontend/bulletin-board-app
npm install
```

## 🚀 Running the Application

### Start the Backend API

1. Navigate to the backend directory:
```bash
cd Backend/BulletinBoardAPI
```

2. Run the API:
```bash
dotnet run
```

The API will be available at:
- **HTTPS**: `https://localhost:7001`
- **HTTP**: `http://localhost:5001`
- **Swagger UI**: `https://localhost:7001/swagger`

### Start the Frontend Application

1. Open a new terminal and navigate to the frontend directory:
```bash
cd Frontend/bulletin-board-app
```

2. Start the Angular development server:
```bash
npm start
```

The application will be available at:
- **Frontend**: `http://localhost:4200`

## 🌐 API Endpoints

### Ads Controller (`/api/ads`)

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/ads` | Get all active ads |
| GET | `/api/ads/{id}` | Get ad by ID |
| POST | `/api/ads` | Create new ad |
| PUT | `/api/ads/{id}` | Update existing ad |
| DELETE | `/api/ads/{id}` | Delete ad (soft delete) |
| GET | `/api/ads/search` | Search ads with filters |
| GET | `/api/ads/categories` | Get all categories |

### Sample API Request

**Create New Ad (POST /api/ads)**
```json
{
  "title": "iPhone 14 Pro for Sale",
  "description": "Excellent condition iPhone 14 Pro, barely used.",
  "category": "Electronics",
  "price": 899.00,
  "contactEmail": "seller@email.com",
  "contactPhone": "555-0123",
  "location": "New York, NY"
}
```

## 🎨 UI Features

### Main Pages

1. **Ad List Page** (`/ads`)
   - Display all ads in responsive card layout
   - Search and filter functionality
   - Quick actions (View, Edit, Delete)

2. **Ad Detail Page** (`/ads/:id`)
   - Full ad information display
   - Contact information with copy-to-clipboard
   - Edit and delete actions

3. **Ad Form Page** (`/ads/new` or `/ads/:id/edit`)
   - Create new ads or edit existing ones
   - Form validation and error handling
   - Rich form controls with Bootstrap styling

### Key Components

- **Search Component**: Advanced search with category filtering
- **Ad List Component**: Responsive grid with pagination
- **Ad Form Component**: Reactive forms with validation
- **Ad Detail Component**: Detailed view with contact options

## 📊 Sample Data

The application comes with sample data including various categories:
- Automotive
- Real Estate
- Electronics
- Services
- Music
- Furniture

Sample ads are automatically loaded from `Backend/BulletinBoardAPI/Data/ads.json`.

## 🔒 Configuration

### Backend Configuration

The API uses the following default settings:
- **Data File Path**: `Data/ads.json`
- **CORS Policy**: Allows requests from `http://localhost:4200`
- **HTTPS Port**: 7001
- **HTTP Port**: 5001

### Frontend Configuration

The Angular app is configured to:
- **API Base URL**: `https://localhost:7001/api/ads`
- **Development Port**: 4200
- **Build Output**: `dist/bulletin-board-app`

## 🧪 Testing the Application

### Backend Testing

1. Use Swagger UI at `https://localhost:7001/swagger` to test API endpoints
2. Test with tools like Postman or curl
3. Check the JSON file updates in `Backend/BulletinBoardAPI/Data/ads.json`

### Frontend Testing

1. Navigate through all pages to ensure routing works
2. Test CRUD operations:
   - Create a new ad
   - View ad details
   - Edit an existing ad
   - Delete an ad
3. Test search and filtering functionality
4. Verify responsive design on different screen sizes

## 🚨 Troubleshooting

### Common Issues

1. **CORS Error**: Ensure the backend is running on the correct port (7001) and CORS is configured properly.

2. **Port Conflicts**: If ports 4200 or 7001 are in use, you can change them:
   - Backend: Modify `Properties/launchSettings.json`
   - Frontend: Use `ng serve --port 4201`

3. **Node.js Version**: Ensure you're using Node.js v18.15.0 or later for Angular 16 compatibility.

4. **SSL Certificate Issues**: If you encounter HTTPS issues, you can run the backend with HTTP only by modifying the launch profile.

### Debugging

- **Backend Logs**: Check console output for API errors
- **Frontend Logs**: Use browser developer tools console
- **Network Tab**: Monitor HTTP requests and responses

## 🔄 Development Workflow

### Adding New Features

1. **Backend Changes**:
   - Add new endpoints in Controllers
   - Implement business logic in Services
   - Update data access in Repositories
   - Add/modify Models as needed

2. **Frontend Changes**:
   - Create new components with Angular CLI: `ng generate component feature-name`
   - Add new services: `ng generate service service-name`
   - Update routing in `app-routing.module.ts`
   - Add new models/interfaces in the models folder

### Code Style

- **Backend**: Follow C# naming conventions and SOLID principles
- **Frontend**: Use Angular style guide and TypeScript best practices
- **Formatting**: Use consistent indentation and naming

## 📝 Future Enhancements

Potential improvements for the application:

- **Authentication & Authorization**: User accounts and role-based access
- **Image Upload**: Support for ad images
- **Database Integration**: Replace JSON storage with SQL Server/PostgreSQL
- **Email Notifications**: Automated email alerts for new ads
- **Advanced Filtering**: Price ranges, date filters, location-based search
- **Pagination**: Handle large datasets efficiently
- **Unit Testing**: Comprehensive test coverage
- **Deployment**: Docker containerization and cloud deployment

## 📄 License

This project is created for educational purposes. Feel free to use and modify as needed.

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## 📞 Support

For issues or questions:
1. Check the troubleshooting section
2. Review the API documentation in Swagger
3. Check browser console for frontend errors
4. Verify all prerequisites are installed correctly

---

**Happy Coding!** 🎉
