$ErrorActionPreference = "Continue"

$baseUrl = "http://localhost:5062/api/v1"

Write-Host "=== Testing Dashboard Summary Endpoint ===" -ForegroundColor Cyan

# 1. Login
Write-Host "`n1. Login..." -ForegroundColor Yellow
$loginBody = @{
    email = "string@gmail.com"
    password = "string"
} | ConvertTo-Json

try {
    $loginResponse = Invoke-RestMethod -Uri "$baseUrl/auth/login" -Method POST -Body $loginBody -ContentType "application/json"
    Write-Host "Login successful" -ForegroundColor Green
    $token = $loginResponse.accessToken
    $headers = @{
        "Authorization" = "Bearer $token"
        "Content-Type" = "application/json"
    }
} catch {
    Write-Host "Login failed: $_" -ForegroundColor Red
    exit 1
}

# 2. Get Dashboard Summary
Write-Host "`n2. Get Dashboard Summary..." -ForegroundColor Yellow
try {
    $dashboard = Invoke-RestMethod -Uri "$baseUrl/dashboard/summary" -Method GET -Headers $headers
    
    Write-Host "`n=== Tasks Summary ===" -ForegroundColor Cyan
    Write-Host "Total Tasks: $($dashboard.tasks.totalTasks)" -ForegroundColor White
    Write-Host "Completed: $($dashboard.tasks.completedTasks)" -ForegroundColor Green
    Write-Host "In Progress: $($dashboard.tasks.inProgressTasks)" -ForegroundColor Yellow
    Write-Host "Todo: $($dashboard.tasks.todoTasks)" -ForegroundColor Blue
    Write-Host "Overdue: $($dashboard.tasks.overdueTasks)" -ForegroundColor Red
    Write-Host "Completion Rate: $($dashboard.tasks.completionRate)%" -ForegroundColor Cyan
    
    Write-Host "`n=== Upcoming Events (Next 7 Days) ===" -ForegroundColor Cyan
    if ($dashboard.upcomingEvents.Count -eq 0) {
        Write-Host "No upcoming events" -ForegroundColor Gray
    } else {
        foreach ($event in $dashboard.upcomingEvents) {
            $timeInfo = if ($event.isAllDay) { "All Day" } else { "$($event.startTime) - $($event.endTime)" }
            Write-Host "  - $($event.title) on $($event.date) [$timeInfo]" -ForegroundColor White
        }
    }
    
    Write-Host "`n=== Today's Tasks ===" -ForegroundColor Cyan
    if ($dashboard.todayTasks.Count -eq 0) {
        Write-Host "No tasks for today" -ForegroundColor Gray
    } else {
        foreach ($task in $dashboard.todayTasks) {
            $categoryInfo = if ($task.categoryName) { "[$($task.categoryName)]" } else { "" }
            Write-Host "  - $($task.title) $categoryInfo - Status: $($task.status), Priority: $($task.priority)" -ForegroundColor White
        }
    }
    
} catch {
    Write-Host "Failed to get dashboard summary: $_" -ForegroundColor Red
}

Write-Host "`n=== Testing Complete ===" -ForegroundColor Cyan
