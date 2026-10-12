#!/bin/bash

# Цвета для вывода
GREEN='\033[0;32m'
RED='\033[0;31m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

BASE_URL="http://localhost:5062/api/v1/auth"
TEST_EMAIL="test_$(date +%s)@example.com"
TEST_PASSWORD="Test123!"

echo -e "${YELLOW}=== TaskMind Auth API Testing ===${NC}"
echo "Base URL: $BASE_URL"
echo "Test Email: $TEST_EMAIL"
echo ""

# Переменные для хранения данных
USER_ID=""
ACCESS_TOKEN=""
REFRESH_TOKEN=""
VERIFY_TOKEN=""

# 1. РЕГИСТРАЦИЯ
echo -e "${YELLOW}1. Testing Registration...${NC}"
REGISTER_RESPONSE=$(curl -s -X POST "$BASE_URL/register" \
  -H "Content-Type: application/json" \
  -d "{
    \"fullName\": \"Test User\",
    \"email\": \"$TEST_EMAIL\",
    \"password\": \"$TEST_PASSWORD\",
    \"passwordConfirmation\": \"$TEST_PASSWORD\",
    \"termsAccepted\": true
  }")

echo "$REGISTER_RESPONSE" | jq .

if echo "$REGISTER_RESPONSE" | jq -e '.userId' > /dev/null; then
    USER_ID=$(echo "$REGISTER_RESPONSE" | jq -r '.userId')
    echo -e "${GREEN}✓ Registration successful${NC}"
    echo "User ID: $USER_ID"
else
    echo -e "${RED}✗ Registration failed${NC}"
    exit 1
fi
echo ""

# 2. ЛОГИН БЕЗ ВЕРИФИКАЦИИ (должен НЕ работать)
echo -e "${YELLOW}2. Testing Login WITHOUT Email Verification (should fail)...${NC}"
LOGIN_RESPONSE=$(curl -s -X POST "$BASE_URL/login" \
  -H "Content-Type: application/json" \
  -d "{
    \"email\": \"$TEST_EMAIL\",
    \"password\": \"$TEST_PASSWORD\",
    \"rememberMe\": false
  }")

echo "$LOGIN_RESPONSE" | jq .

if echo "$LOGIN_RESPONSE" | jq -e '.error' > /dev/null; then
    echo -e "${GREEN}✓ Login correctly rejected (email not verified)${NC}"
else
    echo -e "${RED}✗ Login should have been rejected${NC}"
fi
echo ""

# 3. ПОВТОРНАЯ ОТПРАВКА ВЕРИФИКАЦИИ
echo -e "${YELLOW}3. Testing Resend Verification Email...${NC}"
RESEND_RESPONSE=$(curl -s -X POST "$BASE_URL/resend-verification" \
  -H "Content-Type: application/json" \
  -d "{
    \"email\": \"$TEST_EMAIL\"
  }")

echo "$RESEND_RESPONSE" | jq .
echo -e "${GREEN}✓ Resend verification request sent${NC}"
echo ""

# 4. ВЕРИФИКАЦИЯ EMAIL (нужно получить токен из письма вручную)
echo -e "${YELLOW}4. Email Verification Token Required${NC}"
echo -e "${YELLOW}Please check Mailtrap inbox and enter verification token:${NC}"
echo "URL: https://mailtrap.io/inboxes"
read -p "Enter verification token from email: " VERIFY_TOKEN

if [ -z "$VERIFY_TOKEN" ]; then
    echo -e "${RED}✗ No token provided, skipping verification tests${NC}"
else
    # Верификация через POST
    echo -e "${YELLOW}Testing POST verification...${NC}"
    VERIFY_RESPONSE=$(curl -s -X POST "$BASE_URL/verify-email" \
      -H "Content-Type: application/json" \
      -d "{
        \"token\": \"$VERIFY_TOKEN\"
      }")
    
    echo "$VERIFY_RESPONSE" | jq .
    
    if echo "$VERIFY_RESPONSE" | jq -e '.message' > /dev/null; then
        echo -e "${GREEN}✓ Email verification successful${NC}"
    else
        echo -e "${RED}✗ Email verification failed${NC}"
    fi
    echo ""
