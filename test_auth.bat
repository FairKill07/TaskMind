@echo off
setlocal enabledelayedexpansion

echo === TaskMind Auth API Testing ===
set BASE_URL=http://localhost:5062/api/v1/auth
set TEST_EMAIL=test_%random%@example.com
set TEST_PASSWORD=Test123!

echo Base URL: %BASE_URL%
echo Test Email: %TEST_EMAIL%
echo.

REM 1. РЕГИСТРАЦИЯ
echo [1] Testing Registration...
curl -s -X POST "%BASE_URL%/register" ^
  -H "Content-Type: application/json" ^
  -d "{\"fullName\":\"Test User\",\"email\":\"%TEST_EMAIL%\",\"password\":\"%TEST_PASSWORD%\",\"passwordConfirmation\":\"%TEST_PASSWORD%\",\"termsAccepted\":true}" > register_response.json

type register_response.json
echo.
echo Registration completed. Check response above.
echo.

REM 2. ЛОГИН БЕЗ ВЕРИФИКАЦИИ
echo [2] Testing Login WITHOUT Email Verification (should fail)...
curl -s -X POST "%BASE_URL%/login" ^
  -H "Content-Type: application/json" ^
  -d "{\"email\":\"%TEST_EMAIL%\",\"password\":\"%TEST_PASSWORD%\",\"rememberMe\":false}" > login_before_verify.json

type login_before_verify.json
echo.
echo Login before verification completed.
echo.

REM 3. ПОВТОРНАЯ ОТПРАВКА ВЕРИФИКАЦИИ
echo [3] Testing Resend Verification Email...
curl -s -X POST "%BASE_URL%/resend-verification" ^
  -H "Content-Type: application/json" ^
  -d "{\"email\":\"%TEST_EMAIL%\"}" > resend_response.json

type resend_response.json
echo.
echo Resend verification completed.
echo.

REM 4. ВЕРИФИКАЦИЯ EMAIL
echo [4] Email Verification
echo Please check Mailtrap inbox: https://mailtrap.io/inboxes
echo Copy the verification token from the email.
echo.
set /p VERIFY_TOKEN="Enter verification token: "

if not "%VERIFY_TOKEN%"=="" (
    echo Testing POST verification...
    curl -s -X POST "%BASE_URL%/verify-email" ^
      -H "Content-Type: application/json" ^
      -d "{\"token\":\"%VERIFY_TOKEN%\"}" > verify_response.json
    
    type verify_response.json
    echo.
    echo Email verification completed.
    echo.
)

REM 5. ЛОГИН ПОСЛЕ ВЕРИФИКАЦИИ
echo [5] Testing Login AFTER Email Verification...
curl -s -X POST "%BASE_URL%/login" ^
  -H "Content-Type: application/json" ^
  -d "{\"email\":\"%TEST_EMAIL%\",\"password\":\"%TEST_PASSWORD%\",\"rememberMe\":false}" > login_response.json

type login_response.json
echo.
echo Login after verification completed.
echo.

REM 6. ЛОГИН С НЕВЕРНЫМ ПАРОЛЕМ
echo [6] Testing Login with Wrong Password (should fail)...
curl -s -X POST "%BASE_URL%/login" ^
  -H "Content-Type: application/json" ^
  -d "{\"email\":\"%TEST_EMAIL%\",\"password\":\"WrongPassword123!\",\"rememberMe\":false}" > wrong_login.json

type wrong_login.json
echo.
echo Wrong password test completed.
echo.

REM 7. ЗАБЫЛИ ПАРОЛЬ
echo [7] Testing Forgot Password...
curl -s -X POST "%BASE_URL%/forgot-password" ^
  -H "Content-Type: application/json" ^
  -d "{\"email\":\"%TEST_EMAIL%\"}" > forgot_response.json

type forgot_response.json
echo.
echo Forgot password completed.
echo.

echo.
echo === Testing Complete ===
echo Check the JSON response files for detailed results.
echo.
echo Response files created:
echo - register_response.json
echo - login_before_verify.json
echo - resend_response.json
echo - verify_response.json
echo - login_response.json
echo - wrong_login.json
echo - forgot_response.json
echo.

pause
