$ErrorActionPreference = "Continue"

$baseUrl = "http://localhost:5062/api/v1"

Write-Host "=== Testing Calendar Events Endpoints ===" -ForegroundColor Cyan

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

# 2. Create Event (all-day)
Write-Host "`n2. Create All-Day Event..." -ForegroundColor Yellow
$createAllDayEventBody = @{
    title = "Team Meeting"
    date = "2026-10-20"
    isAllDay = $true
    color = "#3B82F6"
} | ConvertTo-Json

try {
    $event1 = Invoke-RestMethod -Uri "$baseUrl/events" -Method POST -Headers $headers -Body $createAllDayEventBody
    Write-Host "All-day event created: $($event1.title)" -ForegroundColor Green
    Write-Host "Event ID: $($event1.id)" -ForegroundColor Gray
    $eventId1 = $event1.id
} catch {
    Write-Host "Failed to create all-day event: $_" -ForegroundColor Red
}

# 3. Create Event (with time)
Write-Host "`n3. Create Timed Event..." -ForegroundColor Yellow
$createTimedEventBody = @{
    title = "Client Call"
    date = "2026-10-21"
    isAllDay = $false
    startTime = "14:00:00"
    endTime = "15:30:00"
    color = "#10B981"
} | ConvertTo-Json

try {
    $event2 = Invoke-RestMethod -Uri "$baseUrl/events" -Method POST -Headers $headers -Body $createTimedEventBody
    Write-Host "Timed event created: $($event2.title)" -ForegroundColor Green
    Write-Host "Event ID: $($event2.id)" -ForegroundColor Gray
    Write-Host "Time: $($event2.startTime) - $($event2.endTime)" -ForegroundColor Gray
    $eventId2 = $event2.id
} catch {
    Write-Host "Failed to create timed event: $_" -ForegroundColor Red
}

# 4. Get Events by Date Range
Write-Host "`n4. Get Events (Oct 15-31, 2026)..." -ForegroundColor Yellow
try {
    $events = Invoke-RestMethod -Uri "$baseUrl/events?startDate=2026-10-15&endDate=2026-10-31" -Method GET -Headers $headers
    Write-Host "Found $($events.Count) event(s):" -ForegroundColor Green
    foreach ($event in $events) {
        Write-Host "  - $($event.title) on $($event.date)" -ForegroundColor Gray
    }
} catch {
    Write-Host "Failed to get events: $_" -ForegroundColor Red
}

# 5. Update Event
Write-Host "`n5. Update Event..." -ForegroundColor Yellow
$updateEventBody = @{
    title = "Team Meeting - Updated"
    date = "2026-10-22"
    isAllDay = $true
    color = "#EF4444"
} | ConvertTo-Json

try {
    $updatedEvent = Invoke-RestMethod -Uri "$baseUrl/events/$eventId1" -Method PATCH -Headers $headers -Body $updateEventBody
    Write-Host "Event updated: $($updatedEvent.title)" -ForegroundColor Green
    Write-Host "New date: $($updatedEvent.date)" -ForegroundColor Gray
    Write-Host "New color: $($updatedEvent.color)" -ForegroundColor Gray
} catch {
    Write-Host "Failed to update event: $_" -ForegroundColor Red
}

# 6. Get Events Again
Write-Host "`n6. Get Events Again..." -ForegroundColor Yellow
try {
    $eventsAfterUpdate = Invoke-RestMethod -Uri "$baseUrl/events?startDate=2026-10-15&endDate=2026-10-31" -Method GET -Headers $headers
    Write-Host "Total events: $($eventsAfterUpdate.Count)" -ForegroundColor Green
    foreach ($event in $eventsAfterUpdate) {
        Write-Host "  - $($event.title) on $($event.date) [Color: $($event.color)]" -ForegroundColor Gray
    }
} catch {
    Write-Host "Failed to get events: $_" -ForegroundColor Red
}

# 7. Delete Event
Write-Host "`n7. Delete Event..." -ForegroundColor Yellow
try {
    Invoke-RestMethod -Uri "$baseUrl/events/$eventId2" -Method DELETE -Headers $headers
    Write-Host "Event deleted successfully" -ForegroundColor Green
} catch {
    Write-Host "Failed to delete event: $_" -ForegroundColor Red
}

# 8. Verify Deletion
Write-Host "`n8. Verify Event Deletion..." -ForegroundColor Yellow
try {
    $finalEvents = Invoke-RestMethod -Uri "$baseUrl/events?startDate=2026-10-15&endDate=2026-10-31" -Method GET -Headers $headers
    Write-Host "Remaining events: $($finalEvents.Count)" -ForegroundColor Green
    foreach ($event in $finalEvents) {
        Write-Host "  - $($event.title)" -ForegroundColor Gray
    }
} catch {
    Write-Host "Failed to get events: $_" -ForegroundColor Red
}

Write-Host "`n=== Testing Complete ===" -ForegroundColor Cyan
