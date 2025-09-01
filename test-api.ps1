# PowerShell script to test the Bulletin Board API

Write-Host "Testing Bulletin Board API..." -ForegroundColor Green

# Test if API is running
try {
    $response = Invoke-RestMethod -Uri "https://localhost:7001/api/ads" -Method GET -SkipCertificateCheck
    Write-Host "✅ API is running successfully!" -ForegroundColor Green
    Write-Host "Found $($response.Count) ads in the system" -ForegroundColor Cyan
    
    # Display first few ads
    if ($response.Count -gt 0) {
        Write-Host "`nFirst few ads:" -ForegroundColor Yellow
        $response | Select-Object -First 3 | ForEach-Object {
            Write-Host "- ID: $($_.id), Title: $($_.title), Price: $($_.price)" -ForegroundColor White
        }
    }
    
    # Test categories endpoint
    $categories = Invoke-RestMethod -Uri "https://localhost:7001/api/ads/categories" -Method GET -SkipCertificateCheck
    Write-Host "`nAvailable categories: $($categories -join ', ')" -ForegroundColor Cyan
    
    # Test search endpoint
    $searchResults = Invoke-RestMethod -Uri "https://localhost:7001/api/ads/search?searchTerm=iPhone" -Method GET -SkipCertificateCheck
    Write-Host "Search results for 'iPhone': $($searchResults.Count) found" -ForegroundColor Cyan
    
}
catch {
    Write-Host "❌ API test failed: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "Make sure the backend API is running with 'dotnet run' in the Backend/BulletinBoardAPI directory" -ForegroundColor Yellow
}

Write-Host "`n" -ForegroundColor White
Write-Host "To start the applications:" -ForegroundColor Yellow
Write-Host "1. Backend: cd Backend/BulletinBoardAPI && dotnet run" -ForegroundColor White
Write-Host "2. Frontend: cd Frontend/bulletin-board-app && npm start" -ForegroundColor White
Write-Host "3. Open browser: http://localhost:4200" -ForegroundColor White
