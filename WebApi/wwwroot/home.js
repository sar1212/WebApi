function revealSignUp() {
    document.querySelector("#newUser").style.display = "flex";
}

async function login() {
    const email = document.querySelector("#userName").value;
    const password = document.querySelector("#password").value;
    const message = document.querySelector("#er");

    if (!email || !password) {
        message.textContent = "אנא מלא את כל השדות";
        return;
    }

    try {
        const response = await fetch("/api/users/login", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({ email, password })
        });
        // A wrong email or password returns 204 with no body, so it is checked before reading the user.
        if (response.status === 204 || !response.ok) {
            message.textContent = getLoginError(response.status);
            return;
        }

        const user = await response.json();
        localStorage.setItem("user", JSON.stringify(user));
        window.location.href = "UserDetails.html";
    }
    catch {
        message.textContent = "לא ניתן להתחבר לשרת, אנא נסה שוב";
    }
}

function getLoginError(status) {
    if (status === 204)
        return "שם המשתמש או הסיסמה שגויים. אם אינך רשום, אנא הירשם";

    if (status === 400)
        return "שם המשתמש חייב להיות כתובת מייל תקינה";

    return "אירעה שגיאה במהלך ההתחברות";
}

async function signUp() {
    const emailInput = document.querySelector("#newUserName");
    const passwordInput = document.querySelector("#newPassword");
    const firstNameInput = document.querySelector("#firstName");
    const lastNameInput = document.querySelector("#lastName");
    const message = document.querySelector("#er2");
    const inputs = [emailInput, passwordInput, firstNameInput, lastNameInput];

    if (inputs.some(input => !input.value)) {
        message.textContent = "אנא מלא את כל השדות";
        return;
    }

    try {
        const response = await fetch("/api/users/signup", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                email: emailInput.value,
                password: passwordInput.value,
                firstName: firstNameInput.value,
                lastName: lastNameInput.value
            })
        });
        if (!response.ok) {
            message.textContent = await getSaveUserError(response, "אירעה שגיאה במהלך הרישום, אנא בדוק את הפרטים");
            return;
        }

        message.textContent = "הרישום בוצע בהצלחה, כעת תוכל להתחבר למערכת";
        inputs.forEach(input => input.value = "");
        document.querySelector("#progress").style.display = "none";
    }
    catch {
        message.textContent = "לא ניתן להתחבר לשרת, אנא נסה שוב";
    }
}