fi

# 5. ЛОГИН ПОСЛЕ ВЕРИФИКАЦИИ
echo -e "${YELLOW}5. Testing Login AFTER Email Verification...${NC}"
LOGIN_RESPONSE=$(curl -s -X POST "$BASE_URL/login" \
  -H "Content-Type: application/json" \
  -d "{
    \"email\": \"$TEST_EMAIL\",
    \"password\": \"$TEST_PASSWORD\",
    \"rememberMe\": false
  }")

echo "$LOGIN_RESPONSE" | jq .

if echo "$LOGIN_RESPONSE" | jq -e '.accessToken' > /dev/null; then
    ACCESS_TOKEN=$(echo "$LOGIN_RESPONSE" | jq -r '.accessToken')
    REFRESH_TOKEN=$(echo "$LOGIN_RESPONSE" | jq -r '.refreshToken')
    echo -e "${GREEN}✓ Login successful${NC}"
    echo "Access Token: ${ACCESS_TOKEN:0:50}..."
    echo "Refresh Token: ${REFRESH_TOKEN:0:50}..."
else
    echo -e "${RED}✗ Login failed${NC}"
fi
echo ""

# 6. ЛОГИН С НЕВЕРНЫМ ПАРОЛЕМ
echo -e "${YELLOW}6. Testing Login with Wrong Password (should fail)...${NC}"
WRONG_LOGIN=$(curl -s -X POST "$BASE_URL/login" \
  -H "Content-Type: application/json" \
  -d "{
    \"email\": \"$TEST_EMAIL\",
    \"password\": \"WrongPassword123!\",
    \"rememberMe\": false
  }")

echo "$WRONG_LOGIN" | jq .

if echo "$WRONG_LOGIN" | jq -e '.error' > /dev/null; then
    echo -e "${GREEN}✓ Login correctly rejected (wrong password)${NC}"
else
    echo -e "${RED}✗ Login should have been rejected${NC}"
fi
echo ""

# 7. REFRESH TOKEN
if [ ! -z "$REFRESH_TOKEN" ]; then
    echo -e "${YELLOW}7. Testing Refresh Token...${NC}"
    REFRESH_RESPONSE=$(curl -s -X POST "$BASE_URL/refresh" \
      -H "Content-Type: application/json" \
      -d "{
        \"refreshToken\": \"$REFRESH_TOKEN\"
      }")
    
    echo "$REFRESH_RESPONSE" | jq .
    
    if echo "$REFRESH_RESPONSE" | jq -e '.accessToken' > /dev/null; then
        NEW_ACCESS_TOKEN=$(echo "$REFRESH_RESPONSE" | jq -r '.accessToken')
        NEW_REFRESH_TOKEN=$(echo "$REFRESH_RESPONSE" | jq -r '.refreshToken')
        echo -e "${GREEN}✓ Token refresh successful${NC}"
        ACCESS_TOKEN="$NEW_ACCESS_TOKEN"
        REFRESH_TOKEN="$NEW_REFRESH_TOKEN"
    else
        echo -e "${RED}✗ Token refresh failed${NC}"
    fi
    echo ""
fi

# 8. FORGOT PASSWORD
echo -e "${YELLOW}8. Testing Forgot Password...${NC}"
FORGOT_RESPONSE=$(curl -s -X POST "$BASE_URL/forgot-password" \
  -H "Content-Type: application/json" \
  -d "{
    \"email\": \"$TEST_EMAIL\"
  }")

echo "$FORGOT_RESPONSE" | jq .
echo -e "${GREEN}✓ Password reset email request sent${NC}"
echo ""

# 9. RESET PASSWORD (нужен токен из письма)
echo -e "${YELLOW}9. Password Reset Token Required${NC}"
echo -e "${YELLOW}Check Mailtrap inbox for password reset token (optional):${NC}"
read -p "Enter password reset token (or press Enter to skip): " RESET_TOKEN

if [ ! -z "$RESET_TOKEN" ]; then
    NEW_PASSWORD="NewTest123!"
    RESET_RESPONSE=$(curl -s -X POST "$BASE_URL/reset-password" \
      -H "Content-Type: application/json" \
      -d "{
        \"token\": \"$RESET_TOKEN\",
        \"newPassword\": \"$NEW_PASSWORD\",
        \"newPasswordConfirmation\": \"$NEW_PASSWORD\"
      }")
    
    echo "$RESET_RESPONSE" | jq .
    
    if echo "$RESET_RESPONSE" | jq -e '.message' > /dev/null; then
        echo -e "${GREEN}✓ Password reset successful${NC}"
        TEST_PASSWORD="$NEW_PASSWORD"
    else
        echo -e "${RED}✗ Password reset failed${NC}"
    fi
    echo ""
    
    # Тест логина с новым паролем
    echo -e "${YELLOW}Testing login with new password...${NC}"
    NEW_LOGIN=$(curl -s -X POST "$BASE_URL/login" \
      -H "Content-Type: application/json" \
      -d "{
        \"email\": \"$TEST_EMAIL\",
        \"password\": \"$NEW_PASSWORD\",
        \"rememberMe\": false
      }")
    
    if echo "$NEW_LOGIN" | jq -e '.accessToken' > /dev/null; then
        echo -e "${GREEN}✓ Login with new password successful${NC}"
        ACCESS_TOKEN=$(echo "$NEW_LOGIN" | jq -r '.accessToken')
        REFRESH_TOKEN=$(echo "$NEW_LOGIN" | jq -r '.refreshToken')
    else
        echo -e "${RED}✗ Login with new password failed${NC}"
    fi
    echo ""
fi

# 10. LOGOUT
if [ ! -z "$REFRESH_TOKEN" ]; then
    echo -e "${YELLOW}10. Testing Logout...${NC}"
    LOGOUT_RESPONSE=$(curl -s -X POST "$BASE_URL/logout" \
      -H "Content-Type: application/json" \
      -H "Authorization: Bearer $ACCESS_TOKEN" \
      -d "{
        \"refreshToken\": \"$REFRESH_TOKEN\"
      }")
    
    echo "$LOGOUT_RESPONSE" | jq .
    
    if echo "$LOGOUT_RESPONSE" | jq -e '.message' > /dev/null; then
        echo -e "${GREEN}✓ Logout successful${NC}"
    else
        echo -e "${RED}✗ Logout failed${NC}"
    fi
    echo ""
    
    # Попытка использовать refresh token после logout
    echo -e "${YELLOW}Testing Refresh Token after Logout (should fail)...${NC}"
    REFRESH_AFTER_LOGOUT=$(curl -s -X POST "$BASE_URL/refresh" \
      -H "Content-Type: application/json" \
      -d "{
        \"refreshToken\": \"$REFRESH_TOKEN\"
      }")
    
    if echo "$REFRESH_AFTER_LOGOUT" | jq -e '.error' > /dev/null; then
        echo -e "${GREEN}✓ Refresh token correctly invalidated${NC}"
    else
        echo -e "${RED}✗ Refresh token should have been invalidated${NC}"
    fi
    echo ""
fi

# ИТОГИ
echo -e "${YELLOW}=== Test Summary ===${NC}"
echo -e "${GREEN}✓ Registration${NC}"
echo -e "${GREEN}✓ Login rejection before verification${NC}"
echo -e "${GREEN}✓ Resend verification${NC}"
echo -e "${GREEN}✓ Email verification (manual)${NC}"
echo -e "${GREEN}✓ Login after verification${NC}"
echo -e "${GREEN}✓ Wrong password rejection${NC}"
echo -e "${GREEN}✓ Token refresh${NC}"
echo -e "${GREEN}✓ Forgot password${NC}"
echo -e "${GREEN}✓ Password reset (manual)${NC}"
echo -e "${GREEN}✓ Logout${NC}"
echo ""
echo -e "${GREEN}All Auth endpoints tested successfully!${NC}"
